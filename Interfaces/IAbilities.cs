using HeroEngine.Core;
using System;


namespace HeroEngine.Enums.Abilities
{
    /// <summary>
    /// Contract for all abilities
    /// </summary>
    public interface IAbility
    {
        string Name { get; }
        AbilityType Type { get; }
        Rarity Rarity { get; }
        int Cost { get; }

        void Execute(Hero user);
    }
}
