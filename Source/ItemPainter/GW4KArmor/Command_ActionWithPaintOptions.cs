using System.Collections.Generic;
using GW4KArmor.Data;
using UnityEngine;
using Verse;

namespace GW4KArmor
{
    /// <summary>
    /// Provides a painting command with clipboard options for copying
    /// and pasting tri-color customization settings.
    /// </summary>
    public class Command_ActionWithPaintOptions : Command_Action
    {
        #region Properties

        /// <summary>
        /// Gets or sets the shared clipboard containing copied paint
        /// colors and the selected mask index.
        /// </summary>
        public static (Color[] colors, int maskIndex)? Clipboard
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the tri-color mask component associated
        /// with this command.
        /// </summary>
        public Comp_TriColorMask Comp { get; set; }

        /// <inheritdoc/>
        public override IEnumerable<FloatMenuOption>
            RightClickFloatMenuOptions => GenerateOptions();

        #endregion

        #region Clipboard Operations

        /// <summary>
        /// Copies the current colors and mask index into the shared
        /// painting clipboard.
        /// </summary>
        private void CopyPaintSettings()
        {
            if (Comp == null)
                return;

            Clipboard = (Comp.Copy(), Comp.MaskIndex);
        }

        /// <summary>
        /// Applies copied paint colors and a valid mask index to
        /// the target item.
        /// </summary>
        private void PastePaintSettings()
        {
            if (Comp == null || !Clipboard.HasValue)
                return;

            var copied = Clipboard.Value;

            // Resolve mask requirements using the same rules as
            // the original painter and shared graphic pool.
            bool needsBodyType =
                ApparelTextureUtility.NeedsBodyType(Comp.parent);

            bool needsRotation =
                ApparelTextureUtility.NeedsRotation(Comp.parent);

            var availableIndices =
                Comp.Masks.GetAvailableMaskIndices(
                    Comp.Props.TexPath,
                    needsBodyType,
                    needsRotation);

            // Preserve the current mask when discovery returns no
            // valid variants. Never clamp against an empty list.
            if (availableIndices.Count > 0)
            {
                int index = Mathf.Clamp(
                    copied.maskIndex,
                    0,
                    availableIndices.Count - 1);

                Comp.MaskIndex = availableIndices[index];
            }

            // Colors can still be copied independently of the
            // availability of an alternative mask.
            Comp.Paste(copied.colors);

            Comp.MarkDirty();
        }

        #endregion

        #region Context Menu

        /// <summary>
        /// Generates the available clipboard context menu options.
        /// </summary>
        /// <returns>
        /// The copy and paste painting menu options.
        /// </returns>
        private IEnumerable<FloatMenuOption> GenerateOptions()
        {
            yield return new FloatMenuOption(
                "Copy",
                CopyPaintSettings)
            {
                Disabled = Comp == null
            };

            yield return new FloatMenuOption(
                "Paste",
                PastePaintSettings)
            {
                Disabled = Comp == null || !Clipboard.HasValue
            };
        }

        #endregion
    }
}
