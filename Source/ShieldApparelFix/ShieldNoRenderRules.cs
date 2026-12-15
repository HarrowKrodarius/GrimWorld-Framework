// GrimWorld Framework [Unofficial Continuation]
// Original implementation: Original GrimWorld Team
// RimWorld 1.7 migration: Harrow Krodarius

using HarmonyLib;
using RimWorld;
using Verse;

namespace ShieldApparel
{
    /// <summary>
    /// Preserves the original public shield visibility API.
    /// </summary>
    /// <remarks>
    /// The historical prefix is retained for compatibility but
    /// is no longer registered as a Harmony patch.
    /// </remarks>
    public static class ShieldNoRenderRules
    {
        #region Legacy Compatibility API

        /// <summary>
        /// Evaluates the original shield visibility rule.
        /// </summary>
        /// <param name="apparel">The apparel being rendered.</param>
        /// <param name="bodyType">The requested body type.</param>
        /// <param name="rec">The resulting apparel graphic record.</param>
        /// <returns>
        /// False when the shield graphic should be suppressed;
        /// otherwise, true.
        /// </returns>
        public static bool Prefix(
            Apparel apparel,
            BodyTypeDef bodyType,
            out ApparelGraphicRecord rec)
        {
            if (ShieldVisibilityUtility.ShouldHideWornGraphic(apparel))
            {
                rec = default;
                return false;
            }

            rec = new ApparelGraphicRecord(null, null);
            return true;
        }

        #endregion
    }

    /// <summary>
    /// Applies the GrimWorld shield visibility rule to native
    /// RimWorld apparel graphic resolution.
    /// </summary>
    [HarmonyPatch(
        typeof(ApparelGraphicRecordGetter),
        nameof(ApparelGraphicRecordGetter.TryGetGraphicApparel))]
    internal static class ShieldGraphicVisibilityPatch
    {
        #region Harmony Patch

        /// <summary>
        /// Suppresses worn shield graphics for undrafted pawns.
        /// </summary>
        /// <remarks>
        /// Both the return value and output record are explicitly
        /// assigned when skipping native graphic resolution.
        ///
        /// When the graphic remains visible, neither output is
        /// modified and the original method executes normally.
        /// </remarks>
        /// <param name="apparel">The apparel being rendered.</param>
        /// <param name="rec">The native apparel graphic record.</param>
        /// <param name="__result">The native method's return value.</param>
        /// <returns>
        /// False to suppress native graphic resolution;
        /// otherwise, true.
        /// </returns>
        [HarmonyPrefix]
        private static bool Prefix(
            Apparel apparel,
            ref ApparelGraphicRecord rec,
            ref bool __result)
        {
            if (!ShieldVisibilityUtility.ShouldHideWornGraphic(apparel))
                return true;

            rec = default;
            __result = false;

            return false;
        }

        #endregion
    }
}
