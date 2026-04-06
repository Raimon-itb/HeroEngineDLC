using System;


namespace HeroEngine.Core
{
    public class Mage : Hero
    {
        public int Mana { get; private set; }
        public int ArcaneLevel { get; private set; }

        public Mage(string name, int level)
            : base(name, level)
        {
        }

        protected override void InitializeStats()
        {
            MaxHP = 70 + (Level * 15);
            Mana = 100 + (Level * 20);
            ArcaneLevel = Level * 2;
        }

        public override int Attack()
        {
            int damage = 30 + (ArcaneLevel * 5);
            Console.WriteLine($"{Name} casts a spell! Deals {damage} magic damage.");
            return damage;
        }

        public override void ReceiveDamage(int damage)
        {
            CurrentHP -= damage;
            if (CurrentHP < 0) CurrentHP = 0;

            Console.WriteLine($"{Name} receives {damage} damage | HP: {CurrentHP}/{MaxHP}");
        }
    }
}
