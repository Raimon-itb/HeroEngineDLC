using HeroEngine.Core;
using HeroEngine.Enums.Abilities;
using System;


namespace HeroEngine.Abilities
{
    public abstract class AbilityBase : IAbility
    {
        public string Name { get; }
        public AbilityType Type { get; }
        public Rarity Rarity { get; }
        public int Cost { get; }

        protected AbilityBase(string name, AbilityType type, Rarity rarity, int cost)
        {
            Name = name;
            Type = type;
            Rarity = rarity;
            Cost = cost;
        }

        public abstract void Execute(Hero user);

        protected void PrintActivation()
        {
            Console.WriteLine($"Activating '{Name}' [{Rarity}]...");
        }
    }
}
