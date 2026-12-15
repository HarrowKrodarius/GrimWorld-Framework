using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace GW_Frame
{
    /// <summary>
    /// Connects equipment definition restrictions to normal
    /// equipment selection and apparel wear job entry points.
    /// </summary>
    public static class EquipRestrictPatches
    {
        #region Equipment eligibility

        /// <summary>
        /// Applies equipment restrictions after vanilla eligibility
        /// checks, preserving existing rejection results.
        /// </summary>
        /// <param name="__result">
        /// The original eligibility result.
        /// </param>
        /// <param name="thing">The requested equipment.</param>
        /// <param name="pawn">
        /// The pawn attempting to equip the item.
        /// </param>
        /// <param name="cantReason">
        /// The localized rejection reason.
        /// </param>
        public static void CanEquipPostfix(
            ref bool __result,
            Thing thing,
            Pawn pawn,
            ref string cantReason)
        {
            if (!__result || thing?.def == null)
                return;

            if (EquipRestrictUtility.CanEquip(
                pawn,
                thing.def,
                out string reason))
            {
                return;
            }

            __result = false;
            cantReason = reason;
        }

        #endregion

        #region Automatic apparel selection

        /// <summary>
        /// Excludes restricted apparel from automatic outfit
        /// optimization without modifying unrestricted apparel scores.
        /// </summary>
        /// <param name="__result">
        /// The apparel score gain.
        /// </param>
        /// <param name="pawn">
        /// The pawn evaluating the apparel.
        /// </param>
        /// <param name="ap">The candidate apparel.</param>
        /// <returns>
        /// True to continue normal scoring; otherwise false.
        /// </returns>
        public static bool ApparelScoreGainPrefix(
            ref float __result,
            Pawn pawn,
            Apparel ap)
        {
            if (ap?.def == null)
                return true;

            if (EquipRestrictUtility.CanEquip(pawn, ap.def, out _))
                return true;

            // Match the vanilla rejection score for unusable apparel.
            __result = -1000f;

            return false;
        }

        #endregion

        #region Apparel wear jobs

        /// <summary>
        /// Rejects restricted apparel before the wear job reserves
        /// equipment or begins removing conflicting worn apparel.
        /// </summary>
        /// <param name="__instance">The wear job driver.</param>
        /// <param name="__result">The reservation result.</param>
        /// <returns>
        /// True to continue normal reservations; otherwise false.
        /// </returns>
        public static bool WearReservationPrefix(
            JobDriver_Wear __instance,
            ref bool __result)
        {
            if (__instance?.job == null)
                return true;

            Pawn pawn = __instance.pawn;

            Thing target = __instance.job
                .GetTarget(TargetIndex.A).Thing;

            if (target?.def == null)
                return true;

            if (EquipRestrictUtility.CanEquip(
                pawn,
                target.def,
                out _))
            {
                return true;
            }

            __result = false;

            return false;
        }

        #endregion
    }
}
