// GrimWorld Framework [Unofficial Continuation]
// Original implementation: Original GrimWorld Team
// RimWorld 1.7 migration: Harrow Krodarius

using System;
using HarmonyLib;
using Verse;

namespace ShieldApparel
{
    /// <summary>
    /// Initializes the Harmony patches used by the GrimWorld
    /// shield apparel rendering system.
    /// </summary>
    [StaticConstructorOnStartup]
    public static class Start
    {
        #region Configuration

        /// <summary>
        /// Identifies the Harmony patches owned by this assembly.
        /// </summary>
        private const string HarmonyId =
            "Rimworld.Grimworld.Framework.ShieldApparel";

        private const string LogPrefix = "[ShieldApparel] ";

        #endregion

        #region Initialization

        static Start()
        {
            try
            {
                var harmony = new Harmony(HarmonyId);

                harmony.PatchAll(typeof(Start).Assembly);

                Log.Message(
                    LogPrefix +
                    "Shield apparel rendering patches initialized.");
            }
            catch (Exception exception)
            {
                Log.Error(
                    LogPrefix +
                    "Failed to initialize shield apparel rendering patches:\n" +
                    exception);
            }
        }

        #endregion
    }
}
