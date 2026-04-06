using HeroEngine.Core;
using HeroEngine.Enums.Abilities;
using System;

namespace HeroEngine.Abilities
{
    public class IronFortress : AbilityBase
    {
        public IronFortress()
            : base("Iron Fortress", AbilityType.Defense, Rarity.Epic, 25) { }

        public override void Execute(Hero user)
        {
            PrintActivation();
            Console.WriteLine($"{user.Name} raises an impenetrable defense!");
        }
    }
}