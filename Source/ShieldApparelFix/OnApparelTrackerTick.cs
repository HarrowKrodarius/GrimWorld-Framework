// GrimWorld Framework [Unofficial Continuation]
// Original implementation: Original GrimWorld Team
// RimWorld 1.7 migration: Harrow Krodarius

using Verse;

namespace ShieldApparel
{
    /// <summary>
    /// Preserves the historical public apparel tick patch type.
    /// </summary>
    /// <remarks>
    /// The original implementation invalidated apparel graphics
    /// during every rare tick for every pawn with an apparel tracker.
    ///
    /// Shield rendering is now refreshed through the native
    /// draft-state transition instead.
    ///
    /// This type is intentionally not registered with Harmony.
    /// </remarks>
    public static class OnApparelTrackerTick
    {
        #region Legacy Compatibility API

        /// <summary>
        /// Retains the historical public postfix signature without
        /// performing periodic apparel invalidation.
        /// </summary>
        /// <param name="__instance">The original pawn instance.</param>
        public static void Postfix(Pawn __instance)
        {
            // Intentionally inactive.
            // DraftStateGraphicsPatch now handles shield rendering.
        }

        #endregion
    }
}
