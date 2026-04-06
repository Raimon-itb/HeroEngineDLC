using HeroEngine.Core;
using HeroEngine.Enums.Abilities;
using System;

namespace HeroEngine.Abilities
{
    public class ThunderSmash : AbilityBase
    {
        public ThunderSmash()
            : base("Thunder Smash", AbilityType.Attack, Rarity.Legendary, 40) { }

        public override void Execute(Hero user)
        {
            PrintActivation();
            Console.WriteLine($"{user.Name} channels the storm! 95 lightning damage to all enemies!");
        }
    }
}