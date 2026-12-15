using System;
using GW_Frame.Settings;
using Verse;

namespace Chamber.Settings
{
    /// <summary>
    /// Stores the authoritative settings for indoctrination treatments.
    /// </summary>
    public class SettingsRecord_Chamber : SettingsRecord
    {
        #region Constants

        public const int DefaultDaysToFinish = 10;
        public const int MinimumDaysToFinish = 1;
        public const int MaximumDaysToFinish = 60;

        public const float DefaultBrainDamageChance = 0.6f;
        public const float MinimumBrainDamageChance = 0.01f;
        public const float MaximumBrainDamageChance = 1.0f;

        #endregion

        #region Settings

        /// <summary>
        /// Gets or sets the probability of permanent brain damage
        /// when an indoctrination treatment completes.
        /// </summary>
        public static float brainDamageChance = DefaultBrainDamageChance;

        /// <summary>
        /// Gets or sets the base treatment duration in RimWorld days.
        /// </summary>
        public static int daysToFinish = DefaultDaysToFinish;

        #endregion

        #region Settings lifecycle

        /// <inheritdoc/>
        public override void CastChanges()
        {
            ValidateSettings();

            // Maintain the historical public fields for compatibility.
            // Internal treatment logic reads this settings record directly.
            Building_Chamber.daysToFinish = daysToFinish;
            Building_Chamber.brainDamageChance = brainDamageChance;
        }

        /// <inheritdoc/>
        public override void Reset()
        {
            daysToFinish = DefaultDaysToFinish;
            brainDamageChance = DefaultBrainDamageChance;

            CastChanges();
        }

        /// <inheritdoc/>
        public override void ExposeData()
        {
            Scribe_Values.Look(
                ref brainDamageChance,
                "brainDamageChance",
                DefaultBrainDamageChance,
                forceSave: true);

            Scribe_Values.Look(
                ref daysToFinish,
                "daysToFinish",
                DefaultDaysToFinish,
                forceSave: true);

            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                CastChanges();
            }
        }

        #endregion

        #region Validation

        /// <summary>
        /// Restores invalid settings and enforces the supported ranges.
        /// </summary>
        public static void ValidateSettings()
        {
            // Recover from the historical missing-duration default.
            if (daysToFinish <= 0)
            {
                daysToFinish = DefaultDaysToFinish;
            }

            daysToFinish = Math.Clamp(
                daysToFinish,
                MinimumDaysToFinish,
                MaximumDaysToFinish);

            if (float.IsNaN(brainDamageChance) ||
                float.IsInfinity(brainDamageChance))
            {
                brainDamageChance = DefaultBrainDamageChance;
            }

            brainDamageChance = Math.Clamp(
                brainDamageChance,
                MinimumBrainDamageChance,
                MaximumBrainDamageChance);
        }

        #endregion
    }
}