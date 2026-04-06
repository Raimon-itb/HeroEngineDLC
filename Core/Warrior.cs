using System;


namespace HeroEngine.Core
{
    public class Warrior : Hero
    {
        public int Armor { get; private set; }
        public string BattleCry { get; }

        public Warrior(string name, int level)
            : base(name, level)
        {
            BattleCry = "For Bytecroft! My code compiles on the first try!";
        }

        protected override void InitializeStats()
        {
            MaxHP = 100 + (Level * 25);
            Armor = 20 + (Level * 5);
        }

        public override int Attack()
        {
            Random rnd = new Random();
            int damage = 20 + (Level * 6);

            bool crit = rnd.Next(0, 100) < 20;
            if (crit)
            {
                damage *= 2;
                Console.WriteLine($"{Name} attacks! Deals {damage} damage. (Critical hit!)");
            }
            else
            {
                Console.WriteLine($"{Name} attacks! Deals {damage} damage.");
            }

            return damage;
        }

        public override void ReceiveDamage(int damage)
        {
            int absorbed = Armor / 2;
            int finalDamage = Math.Max(damage - absorbed, 0);

            CurrentHP -= finalDamage;
            if (CurrentHP < 0) CurrentHP = 0;

            Console.WriteLine($"{Name} receives {damage} damage -> absorbed {absorbed} -> net damage: {finalDamage} | HP: {CurrentHP}/{MaxHP}");
        }

        public override void Present()
        {
            base.Present();
            Console.WriteLine($" Armor: {Armor}");
            Console.WriteLine($" Battle Cry: '{BattleCry}'");
        }
    }
}
