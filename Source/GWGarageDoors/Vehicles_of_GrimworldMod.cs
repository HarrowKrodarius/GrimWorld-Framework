using HarmonyLib;
using Verse;

namespace Vehicles_of_Grimworld
{
    /// <summary>
    /// Initializes the GrimWorld garage door implementation
    /// and registers its Harmony patches.
    /// </summary>
    /// <remarks>
    /// The original initialization class, namespace, and Harmony
    /// owner identifier are preserved for compatibility.
    /// </remarks>
    public class Vehicles_of_GrimworldMod : Mod
    {
        #region Constants

        /// <summary>
        /// The original Harmony owner identifier used by
        /// the GrimWorld garage door implementation.
        /// </summary>
        private const string ModName =
            "Vehicles_of_Grimworld.Mod";

        #endregion

        #region Fields

        private readonly Harmony _harmony;

        #endregion

        #region Initialization

        /// <summary>
        /// Initializes the garage door module and registers
        /// the Harmony patches contained in its assembly.
        /// </summary>
        /// <param name="content">
        /// The RimWorld mod content pack containing the
        /// garage door implementation.
        /// </param>
        public Vehicles_of_GrimworldMod(
            ModContentPack content)
            : base(content)
        {
            _harmony = new Harmony(ModName);

            // Explicitly restrict patch discovery to this
            // assembly instead of relying on implicit
            // calling assembly detection.
            _harmony.PatchAll(
                typeof(Vehicles_of_GrimworldMod).Assembly);

            Log.Message(
                "[GrimWorld] Garage door Harmony patches initialized.");
        }

        #endregion
    }
}