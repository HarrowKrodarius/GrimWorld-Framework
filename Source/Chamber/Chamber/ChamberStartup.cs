using Chamber.Settings;
using Verse;
using GWSettings = GW_Frame.Settings;

namespace Chamber
{
    /// <summary>
    /// Initializes Chamber settings and registers the settings interface
    /// with the GrimWorld Framework.
    /// </summary>
    [StaticConstructorOnStartup]
    public static class ChamberStartup
    {
        #region Initialization

        static ChamberStartup()
        {
            if (!GWSettings.Settings.Instance
                .TryGetModSettings<SettingsRecord_Chamber>(
                    out var settings))
            {
                Log.Error(
                    "[GrimWorld] Unable to initialize Chamber settings.");

                return;
            }

            settings.CastChanges();

            GWSettings.SettingsTabRecord_Main.RegisterSection(
                "IndoctrinationChamber_SettingsTitle".Translate(),
                listing => DrawSettings(listing, settings));
        }

        #endregion

        #region Settings interface

        /// <summary>
        /// Draws the Chamber-specific settings controls.
        /// </summary>
        /// <param name="listing">
        /// The Framework settings listing.
        /// </param>
        /// <param name="settings">
        /// The registered Chamber settings record.
        /// </param>
        private static void DrawSettings(
            Listing_Standard listing,
            SettingsRecord_Chamber settings)
        {
            SettingsRecord_Chamber.ValidateSettings();

            float previousChance =
                SettingsRecord_Chamber.brainDamageChance;

            int previousDays =
                SettingsRecord_Chamber.daysToFinish;

            listing.Label(
                "IndoctrinationChamber_SettingsBrainDamageChance"
                .Translate((previousChance * 100f).ToString("F0")));

            SettingsRecord_Chamber.brainDamageChance =
                listing.Slider(
                    previousChance,
                    SettingsRecord_Chamber.MinimumBrainDamageChance,
                    SettingsRecord_Chamber.MaximumBrainDamageChance);

            listing.Gap();

            listing.Label(
                "IndoctrinationChamber_SettingsDaysToFinish"
                .Translate(previousDays));

            SettingsRecord_Chamber.daysToFinish =
                (int)listing.Slider(
                    previousDays,
                    SettingsRecord_Chamber.MinimumDaysToFinish,
                    SettingsRecord_Chamber.MaximumDaysToFinish);

            if (previousChance !=
                    SettingsRecord_Chamber.brainDamageChance ||
                previousDays !=
                    SettingsRecord_Chamber.daysToFinish)
            {
                settings.CastChanges();
            }

            listing.Gap();

            listing.Label(
                "IndoctrinationChamber_SettingsExplanation".Translate());

            listing.Gap();

            if (listing.ButtonText("IndoctrinationChamber_SettingsReset".Translate()))
            {
                settings.Reset();
            }
        }

        #endregion
    }
}