using HeroEngine.Abilities;
using HeroEngine.Combat;
using HeroEngine.Enums.Abilities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HeroEngine
{

    /// Base abstract class for all heroes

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


        /// Initialize stats depending on hero type

        protected abstract void InitializeStats();


        /// Basic attack

        public abstract int Attack();


        /// Receive damage 

        public abstract void ReceiveDamage(int damage);


        /// Chapter 3: initiative system

        public virtual int GetInitiative()
        {
            return Level * 10;
        }


        /// Chapter 2: add ability 

        public void AddAbility(IAbility ability)
        {
            if (abilities.Any(a => a.Name == ability.Name))
                throw new InvalidOperationException("Ability with same name already exists.");

            abilities.Add(ability);
        }


        /// Show abilities ordered by rarity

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


        /// Use specific ability by name

        public void UseAbility(string abilityName)
        {
            var ability = abilities.FirstOrDefault(a => a.Name == abilityName);

            if (ability == null)
                throw new Exception("Ability not found");

            ability.Execute(this);
        }


        /// Chapter 3: choose ability automatically 
        
        public virtual IAbility ChooseAbility()
        {
            if (!abilities.Any())
                return null;

            // usar la mejor (mayor rareza)
            return abilities.OrderByDescending(a => a.Rarity).First();
        }


        /// Presentation Chapter 1

        public virtual void Present()
        {
            Console.WriteLine($"[{GetType().Name}] {Name} | Level: {Level} | HP: {CurrentHP}/{MaxHP}");
        }
    }
}
