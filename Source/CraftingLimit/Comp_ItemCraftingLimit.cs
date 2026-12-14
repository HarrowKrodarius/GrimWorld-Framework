using System.Collections.Generic;
using Verse;

namespace GrimworldItemLimit
{
    /// <summary>Reports and updates the crafted-quantity limit state for an item instance.</summary>
    public class Comp_ItemCraftingLimit : ThingComp
    {
        public static List<string> DisabledDefNames;



        public static bool IsEnabled(ThingDef def) => !DisabledDefNames?.Contains(def?.defName) ?? true;
    }
}