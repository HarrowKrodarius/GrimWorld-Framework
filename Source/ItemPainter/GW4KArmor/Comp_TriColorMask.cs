using System.Collections.Generic;
using GW4KArmor.Data;
using GW4KArmor.UI;
using RimWorld;
using UnityEngine;
using Verse;

namespace GW4KArmor
{
    /// <summary>
    /// Stores the mask selection and tri-color paint values for a paintable apparel thing.
    /// </summary>
    public class Comp_TriColorMask : ThingComp
    {
        /// <summary>Gets or sets the currently selected mask texture index.</summary>
        public int MaskIndex;
        private Color? colorOne;
        private Color? colorTwo;
        private Color? colorThree;
        private CompColorable colorComp;

        /// <summary>Gets the thing-comp configuration that defines the available masks and default palette.</summary>
        public CompProperties_TriColorMask Props => props as CompProperties_TriColorMask;

        /// <summary>Gets the mask texture storage associated with this thing.</summary>
        public MaskTextureStorage Masks => Props.Masks;

        /// <summary>Gets the definition of the parent thing.</summary>
        public ThingDef Def => parent.def;

        /*public Color? ColorOne
        {
            get
            {
                var compColorable = colorComp;
                return compColorable is { Active: true } ? colorComp.Color : colorOne;
            }
            set
            {
                if (colorComp == null)
                    colorOne = value;
                else if(value.HasValue)
                    colorComp.SetColor(value.Value);
            }
        }*/

        /// <summary>
        /// Gets or sets the primary color. Assigning a value also updates an attached
        /// <see cref="CompColorable"/> component when one is present.
        /// </summary>
        public Color ColorOne
        {
            get => colorOne ?? Color.white;
            set
            {
                colorComp?.SetColor(value);
                colorOne = value;
            }
        }

        /// <summary>Gets or sets the secondary paint color.</summary>
        public Color ColorTwo
        {
            get => colorTwo ?? Color.white;
            set => colorTwo = value;
        }

        /// <summary>Gets or sets the tertiary paint color.</summary>
        public Color ColorThree
        {
            get => colorThree ?? Color.white;
            set => colorThree = value;
        }

        /// <summary>
        /// Copies the three paint colors into a new array.
        /// </summary>
        /// <returns>An array containing primary, secondary, and tertiary colors.</returns>
        public Color[] Copy()
        {
            return new[]
            {
            ColorOne,
            ColorTwo,
            ColorThree
        };
        }

        /// <summary>
        /// Applies three paint colors in primary, secondary, tertiary order.
        /// </summary>
        /// <param name="colors">The color array to apply. It must contain at least three entries.</param>
        public void Paste(Color[] colors)
        {
            // Keep this explicit so copy/paste operations always preserve channel order.
            ColorOne = colors[0];
            ColorTwo = colors[1];
            ColorThree = colors[2];
        }

        /// <summary>
        /// Notifies the parent thing that its rendered color has changed.
        /// </summary>
        public void MarkDirty()
        {
            parent?.Notify_ColorChanged();
        }

        /// <inheritdoc/>
        public override void PostSpawnSetup(bool respawningAfterLoad)
        {
            base.PostSpawnSetup(respawningAfterLoad);
            colorComp = parent.GetComp<CompColorable>();

            if (respawningAfterLoad) return;
            // A spawned item receives its thing-def palette only when no paint state was loaded.
            if (Props.defaultPalette != null && colorOne == null && colorTwo == null && colorThree == null)
            {
                ColorOne = Props.defaultPalette.colorA;
                colorTwo = Props.defaultPalette.colorB;
                colorThree = Props.defaultPalette.colorC;
            }
        }

        /// <inheritdoc/>
        public override void Notify_Equipped(Pawn pawn)
        {
            if (pawn.kindDef.HasModExtension<DefaultPaletteExtension>())
            {
                var extension = pawn.kindDef.GetModExtension<DefaultPaletteExtension>();
                var palette = extension.defaultPalette;
                ColorOne = palette.colorA;
                colorTwo = palette.colorB;
                colorThree = palette.colorC;
            }
            else if (Props.defaultPalette != null && colorOne == null && colorTwo == null && colorThree == null)
            {
                ColorOne = Props.defaultPalette.colorA;
                colorTwo = Props.defaultPalette.colorB;
                colorThree = Props.defaultPalette.colorC;
            }
        }

        /// <inheritdoc/>
        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref colorOne, "colorOne", Color.white);
            Scribe_Values.Look(ref colorTwo, "colorTwo", Color.white);
            Scribe_Values.Look(ref colorThree, "colorThree", Color.white);
            Scribe_Values.Look(ref MaskIndex, "maskIndex");

            // Reapply graphics after save-load so the parent thing no longer retains stale colors.
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
                MarkDirty();
        }

        private Gizmo_Paintable _gizmo;
        private Gizmo_PaintableMulti _gizmoMulti;

        /// <summary>
        /// Gets the single-apparel painting gizmo, creating and caching it on first use.
        /// </summary>
        internal Gizmo_Paintable PaintGizmo
        {
            get
            {
                var isDisabled = false;
                if (parent is Apparel apparel)
                {
                    if (apparel.Wearer != null)
                        isDisabled = apparel.Wearer.Faction != Faction.OfPlayer;
                    else if (apparel.Faction != null)
                        isDisabled = apparel.Faction != Faction.OfPlayer;
                }

                Gizmo_Paintable gizm;

                if (_gizmo != null) gizm = _gizmo;
                else gizm = _gizmo = new Gizmo_Paintable
                {
                    paintComp = this,
                    defaultLabel = "Set Colors",
                    alsoClickIfOtherInGroupClicked = true,
                    action = () => { Window_ItemPainter.OpenWindowFor(parent); }
                };

                gizm.defaultDesc = isDisabled
                ? "Cannot change colors on other faction!"
                : "Left-click to customize all paintable apparel.\n" +
                "Right-click to customize an individual item.";
                gizm.disabled = isDisabled;
                return gizm;
            }
        }

        /// <summary>
        /// Gets the equipped-apparel painting gizmo, creating and caching it on first use.
        /// </summary>
        public Gizmo_PaintableMulti PaintGizmoMulti
        {
            get
            {
                bool isDisabled = !(parent is Apparel apparel && apparel.Wearer.Faction == Faction.OfPlayer);

                Gizmo_PaintableMulti gizm;

                if (_gizmoMulti != null) gizm = _gizmoMulti;
                else gizm = _gizmoMulti = new Gizmo_PaintableMulti
                {
                    pawn = ParentHolder as Pawn,
                    defaultLabel = "Color Apparel",
                    alsoClickIfOtherInGroupClicked = true,
                };

                gizm.defaultDesc = isDisabled
                    ? "Cannot change colors on other faction!"
                    : "Change the 3 colors of an equipped colorable item!";
                gizm.disabled = isDisabled;
                return gizm;
            }
        }

        /// <inheritdoc/>
        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            foreach (var gizmo in base.CompGetGizmosExtra())
            {
                yield return gizmo;
            }
            yield return PaintGizmo;
        }
    }
}