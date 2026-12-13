using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace gwrulers
{
    /// <summary>Defines a hediff that despawns its pawn when the hediff is removed.</summary>
    class HediffCompProperties_DespawnAfterHediffRemoved : HediffCompProperties
    {
        public HediffCompProperties_DespawnAfterHediffRemoved()
        {
            compClass = typeof(HediffComp_DespawnAfterHediffRemoved);
        }
    }
}
