using RimWorld;
using Verse;

namespace GW4KArmor.Data
{
    /// <summary>
    /// Provides shared texture resolution rules for paintable apparel
    /// and other items supporting tri-color masks.
    /// </summary>
    internal static class ApparelTextureUtility
    {
        #region Texture Resolution

        /// <summary>
        /// Determines whether the target's texture path requires
        /// a body type suffix.
        /// </summary>
        /// <param name="target">
        /// The paintable thing being evaluated.
        /// </param>
        /// <returns>
        /// True when the target uses body-type-specific apparel
        /// textures; otherwise, false.
        /// </returns>
        public static bool NeedsBodyType(Thing target)
        {
            if (!(target is Apparel apparel))
                return false;

            // Preserve the original Framework's texture resolution
            // rules for headgear, eye covers, backpacks and
            // placeholder graphics.
            return apparel.def.apparel.LastLayer !=
                       ApparelLayerDefOf.Overhead &&
                   apparel.def.apparel.LastLayer !=
                       ApparelLayerDefOf.EyeCover &&
                   !apparel.RenderAsPack() &&
                   apparel.WornGraphicPath !=
                       BaseContent.PlaceholderImagePath &&
                   apparel.WornGraphicPath !=
                       BaseContent.PlaceholderGearImagePath;
        }

        /// <summary>
        /// Determines whether the target uses directional
        /// mask textures.
        /// </summary>
        /// <param name="target">
        /// The paintable thing being evaluated.
        /// </param>
        /// <returns>
        /// True when the target is apparel; otherwise, false.
        /// </returns>
        public static bool NeedsRotation(Thing target)
        {
            return target is Apparel;
        }

        #endregion
    }
}
