using System;
using System.Collections.Generic;
using System.Text;

namespace HeroEngine.Core
{
    public class Rogue : Hero
    {
        public double StealthMultiplier { get; private set; }
        public int Daggers { get; private set; }

        public Rogue(string name, int level)
            : base(name, level)
        {
        }

        protected override void InitializeStats()
        {
            MaxHP = 80 + (Level * 18);
            StealthMultiplier = 1.5 + (Level * 0.1);
            Daggers = 3 + Level;
        }

        public override int Attack()
        {
            int baseDamage = 15 + (Level * 5);
            int damage = (int)(baseDamage * StealthMultiplier);

            Console.WriteLine($"{Name} strikes from shadows! Deals {damage} damage.");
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
