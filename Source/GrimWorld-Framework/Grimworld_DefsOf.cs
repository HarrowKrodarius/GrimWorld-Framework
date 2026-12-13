using RimWorld;
using Verse;

namespace GW_Frame
{
    /// <summary>Provides cached references to GrimWorld definitions used by framework code.</summary>
    [DefOf]
    public static class Grimworld_DefsOf
    {
        public static ThingCategoryDef GW_Shield;
        public static ThingCategoryDef GW_TwoHanded;
        //public static ThingCategoryDef Shield;
        [MayRequire("Grimworld.Core")]
        public static ThingCategoryDef TwoHanded;
    }
}