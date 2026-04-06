using HeroEngine.Core;
using HeroEngine.Enums.Abilities;
using System;

namespace HeroEngine.Abilities
{
    public class SecondWind : AbilityBase
    {
        public SecondWind()
            : base("Second Wind", AbilityType.Healing, Rarity.Rare, 15) { }

        public override void Execute(Hero user)
        {
            PrintActivation();
            Console.WriteLine($"{user.Name} recovers strength and heals!");
        }
    }
}