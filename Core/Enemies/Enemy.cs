using System;
using HeroEngine.Combat;

namespace HeroEngine.Enemies
{
    public abstract class Enemy : ICombatant
    {
        public string Name { get; }
        public int MaxHP { get; protected set; }
        public int CurrentHP { get; protected set; }

        protected Enemy(string name)
        {
            Name = name;
            InitializeStats();
            CurrentHP = MaxHP;
        }

        protected abstract void InitializeStats();

        public bool IsAlive => CurrentHP > 0;

        public abstract int Attack();

        public virtual void ReceiveDamage(int damage)
        {
            CurrentHP -= damage;
            if (CurrentHP < 0) CurrentHP = 0;

            Console.WriteLine($"{Name} receives {damage} damage | HP: {CurrentHP}/{MaxHP}");
        }

        public abstract int GetInitiative();
    }
}