using Verse;

namespace WeaponSwitch
{
    /// <summary>
    /// Defines a configurable transition from one weapon mode
    /// to another.
    /// </summary>
    public class WeaponSwitchOption : IExposable
    {
        #region Configuration

        /// <summary>
        /// Optional custom label for the switching command.
        /// </summary>
        public string label;

        /// <summary>
        /// Optional description of the switching command.
        /// </summary>
        public string description;

        /// <summary>
        /// Optional texture path for the switching command.
        /// </summary>
        public string texPath;

        /// <summary>
        /// The destination weapon definition.
        /// </summary>
        public ThingDef weapon;

        /// <summary>
        /// Whether compatible ammunition should be transferred
        /// between weapon modes when Combat Extended is active.
        /// </summary>
        public bool retainAmmoOnTransfer;

        /// <summary>
        /// The number of ticks required to switch weapon modes.
        /// A value of zero represents an immediate transition.
        /// </summary>
        public int ticksToSwitchWeapon;

        /// <summary>
        /// Optional sound played after a successful switch.
        /// </summary>
        public SoundDef sound;

        #endregion

        #region Serialization

        /// <inheritdoc/>
        public void ExposeData()
        {
            // Preserve the original serialized field names
            // and default values.
            Scribe_Defs.Look(
                ref weapon,
                "weapon");

            Scribe_Values.Look(
                ref retainAmmoOnTransfer,
                "retainAmmoOnTransfer",
                false);

            Scribe_Values.Look(
                ref ticksToSwitchWeapon,
                "ticksToSwitchWeapon",
                0);

            // Preserve presentation and sound configuration
            // when a pending switching job is saved.
            Scribe_Values.Look(
                ref label,
                "label");

            Scribe_Values.Look(
                ref description,
                "description");

            Scribe_Values.Look(
                ref texPath,
                "texPath");

            Scribe_Defs.Look(
                ref sound,
                "sound");
        }

        #endregion
    }
}
