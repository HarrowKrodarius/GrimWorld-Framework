using System.Collections.Generic;
using GW4KArmor.Data;
using JetBrains.Annotations;
using RimWorld;
using Verse;

namespace GW4KArmor
{
    /// <summary>
    /// Defines the tri-color mask palette, textures, and default paint settings for a thing.
    /// </summary>
    public class CompProperties_TriColorMask : CompProperties
    {
        /// <summary>Gets or sets the palette definition containing named preset palettes.</summary>
        public PaletteDef palettePresets;
        /// <summary>Gets or sets the fallback palette used when an item is spawned.</summary>
        public Palette defaultPalette;

        //TODO: discover masks auomatically - DONE, maskCount no longer needed!
        // public int maskCount;
        private MaskTextureStorage _masks;

        /// <summary>
        /// Gets the lazily initialized mask texture storage derived from the parent thing's texture path.
        /// </summary>
        public MaskTextureStorage Masks
        {
            get
            {
                return _masks ??= MaskTextureStorage.GetOrCreate(TexPath);
            }
        }

        /// <summary>Gets or sets the parent thing definition while RimWorld resolves references.</summary>
        public ThingDef Def { get; internal set; }

        /// <summary>
        /// Gets the apparel worn texture or graphic texture used to locate tri-color masks.
        /// </summary>
        public string TexPath
        {
            get
            {
                if (Def == null) return null;
                return Def.apparel?.wornGraphicPath ?? Def.graphicData?.texPath;
            }
        }

        /// <summary>
        /// Initializes this configuration and binds it to <see cref="Comp_TriColorMask"/>.
        /// </summary>
        public CompProperties_TriColorMask()
        {
            this.compClass = typeof(Comp_TriColorMask);
        }

        /// <inheritdoc/>
        public override IEnumerable<string> ConfigErrors(ThingDef parentDef)
        {
            foreach (var error in base.ConfigErrors(parentDef))
                yield return error;

            var texPath = parentDef.apparel?.wornGraphicPath ?? parentDef.graphicData?.texPath;
            if (string.IsNullOrEmpty(texPath))
                yield return "TexPath could not be resolved for mask textures.";
        }
    }
}