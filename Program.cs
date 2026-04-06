

﻿using HeroEngine.Abilities;
using HeroEngine.Combat;
using HeroEngine.Core;
using HeroEngine.Enemies;
using System;
using System.Collections.Generic;
using static System.Net.Mime.MediaTypeNames;

namespace HeroEngine
{
    class Program
    {
        static void Main()
        {

            // Test hero creation and presentation

            List<Hero> heroes = new List<Hero>
            {
                new Warrior("Aldric", 3),
                new Mage("Lyra", 2),
                new Rogue("Shade", 4)
            };

            foreach (var hero in heroes)
            {
                hero.Present();
                Console.WriteLine();
            }

            Console.WriteLine("=== COMBAT TEST ===");

            var warrior = heroes[0];
            int damage = warrior.Attack();

            warrior.ReceiveDamage(20);

            // Test abilities

            var warrior2 = new Warrior("Minsc", 3);

            warrior.AddAbility(new ThunderSmash());
            warrior.AddAbility(new IronFortress());
            warrior.AddAbility(new SecondWind());
            warrior.AddAbility(new WarTaunt());

            warrior.ShowAbilities();

            warrior.UseAbility("Thunder Smash");

            // Simulate combat

            var heroes = new List<ICombatant>
        {
            new Warrior("Aldric", 3),
            new Mage("Lyra", 2),
            new Rogue("Shade", 4)
        };

            var enemies = new List<ICombatant>
        {
            new Minion("Bugling"),
            new Elite("Segfault"),
            new Boss("NullPtr")
        };

            var engine = new CombatEngine(heroes, enemies);
            engine.StartBattle();
        }
    }
}

