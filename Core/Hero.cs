using HeroEngine.Abilities;
using HeroEngine.Combat;
using HeroEngine.Enums.Abilities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HeroEngine
{
    /// <summary>
    /// Base abstract class for all heroes
    /// </summary>
    public abstract class Hero : ICombatant
    {
        public string Name { get; }
        public int Level { get; }
        public int MaxHP { get; protected set; }
        public int CurrentHP { get; protected set; }

        // 🔥 Chapter 2: abilities
        private List<IAbility> abilities = new List<IAbility>();
        public IReadOnlyList<IAbility> Abilities => abilities;

        public bool IsAlive => CurrentHP > 0;

        protected Hero(string name, int level)
        {
            if (level < 1)
                throw new ArgumentException("Level must be >= 1");

            Name = name;
            Level = level;

            InitializeStats();
            CurrentHP = MaxHP;
        }

        /// <summary>
        /// Initialize stats depending on hero type
        /// </summary>
        protected abstract void InitializeStats();

        /// <summary>
        /// Basic attack (used if no abilities)
        /// </summary>
        public abstract int Attack();

        /// <summary>
        /// Receive damage (polymorphic)
        /// </summary>
        public abstract void ReceiveDamage(int damage);

        /// <summary>
        /// Chapter 3: initiative system
        /// </summary>
        public virtual int GetInitiative()
        {
            return Level * 10;
        }

        /// <summary>
        /// Chapter 2: add ability (no duplicates)
        /// </summary>
        public void AddAbility(IAbility ability)
        {
            if (abilities.Any(a => a.Name == ability.Name))
                throw new InvalidOperationException("Ability with same name already exists.");

            abilities.Add(ability);
        }

        /// <summary>
        /// Show abilities ordered by rarity
        /// </summary>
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

        /// <summary>
        /// Use specific ability by name
        /// </summary>
        public void UseAbility(string abilityName)
        {
            var ability = abilities.FirstOrDefault(a => a.Name == abilityName);

            if (ability == null)
                throw new Exception("Ability not found");

            ability.Execute(this);
        }

        /// <summary>
        /// Chapter 3: choose ability automatically (AI)
        /// </summary>
        public virtual IAbility ChooseAbility()
        {
            if (!abilities.Any())
                return null;

            // usar la mejor (mayor rareza)
            return abilities.OrderByDescending(a => a.Rarity).First();
        }

        /// <summary>
        /// Presentation (Chapter 1)
        /// </summary>
        public virtual void Present()
        {
            Console.WriteLine($"[{GetType().Name}] {Name} | Level: {Level} | HP: {CurrentHP}/{MaxHP}");
        }
    }
}