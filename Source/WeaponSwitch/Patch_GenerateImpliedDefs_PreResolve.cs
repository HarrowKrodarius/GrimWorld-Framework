using HarmonyLib;
using RimWorld;
using Verse;

namespace WeaponSwitch
{
    /// <summary>
    /// Registers the historical weapon switching job
    /// during RimWorld's implied definition generation.
    /// </summary>
    [HarmonyPatch(
        typeof(DefGenerator),
        nameof(DefGenerator.GenerateImpliedDefs_PreResolve))]
    public class Patch_GenerateImpliedDefs_PreResolve
    {
        #region Constants

        private const string JobDefName =
            "WS_SwitchWeapon";

        #endregion

        #region Harmony patch

        /// <summary>
        /// Registers the switching job or reuses its
        /// existing definition during definition reloads.
        /// </summary>
        [HarmonyPostfix]
        public static void Postfix()
        {
            JobDef existing =
                DefDatabase<JobDef>
                    .GetNamedSilentFail(JobDefName);

            if (existing != null)
            {
                if (existing.driverClass !=
                    typeof(JobDriver_SwitchWeapon))
                {
                    Log.Error(
                        "[GrimWorld WeaponSwitch] " +
                        "The existing WS_SwitchWeapon job " +
                        "uses an unexpected job driver.");

                    WeaponSwitchMod.WS_SwitchWeapon =
                        null;

                    return;
                }

                WeaponSwitchMod.WS_SwitchWeapon =
                    existing;

                return;
            }

            JobDef definition = new JobDef
            {
                defName = JobDefName,
                driverClass =
                    typeof(JobDriver_SwitchWeapon)
            };

            DefGenerator.AddImpliedDef(
                definition,
                false);

            WeaponSwitchMod.WS_SwitchWeapon =
                DefDatabase<JobDef>
                    .GetNamedSilentFail(JobDefName)
                ?? definition;
        }

        #endregion
    }
}
