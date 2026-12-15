// GrimWorld Framework [Unofficial Continuation]
// Original implementation: Original GrimWorld Team
// RimWorld 1.7 migration: Harrow Krodarius

using RimWorld;
using Verse;

namespace ShieldApparel
{
    /// <summary>
    /// Provides shared shield identification and visibility rules
    /// for the shield apparel rendering system.
    /// </summary>
    internal static class ShieldVisibilityUtility
    {
        #region Configuration

        private const string ShieldCategoryDefName = "GW_Shield";

        #endregion

        #region Shield Identification

        /// <summary>
        /// Resolves the GrimWorld shield category without reporting
        /// an error when the definition is unavailable.
        /// </summary>
        /// <returns>
        /// The shield category, or null when it cannot be resolved.
        /// </returns>
        private static ThingCategoryDef GetShieldCategory()
        {
            return DefDatabase<ThingCategoryDef>.GetNamedSilentFail(
                ShieldCategoryDefName);
        }

        /// <summary>
        /// Determines whether apparel directly belongs to the
        /// GrimWorld shield category.
        /// </summary>
        /// <param name="apparel">The apparel being evaluated.</param>
        /// <param name="category">The resolved shield category.</param>
        /// <returns>
        /// True when the apparel directly belongs to the category.
        /// </returns>
        private static bool IsShield(
            Apparel apparel,
            ThingCategoryDef category)
        {
            return apparel?.def != null &&
                   category != null &&
                   apparel.HasThingCategory(category);
        }

        /// <summary>
        /// Determines whether the pawn currently wears at least
        /// one GrimWorld shield.
        /// </summary>
        /// <param name="pawn">The pawn being evaluated.</param>
        /// <returns>
        /// True when a worn apparel item belongs to the shield category.
        /// </returns>
        internal static bool HasWornShield(Pawn pawn)
        {
            var wornApparel = pawn?.apparel?.WornApparel;

            if (wornApparel == null || wornApparel.Count == 0)
                return false;

            var category = GetShieldCategory();

            if (category == null)
                return false;

            for (int index = 0; index < wornApparel.Count; index++)
            {
                if (IsShield(wornApparel[index], category))
                    return true;
            }

            return false;
        }

        #endregion

        #region Visibility Rules

        /// <summary>
        /// Determines whether the worn graphic of an apparel item
        /// should be suppressed.
        /// </summary>
        /// <param name="apparel">The apparel being rendered.</param>
        /// <returns>
        /// True when the apparel is a GrimWorld shield worn by
        /// an undrafted pawn.
        /// </returns>
        internal static bool ShouldHideWornGraphic(Apparel apparel)
        {
            var wearer = apparel?.Wearer;

            if (wearer == null || wearer.Drafted)
                return false;

            if (apparel.def == null ||
                apparel.def.thingCategories.NullOrEmpty())
            {
                return false;
            }

            return IsShield(apparel, GetShieldCategory());
        }

        #endregion
    }
}
