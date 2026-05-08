using System.Security.Cryptography;
using System.Xml.Linq;
using static Character;

abstract class AClass
{
    abstract public void Attack();
}
public class Character
{
    public string name = "NPC";
    private int health = 100;
    private int damage = 10;
    public int xp = 0;
    public int Health
    {
        get { return health; }
        set {
            if (value < 0) health = 0;
            else if (value > 100) health = 100;
            else health = value;
        } // Можно добавить проверку: if(value > 0) health = value;
    }
    public int Damage
    {
        get { return damage; }
        set { damage = value; }
    }
    public virtual void Heal()
    {
        health += 30;
        
        Console.WriteLine("\n-- " + this.name + " подлечился! --");
    }
    public virtual void Crete()
    {
        
    }
    public Character(int health, string name, int damage)
    {
        this.health = health;
        this.name = name;
        this.damage = damage;
    }
    public class Warrior : Character
    {
        public Warrior(int health, string name, int damage) : base(health, name, damage)
        {

        }
        public override void Crete()
        {
            if (this.Health > 0)
            {
                damage *= 2;
                health -= this.damage;
                damage /= 2;
            }
        }
        public override void Save()
        {
            base.Save();
        }
    }
    public class Mage : Character
    {
        public Mage(int health, string name, int damage) : base(health, name, damage)
        {
            this.health = 70;
            this.damage = 10;
        }

        public override void Heal()
        {
            health += 30;
            if (this.Health < 0)
            {
                this.Health = 0;
            }
            if (this.Health > 70)
            {
                this.Health = 70;
            }
            Console.WriteLine("\n--" + this.name + " подлечился! --");
        }
        public override void Save()
        {
            base.Save();
        }
    }
    public class Monster : Character
    {
        public Monster(int health, string name, int damage) : base(health, name, damage)
        {

        }
    }
    
    public virtual void TakeDamage(int damage)
    {
        Random rnd = new Random();
        if(rnd.Next(0,6) == 5 && this is Mage)
        {
            Heal();
            Console.WriteLine(this.name + " подлечился. Его здоровье: " + this.Health);
        }
        this.health -= damage;
    }
    public void Attack(Character tr, Character hero)
    {
        Random creternd = new Random();
        if(creternd.Next(0,2) == 0 && hero.Health > 0)
        {
            if (creternd.Next(0, 6) == 5 && hero is Warrior)
            {
                Crete();
                Console.WriteLine("\n-- КРИТ --");
                Console.WriteLine(this.name + " нанес " + (this.Damage * 2) + " КРИТИЧЕСКОГО урона!");
            }
            else
            {
                tr.Health -= this.Damage;
                Console.WriteLine(this.name + " нанес " + this.Damage + " урона!");
            }
        }
        else if(creternd.Next(0,2) == 1 && hero.Health > 0)
        {
            if (creternd.Next(0, 6) == 5 && hero is Mage)
            {
                Heal();
                if(this.Health > 70)
                {
                    this.Health = 70;
                }
            }
            tr.Health -= this.Damage;
            Console.WriteLine(this.name + " нанес " + this.Damage + " урона!");
        }
    }

    /*
    public int TakeDamage(int damage)
    {
        Random healrnd = new Random();
        healrnd.Next(0, 6);
        if (healrnd.Next(0, 6) == 5)
        {
            
        }
        this.health -= damage;
        Console.WriteLine("Текущее здоровье " + this.name + ": " + this.health);
        return this.health;
    }
    */
    public virtual void Save()
    {
        string fileName = $"{name}_xp.txt";
        File.WriteAllText(fileName, xp.ToString());
    }

    public void Load()
    {
        string fileName = $"{name}_xp.txt";
        if (File.Exists(fileName))
        {
            string content = File.ReadAllText(fileName);
            if (int.TryParse(content, out int result))
            {
                xp = result;
            }
        }
    }
}

class Game
{
    
    static void Main(string[] args)
    {
        int a = 1;
        Character zombie = new Character.Monster(100, "zombie", 15);
        Character skeleton = new Character.Monster(100, "skeleton", 15);
        Character knight = new Character.Warrior(100, "knight", 20);
        Character sage = new Character.Mage(70, "sage", 10);
        Console.WriteLine("Состояние персонажей: \nЗдоровье рыцаря: " + knight.Health + " Здоровье мудреца: " + sage.Health + " Здоровье зомби: " + zombie.Health + " Здоровье скелетона: " + skeleton.Health + "\nУрон рыцаря: " + knight.Damage + " Урон мудреца: " + sage.Damage + " Урон зомби: " + zombie.Damage + " Урон скелетона: " + skeleton.Damage);
        sage.Load(); knight.Load();
        Console.WriteLine("Опыт мудреца: " + sage.xp + " опыт рыцаря: " + knight.xp + "\n === БОЙ НАЧИНАЕТСЯ ===");
        int TakeDamage(int damage)
        {
            if (knight.Health > 0)
            {
                knight.Health -= damage;
            }
            if (sage.Health > 0)
            {
                sage.Health -= damage;
            }
            Console.WriteLine("Здоровье зомби: " + zombie.Health + " здоровье скелетона: " + skeleton.Health);
            Console.WriteLine("Здоровье рыцаря: " + knight.Health + " здоровье мудреца: " + sage.Health);
            return a;
        }
        void Fight()
        {
                Random rnd = new Random();
                if (zombie.Health > 0)
                {
                        if (rnd.Next(0, 5) == 0 && sage.Health > 0)
                        {
                            sage.Heal();
                            if (sage.Health > 70)
                            {
                                sage.Health = 70;
                            }
                        }
                        sage.TakeDamage(zombie.Damage);
                        if (sage.Health < 0)
                        {
                            sage.Health = 0;
                        }
                }
                if (sage.Health > 0)
                {
                    sage.Attack(zombie, sage);
                }
                Console.WriteLine("Здоровье зомби: " + zombie.Health + " здоровье мудреца: " + sage.Health);
                
        }
        while(true)
        {
            if (zombie.Health <= 0)
            {
                Random rnd = new Random();
                Console.WriteLine("Герои победили");
                sage.xp += rnd.Next(5, 11);
                sage.Save();
                break;
            }
            if (sage.Health <= 0)
            {
                Console.WriteLine("Монстры победили");
                break;
            }
            Fight();
        }
        /*
        void Fight()
        {
            Random whornd = new Random();
            TakeDamage(zombie.Damage);
            whornd.Next(0,2);
            if(whornd.Next(0, 2) == 0 && knight.Health > 0)
            {
                knight.Attack();
                Console.WriteLine("Здоровье зомби: " + zombie.Health + " здоровье скелета: " + skeleton.Health);
            }
            if (whornd.Next(0, 2) == 1 && sage.Health > 0)
            {
                sage.Attack();
                Console.WriteLine("Здоровье зомби: " + zombie.Health + " здоровье скелета: " + skeleton.Health);
            }
            if ((knight.Health > 0 && sage.Health > 0) || (zombie.Health > 0 && skeleton.Health > 0))
            {
                Fight();
            }
            else
            {
                return;
            }
        }
        while ((knight.Health > 0 && sage.Health > 0) || (zombie.Health > 0 && skeleton.Health > 0))
        {
            Fight();
        }
       */
    }
}