using HarmonyLib;
using Verse;

namespace Vehicles_of_Grimworld.Patches
{
    /// <summary>
    /// Corrects garage door placement preview dimensions without
    /// modifying the original shared ThingDef graphic.
    /// </summary>
    [HarmonyPatch(
        typeof(GhostDrawer),
        nameof(GhostDrawer.DrawGhostThing))]
    public static class GhostDrawer_DrawGhostThing
    {
        #region Harmony Patches

        /// <summary>
        /// Supplies a correctly sized base graphic before RimWorld
        /// generates the placement ghost for a garage door.
        /// </summary>
        /// <param name="thingDef">
        /// The building definition being previewed.
        /// </param>
        /// <param name="baseGraphic">
        /// The graphic used by RimWorld to generate the
        /// placement preview.
        /// </param>
        public static void Prefix(
            ThingDef thingDef,
            ref Graphic baseGraphic)
        {
            if (thingDef == null ||
                thingDef.thingClass == null)
            {
                return;
            }

            // Leave all unrelated buildings and placement
            // previews completely unaffected.
            if (!typeof(GarageDoor).IsAssignableFrom(
                thingDef.thingClass))
            {
                return;
            }

            // Follow the same fallback behavior as the original
            // RimWorld GhostDrawer implementation.
            Graphic sourceGraphic =
                baseGraphic ?? thingDef.graphic;

            if (sourceGraphic == null)
            {
                return;
            }

            // Replace only the graphic argument used by this
            // invocation. Never mutate the shared ThingDef graphic.
            baseGraphic =
                GarageDoorGraphicUtility.GetSizedGraphic(
                    sourceGraphic,
                    thingDef.size);
        }

        #endregion
    }
}