using LudeonTK;

namespace GrimworldItemLimit
{
    /// <summary>Exposes development-menu actions for inspecting and resetting crafting limits.</summary>
    public class DebugActions
    {
        [DebugAction("Grimworld Framework", "Reset all crafting limits", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void ResetLimits()
        {
            ItemsCraftedLibrary.GetCurrentLibrary().Reset();
        }
    }
}