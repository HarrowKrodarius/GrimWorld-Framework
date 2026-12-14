using System;
using UnityEngine;
using RimWorld;
using Verse;

namespace GW4KArmor.Data
{
    /// <summary>Captures original and preview paint state for one apparel item.</summary>
    public sealed class ApparelPaintState
    {
        public Comp_TriColorMask Comp { get; }

        public Apparel Apparel => Comp.parent as Apparel;

        public Color[] OriginalColors { get; private set; }

        public int OriginalMaskIndex { get; private set; }

        public Color[] PreviewColors { get; private set; }

        public int PreviewMaskIndex { get; set; }

        public string Label => Comp.parent.LabelCap.ToString();

        public bool IsValid =>
            Apparel != null &&
            !Apparel.Destroyed;

        public bool HasChanges =>
            PreviewMaskIndex != OriginalMaskIndex ||
            !PreviewColors[0].Equals(OriginalColors[0]) ||
            !PreviewColors[1].Equals(OriginalColors[1]) ||
            !PreviewColors[2].Equals(OriginalColors[2]);

        public ApparelPaintState(Comp_TriColorMask comp)
        {
            Comp = comp ?? throw new ArgumentNullException(nameof(comp));

            OriginalColors = comp.Copy();
            OriginalMaskIndex = comp.MaskIndex;

            PreviewColors = (Color[])OriginalColors.Clone();
            PreviewMaskIndex = OriginalMaskIndex;
        }

        public void SetColors(Color[] colors)
        {
            if (colors == null || colors.Length != 3)
            {
                throw new ArgumentException(
                    "Exactly three colors are required.",
                    nameof(colors)
                );
            }

            Array.Copy(colors, PreviewColors, 3);
        }

        public void SetPalette(Palette palette)
        {
            if (palette == null)
                return;

            PreviewColors[0] = palette.colorA;
            PreviewColors[1] = palette.colorB;
            PreviewColors[2] = palette.colorC;
        }

        public void Revert()
        {
            PreviewColors = (Color[])OriginalColors.Clone();
            PreviewMaskIndex = OriginalMaskIndex;
        }

        public void Save()
        {
            if (!IsValid || !HasChanges)
                return;

            Comp.MaskIndex = PreviewMaskIndex;
            Comp.Paste(PreviewColors);
            Comp.MarkDirty();

            OriginalColors = Comp.Copy();
            OriginalMaskIndex = Comp.MaskIndex;
        }
    }
}
