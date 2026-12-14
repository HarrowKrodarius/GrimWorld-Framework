using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace gwrulers
{
    /// <summary>Defines a hediff that starts all pawn abilities with random configured cooldowns.</summary>
    public class HediffCompProperties_AbilitiesStartWithCooldown : HediffCompProperties
    {
        public HediffCompProperties_AbilitiesStartWithCooldown()
        {
            compClass = typeof(HediffComp_AbilitiesStartWithCooldown);
        }
    }
}
