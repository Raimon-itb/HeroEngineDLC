using HeroEngine.Core.Enemies;
using System.Xml.Linq;

namespace HeroEngine.Enemies
{
    public class Boss : Enemy
    {
        public Boss(string name) : base(name) { }

        protected override void InitializeStats()
        {
            MaxHP = 200;
        }

        public override int Attack()
        {
            int dmg = 40;
            Console.WriteLine($"{Name} unleashes destruction for {dmg}");
            return dmg;
        }

        public override int GetInitiative() => 20;
    }
}