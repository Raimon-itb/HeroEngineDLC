using HeroEngine.Core;
using HeroEngine.Enums.Abilities;
using System;

namespace HeroEngine.Abilities
{
    public class WarTaunt : AbilityBase
    {
        public WarTaunt()
            : base("War Taunt", AbilityType.Support, Rarity.Common, 5) { }

        public override void Execute(Hero user)
        {
            PrintActivation();
            Console.WriteLine($"{user.Name} taunts enemies, drawing attention!");
        }
    }
}