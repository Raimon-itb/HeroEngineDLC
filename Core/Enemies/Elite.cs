using HeroEngine.Core.Enemies;
using System.Xml.Linq;

namespace HeroEngine.Enemies
{
    public class Elite : Enemy
    {
        public Elite(string name) : base(name) { }

        protected override void InitializeStats()
        {
            MaxHP = 100;
        }

        public override int Attack()
        {
            int dmg = 25;
            Console.WriteLine($"{Name} strikes hard for {dmg}");
            return dmg;
        }

        public override int GetInitiative() => 25;
    }
}