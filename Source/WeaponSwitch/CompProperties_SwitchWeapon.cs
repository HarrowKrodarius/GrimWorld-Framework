using System.Collections.Generic;
using Verse;

namespace WeaponSwitch
{
    /// <summary>
    /// Configures the weapon modes available to a switchable
    /// weapon.
    /// </summary>
    public class CompProperties_SwitchWeapon : CompProperties
    {
        #region Configuration

        /// <summary>
        /// The configured destination weapon modes and their
        /// associated switching behavior.
        /// </summary>
        public List<WeaponSwitchOption> weaponsToSwitch =
            new List<WeaponSwitchOption>();

        #endregion

        #region Initialization

        /// <summary>
        /// Initializes the component properties and registers
        /// the corresponding weapon switching component.
        /// </summary>
        public CompProperties_SwitchWeapon()
        {
            compClass = typeof(CompSwitchWeapon);
        }

        #endregion
    }
}
