// GrimWorld Framework [Unofficial Continuation]
// Original implementation: Original GrimWorld Team
// RimWorld 1.7 migration: Harrow Krodarius

using HarmonyLib;
using RimWorld;

namespace ShieldApparel
{
    /// <summary>
    /// Invalidates shield apparel graphics when a pawn's
    /// draft state actually changes.
    /// </summary>
    /// <remarks>
    /// Replaces the historical periodic Pawn.TickRare patch.
    ///
    /// Apparel addition and removal continue to use native
    /// RimWorld apparel invalidation.
    /// </remarks>
    [HarmonyPatch(
        typeof(Pawn_DraftController),
        nameof(Pawn_DraftController.Drafted),
        MethodType.Setter)]
    internal static class DraftStateGraphicsPatch
    {
        #region Harmony Patches

        /// <summary>
        /// Captures the draft state before the native setter executes.
        /// </summary>
        /// <param name="__instance">The pawn's draft controller.</param>
        /// <param name="__state">The previous draft state.</param>
        [HarmonyPrefix]
        private static void Prefix(
            Pawn_DraftController __instance,
            out bool __state)
        {
            __state = __instance.Drafted;
        }

        /// <summary>
        /// Refreshes graphics only when the draft state changed
        /// and the pawn currently wears a GrimWorld shield.
        /// </summary>
        /// <param name="__instance">The pawn's draft controller.</param>
        /// <param name="__state">The previous draft state.</param>
        [HarmonyPostfix]
        private static void Postfix(
            Pawn_DraftController __instance,
            bool __state)
        {
            if (__instance.Drafted == __state)
                return;

            var pawn = __instance.pawn;

            if (!ShieldVisibilityUtility.HasWornShield(pawn))
                return;

            // Use native graphics invalidation without triggering
            // unrelated ability or mechanitor notifications.
            pawn.Drawer?.renderer?.SetAllGraphicsDirty();
        }

        #endregion
    }
}
