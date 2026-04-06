using System;


namespace HeroEngine.Core
{
    /// <summary>
    /// Base abstract class for all heroes
    /// </summary>
    public abstract class Hero
    {
        public string Name { get; }
        public int Level { get; }
        public int MaxHP { get; protected set; }
        public int CurrentHP { get; protected set; }

        protected Hero(string name, int level)
        {
            if (level < 1) throw new ArgumentException("Level must be >= 1");

            Name = name;
            Level = level;

            InitializeStats();
            CurrentHP = MaxHP;
        }

        protected abstract void InitializeStats();

        public abstract int Attack();


        public abstract void ReceiveDamage(int damage);

        public bool IsAlive => CurrentHP > 0;

        public virtual void Present()
        {
            Console.WriteLine($"[{GetType().Name}] {Name} | Level: {Level} | HP: {CurrentHP}/{MaxHP}");
        }
    }
}
