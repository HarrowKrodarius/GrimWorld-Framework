using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using Verse;

namespace Vehicles_of_Grimworld
{
    /// <summary>
    /// Provides shared graphic sizing functionality for garage door
    /// blueprints and placement previews.
    /// </summary>
    /// <remarks>
    /// Sized graphics are cached by their original graphic instance
    /// and required building footprint to avoid repeatedly creating
    /// equivalent entries in RimWorld's graphic database.
    /// </remarks>
    internal static class GarageDoorGraphicUtility
    {
        #region Fields

        /// <summary>
        /// Stores resized graphics associated with their original
        /// graphic instances.
        /// </summary>
        private static readonly ConditionalWeakTable<
            Graphic,
            Dictionary<IntVec2, Graphic>> SizedGraphics = new();

        #endregion

        #region Graphic Sizing

        /// <summary>
        /// Retrieves a graphic matching the supplied building
        /// footprint without modifying the original graphic.
        /// </summary>
        /// <param name="graphic">
        /// The original graphic to resize.
        /// </param>
        /// <param name="size">
        /// The required building footprint.
        /// </param>
        /// <returns>
        /// A correctly sized graphic, or the original graphic
        /// if resizing is unnecessary or unavailable.
        /// </returns>
        internal static Graphic GetSizedGraphic(
            Graphic graphic,
            IntVec2 size)
        {
            if (graphic == null ||
                graphic == BaseContent.BadGraphic)
            {
                return graphic;
            }

            if (size.x <= 0 || size.z <= 0)
            {
                return graphic;
            }

            Vector2 drawSize = new Vector2(
                size.x,
                size.z);

            // Avoid unnecessary cache lookups when the original
            // graphic already matches the required footprint.
            if (graphic.drawSize == drawSize)
            {
                return graphic;
            }

            // The original garage door definitions use
            // Graphic_Single. Other graphic subclasses may have
            // different initialization requirements.
            if (graphic.GetType() != typeof(Graphic_Single))
            {
                return graphic;
            }

            // Graphic creation must remain on the main thread.
            if (!UnityData.IsInMainThread)
            {
                return graphic;
            }

            Dictionary<IntVec2, Graphic> graphics =
                SizedGraphics.GetOrCreateValue(graphic);

            // Reuse the same sized graphic for repeated requests
            // involving the same source graphic and footprint.
            if (graphics.TryGetValue(
                size,
                out Graphic cachedGraphic))
            {
                return cachedGraphic;
            }

            Graphic sizedGraphic = CreateSizedGraphic(
                graphic,
                drawSize);

            // Do not permanently cache failed graphic requests.
            if (sizedGraphic == null ||
                sizedGraphic == BaseContent.BadGraphic)
            {
                return graphic;
            }

            graphics.Add(size, sizedGraphic);

            return sizedGraphic;
        }

        #endregion

        #region Graphic Creation

        /// <summary>
        /// Creates an independently sized version of a supported
        /// graphic while retaining its rendering configuration.
        /// </summary>
        /// <param name="graphic">
        /// The original graphic.
        /// </param>
        /// <param name="drawSize">
        /// The required drawing dimensions.
        /// </param>
        /// <returns>
        /// The resized graphic returned by RimWorld's graphic
        /// database.
        /// </returns>
        private static Graphic CreateSizedGraphic(
            Graphic graphic,
            Vector2 drawSize)
        {
            GraphicData originalData = graphic.data;

            GraphicData sizedData = null;

            if (originalData != null)
            {
                sizedData = new GraphicData();

                sizedData.CopyFrom(originalData);

                // Preserve rendering configuration fields that
                // GraphicData.CopyFrom does not copy in RimWorld 1.7.
                sizedData.name = originalData.name;

                sizedData.shaderParameters =
                    originalData.shaderParameters;

                sizedData.attachPoints =
                    originalData.attachPoints;

                sizedData.overlayOpacity =
                    originalData.overlayOpacity;

                sizedData.addTopAltitudeBias =
                    originalData.addTopAltitudeBias;

                // Only change the independent graphic data copy.
                sizedData.drawSize = drawSize;
            }

            // Pass the shader parameters and mask configuration
            // explicitly when reconstructing the graphic.
            return GraphicDatabase.Get(
                graphic.GetType(),
                graphic.path,
                graphic.Shader,
                drawSize,
                graphic.Color,
                graphic.ColorTwo,
                sizedData,
                sizedData?.shaderParameters,
                graphic.maskPath);
        }

        #endregion
    }
}
