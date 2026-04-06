<<<<<<< Updated upstream
﻿Console.WriteLine("Hello, World!");
=======
﻿using HeroEngine.Abilities;
using HeroEngine.Core;
using System;
using System.Collections.Generic;

namespace HeroEngine
{
    class Program
    {
        static void Main()
        {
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


            var warrior2 = new Warrior("Minsc", 3);

            warrior.AddAbility(new ThunderSmash());
            warrior.AddAbility(new IronFortress());
            warrior.AddAbility(new SecondWind());
            warrior.AddAbility(new WarTaunt());

            warrior.ShowAbilities();

            warrior.UseAbility("Thunder Smash");
        }
    }
}
>>>>>>> Stashed changes
