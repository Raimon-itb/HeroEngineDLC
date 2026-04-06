using HeroEngine.Core.Enemies;
using System;
using System.Xml.Linq;

namespace HeroEngine.Enemies
{
    public class Minion : Enemy
    {
        public Minion(string name) : base(name) { }

        protected override void InitializeStats()
        {
            MaxHP = 50;
        }

        public override int Attack()
        {
            int dmg = 10;
            Console.WriteLine($"{Name} attacks weakly for {dmg}");
            return dmg;
        }

        public override int GetInitiative() => 15;
    }
}