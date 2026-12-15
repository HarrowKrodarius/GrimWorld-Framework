using HarmonyLib;
using Verse;

namespace WeaponSwitch
{
    /// <summary>
    /// Initializes the shared GrimWorld weapon switching
    /// implementation and detects optional CE integration.
    /// </summary>
    public class WeaponSwitchMod : Mod
    {
        #region Constants

        private const string HarmonyId =
            "WeaponSwitch.Mod";

        private const string CEPackageId =
            "CETeam.CombatExtended";

        #endregion

        #region Public compatibility state

        /// <summary>
        /// Indicates whether Combat Extended is active.
        /// Preserved as a public field for compatibility
        /// with the original implementation.
        /// </summary>
        public static bool CEActive =
            ModsConfig.IsActive(CEPackageId);

        /// <summary>
        /// The historical implied weapon switching job.
        /// </summary>
        public static JobDef WS_SwitchWeapon;

        #endregion

        #region Initialization

        /// <summary>
        /// Initializes the weapon switching Harmony patches.
        /// </summary>
        /// <param name="content">
        /// The Framework mod content pack.
        /// </param>
        public WeaponSwitchMod(
            ModContentPack content)
            : base(content)
        {
            CEActive =
                ModsConfig.IsActive(CEPackageId);

            var harmony = new Harmony(HarmonyId);

            harmony.PatchAll(
                typeof(WeaponSwitchMod).Assembly);
        }

        #endregion
    }
}
