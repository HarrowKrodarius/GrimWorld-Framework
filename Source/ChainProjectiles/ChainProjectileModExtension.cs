using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace ChainProjectiles
{
    /// <summary>Defines maximum chain count and chaining range for a chain projectile definition.</summary>
    public class ChainProjectileModExtension : DefModExtension
    {
        public float chainRange;
        public int chainMaxCount;
    }
}
