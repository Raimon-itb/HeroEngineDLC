using System.Collections.Generic;
using System.Linq;

namespace HeroEngine.Combat
{
    public static class CombatHelper
    {
        public static int TotalDamageDealt(Dictionary<string, int> damageLog)
        {
            return damageLog.Values.Sum();
        }

        public static string MostEffective(Dictionary<string, int> damageLog)
        {
            return damageLog.OrderByDescending(x => x.Value).First().Key;
        }
    }
}