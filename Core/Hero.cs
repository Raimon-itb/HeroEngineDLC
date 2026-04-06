using HeroEngine.Abilities;
using HeroEngine.Enums.Abilities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HeroEngine
{
    public abstract class Hero
    {
        public string Name { get; }
        public int Level { get; }
        public int MaxHP { get; protected set; }
        public int CurrentHP { get; protected set; }

        private List<IAbility> abilities = new List<IAbility>();
        public IReadOnlyList<IAbility> Abilities => abilities;

        protected Hero(string name, int level)
        {
            Name = name;
            Level = level;

            InitializeStats();
            CurrentHP = MaxHP;
        }

        protected abstract void InitializeStats();
        public abstract int Attack();
        public abstract void ReceiveDamage(int damage);

        public virtual void Present()
        {
            Console.WriteLine($"[{GetType().Name}] {Name} | Level: {Level} | HP: {CurrentHP}/{MaxHP}");
        }


        public void AddAbility(IAbility ability)
        {
            if (abilities.Any(a => a.Name == ability.Name))
                throw new InvalidOperationException("Ability with same name already exists.");

            abilities.Add(ability);
        }

        public void ShowAbilities()
        {
            Console.WriteLine("===========================================");
            Console.WriteLine($" {Name.ToUpper()}'S ABILITY LOADOUT");
            Console.WriteLine("===========================================");

            foreach (var ability in abilities.OrderByDescending(a => a.Rarity))
            {
                Console.WriteLine($" [{ability.Rarity}] {ability.Name} | Type: {ability.Type} | Cost: {ability.Cost} mana");
            }

            Console.WriteLine("===========================================");
        }

        public void UseAbility(string abilityName)
        {
            var ability = abilities.FirstOrDefault(a => a.Name == abilityName);

            if (ability == null)
                throw new Exception("Ability not found");

            ability.Execute(this);
        }
    }
}
