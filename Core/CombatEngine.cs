using System;


namespace HeroEngine.Combat
{
    public class CombatEngine
    {
        private List<ICombatant> heroes;
        private List<ICombatant> enemies;
        private Dictionary<string, int> damageLog = new();

        public CombatEngine(List<ICombatant> heroes, List<ICombatant> enemies)
        {
            this.heroes = heroes;
            this.enemies = enemies;
        }

        public void StartBattle()
        {
            int round = 1;
            using StreamWriter writer = new StreamWriter("battle_log.txt");

            while (heroes.Any(h => h.IsAlive) && enemies.Any(e => e.IsAlive))
            {
                writer.WriteLine($"=== ROUND {round} ===");

                var turnOrder = heroes.Concat(enemies)
                                      .Where(c => c.IsAlive)
                                      .OrderByDescending(c => c.GetInitiative())
                                      .ToList();

                foreach (var actor in turnOrder)
                {
                    if (!actor.IsAlive) continue;

                    var targets = heroes.Contains(actor) ? enemies : heroes;
                    var target = targets.FirstOrDefault(t => t.IsAlive);

                    if (target == null) break;

                    int dmg = actor.Attack();
                    target.ReceiveDamage(dmg);

                    // log daño
                    if (!damageLog.ContainsKey(actor.Name))
                        damageLog[actor.Name] = 0;

                    damageLog[actor.Name] += dmg;

                    writer.WriteLine($"{actor.Name} -> {target.Name} : {dmg} dmg");
                }

                round++;
            }

            writer.WriteLine("=== BATTLE ENDED ===");
        }
    }
}
