
using HeroEngine;
using HeroEngine.Abilities;
using HeroEngine.Combat;
using HeroEngine.Core;
using HeroEngine.Enemies;
using System;
using System.Collections.Generic;


class Program
{
    // =============================
    // CONSTANTS (UI TEXT)
    // =============================
    
    private const string TITLE = "⚔️ HERO ENGINE - BYTECROFT";
    private const string ENTER_NAME = "Enter hero name: ";
    private const string CHOOSE_CLASS = "Choose class (1 = Warrior, 2 = Mage, 3 = Rogue): ";
    private const string ENTER_LEVEL = "Enter level: ";

    private const string HERO_CREATED = "✔ Hero created successfully!";
    private const string ERROR_MSG = "❌ Error: ";
    private const string TRY_AGAIN = "Try again...\n";

    private const string ABILITY_MENU =
        "\nChoose abilities (comma separated):\n" +
        "1. Thunder Smash (Legendary)\n" +
        "2. Iron Fortress (Epic)\n" +
        "3. Second Wind (Rare)\n" +
        "4. War Taunt (Common)";

    private const string ABILITIES_ADDED = "✔ Abilities equipped!";
    private const string PRESS_ENTER = "\nPress ENTER to start battle...";
    private const string BATTLE_START = "\n⚔️ BATTLE STARTS!\n";
    private const string BATTLE_END = "\n✔ Battle completed successfully!";
    private const string FOOTER =
        "\n=================================\n" +
        " Battle Finished!\n" +
        " Check battle_log.txt for details\n" +
        "=================================\n";

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        PrintSection(TITLE);

        Hero hero = null;

        // =============================
        // CREATE HERO
        // =============================
        while (hero == null)
        {
            try
            {
                Console.Write(ENTER_NAME);
                string name = Console.ReadLine();

                Console.Write(CHOOSE_CLASS);
                if (!int.TryParse(Console.ReadLine(), out int choice))
                    throw new Exception("Invalid class selection");

                Console.Write(ENTER_LEVEL);
                if (!int.TryParse(Console.ReadLine(), out int level) || level < 1)
                    throw new Exception("Level must be >= 1");
                

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("You chose Warrior!");
                        hero = new Warrior(name, level);
                        break;

                    case 2:
                        Console.WriteLine("You chose Mage!");
                        hero = new Mage(name, level);
                        break;

                    case 3:
                        Console.WriteLine("You chose Rogue!");
                        hero = new Rogue(name, level);
                        break;

                    default:
                        throw new Exception("Invalid class option");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ERROR_MSG + ex.Message);
                Console.WriteLine(TRY_AGAIN);
            }
        }

        Console.WriteLine("\n" + HERO_CREATED + "\n");
        hero.Present();

        // =============================
        // ADD ABILITIES
        // =============================
        bool abilitiesAdded = false;

        while (!abilitiesAdded)
        {
            try
            {
                Console.WriteLine(ABILITY_MENU);

                string input = Console.ReadLine();
                var selections = input.Split(',');

                foreach (var s in selections)
                {
                    switch (s.Trim())
                    {
                        case "1": hero.AddAbility(new ThunderSmash()); break;
                        case "2": hero.AddAbility(new IronFortress()); break;
                        case "3": hero.AddAbility(new SecondWind()); break;
                        case "4": hero.AddAbility(new WarTaunt()); break;
                        default: throw new Exception($"Invalid ability option: {s}");
                    }
                }

                abilitiesAdded = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ERROR_MSG + ex.Message);
                Console.WriteLine(TRY_AGAIN);
            }
        }

        Console.WriteLine("\n" + ABILITIES_ADDED + "\n");
        hero.ShowAbilities();

        // =============================
        // START BATTLE
        // =============================
        Console.WriteLine(PRESS_ENTER);
        Console.ReadLine();

        try
        {
            var heroes = new List<ICombatant> { hero };

            var enemies = new List<ICombatant>
            {
                new Minion("Bugling"),
                new Elite("Segfault"),
                new Boss("NullPtr")
            };

            Console.WriteLine(BATTLE_START);

            var engine = new CombatEngine(heroes, enemies);
            engine.StartBattle();

            Console.WriteLine(BATTLE_END);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ERROR_MSG + ex.Message);
        }

        Console.WriteLine(FOOTER);
    }

    // =============================
    // HELPER UI METHOD
    // =============================
    static void PrintSection(string title)
    {
        Console.WriteLine("=================================");
        Console.WriteLine($" {title}");
        Console.WriteLine("=================================\n");
    }
}
