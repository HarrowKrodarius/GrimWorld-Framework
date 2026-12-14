using RimWorld;
using Verse;

namespace Vehicles_of_Grimworld
{
    /// <summary>
    /// Represents a garage door construction blueprint with
    /// rendering dimensions matching its building footprint.
    /// </summary>
    /// <remarks>
    /// The original class name and namespace are preserved for
    /// compatibility with existing ThingDefs and saved games.
    /// </remarks>
    public class Blueprint_GarageDoor : Blueprint_Build
    {
        #region Blueprint Rendering

        private Graphic _sourceGraphic;
        private Graphic _sizedGraphic;
        private IntVec2 _cachedSize;

        /// <inheritdoc />
        public override Graphic Graphic
        {
            get
            {
                Graphic sourceGraphic = base.Graphic;

                if (sourceGraphic == null || def == null)
                {
                    return sourceGraphic;
                }

                IntVec2 size = def.size;

                // Rebuild the cached graphic if the underlying
                // blueprint graphic or building size changes.
                if (_sizedGraphic == null ||
                    !ReferenceEquals(
                        _sourceGraphic,
                        sourceGraphic) ||
                    _cachedSize != size)
                {
                    _sourceGraphic = sourceGraphic;
                    _cachedSize = size;

                    _sizedGraphic =
                        GarageDoorGraphicUtility.GetSizedGraphic(
                            sourceGraphic,
                            size);
                }

                return _sizedGraphic;
            }
        }

        #endregion
    }
}