using System;
using ColorPicker;
using System.Collections.Generic;
using System.Linq;
using GW4KArmor.Data;
using RimWorld;
using UnityEngine;
using Verse;

namespace GW4KArmor.UI
{
    /// <summary>Window for painting colors across multiple equipped apparel items.</summary>
    public sealed class Window_MultiApparelPainter : Window
    {
        // The pawn and its paintable apparel define the complete editing session.
        private readonly Pawn pawn;
        private readonly List<ApparelPaintState> states;
        private readonly PawnPaintPreview preview;

        // Index 0 represents General; each remaining index represents one apparel state.
        private int selectedTab;

        // The General tab stores shared values until an individual apparel tab is selected.
        private readonly Color[] generalColors = new Color[3];

        private readonly ColorPickerWidget colorPicker;
        private readonly List<TabRecord> colorTabs;

        private int selectedColorIndex;
        private bool updatingColorPicker;
        private string paletteName = "My Palette";

        private Color[] ActiveColors =>
            SelectedState?.PreviewColors ?? generalColors;

        private const float SidebarWidth = 448f;
        private const float PatternWidth = 256f;
        private const float ButtonsHeight = 70f;

        /// <summary>
        /// Gets the initial window size used when RimWorld creates this dialog.
        /// </summary>
        public override Vector2 InitialSize =>
            new Vector2(1500f, 800f);

        private ApparelPaintState SelectedState =>
            selectedTab > 0 && selectedTab <= states.Count
                ? states[selectedTab - 1]
                : null;

        /// <summary>
        /// Opens the multi-apparel painter for a living player-owned pawn that has paintable worn apparel.
        /// </summary>
        /// <param name="pawn">The pawn whose paintable apparel will be edited.</param>
        public static void OpenWindowFor(Pawn pawn)
        {
            // Reject unusable pawns before constructing or opening a preview state.
            if (pawn == null ||
                pawn.Destroyed ||
                pawn.Dead ||
                pawn.Faction != Faction.OfPlayer ||
                pawn.apparel == null)
                return;

            var states = pawn.apparel.WornApparel
                .Select(a => a.GetComp<Comp_TriColorMask>())
                .Where(c => c != null)
                .Select(c => new ApparelPaintState(c))
                .ToList();

            if (states.Count == 0)
                return;

            Find.WindowStack.Add(
                new Window_MultiApparelPainter(pawn, states));
        }

        private Window_MultiApparelPainter(
            Pawn pawn,
            List<ApparelPaintState> states)
        {
            this.pawn = pawn;
            this.states = states;

            preview = new PawnPaintPreview(pawn, states);

            // General starts with the first apparel item's preview so the picker has an initial value.
            Array.Copy(states[0].PreviewColors, generalColors, 3);

            colorTabs = new List<TabRecord> {
                new TabRecord("Color 1", () => SelectColor(0), true),
                new TabRecord("Color 2", () => SelectColor(1), false),
                new TabRecord("Color 3", () => SelectColor(2), false)
            };

            colorPicker = new ColorPickerWidget(
                generalColors[0],
                OnColorChanged
            );

            SelectColor(0);

            closeOnClickedOutside = false;
            preventCameraMotion = false;
            forcePause = true;
            resizeable = true;
            draggable = true;
            doCloseX = true;
        }

        private void SelectColor(int index)
        {
            selectedColorIndex = index;

            // Prevent the color-picker callback from treating synchronous value assignment as a user edit.
            updatingColorPicker = true;

            try
            {
                var color = ActiveColors[index];

                colorPicker.R = color.r;
                colorPicker.G = color.g;
                colorPicker.B = color.b;
                colorPicker.A = color.a;
            }
            finally
            {
                updatingColorPicker = false;
            }

            RefreshColorTabs();
        }

        private void RefreshColorTabs()
        {
            for (int i = 0; i < colorTabs.Count; i++)
            {
                colorTabs[i].selected = i == selectedColorIndex;

                colorTabs[i].label =
                    $"<color=#{ColorUtility.ToHtmlStringRGB(ActiveColors[i])}>" +
                    $"██</color> Color {i + 1}";
            }
        }

        private void OnColorChanged(Color color)
        {
            // Ignore assignments performed while the picker is being synchronized.
            if (updatingColorPicker)
                return;

            if (ActiveColors[selectedColorIndex].Equals(color))
                return;

            ActiveColors[selectedColorIndex] = color;

            if (SelectedState == null)
            {
                // General edits fan out immediately to every apparel preview.
                foreach (var state in states)
                {
                    state.PreviewColors[selectedColorIndex] = color;
                }
            }

            RefreshColorTabs();
            preview.Invalidate();
        }

        /// <inheritdoc/>
        public override void DoWindowContents(Rect inRect)
        {
            // Close the window if equipment or pawn ownership changes during editing.
            if (!ValidatePawn())
            {
                Close();
                return;
            }

            var tabsRect = inRect.TopPartPixels(40f);

            var contentRect = new Rect(
                inRect.x,
                tabsRect.yMax + 10f,
                inRect.width,
                inRect.height - 50f
            );

            DrawTabs(tabsRect);

            var rightPart = contentRect
                .RightPartPixels(SidebarWidth);

            var center = new Rect(
                contentRect.x,
                contentRect.y,
                contentRect.width - SidebarWidth - 10f,
                contentRect.height
            );

            if (SelectedState != null)
            {
                var leftPart = center
                    .LeftPartPixels(PatternWidth);

                // Pattern controls reserve the left side only when a specific apparel item is selected.
                DrawPatternPanel(leftPart);

                center.xMin = leftPart.xMax + 10f;
            }

            DrawPawnPreview(center);
            DrawColorPanel(rightPart);
        }

        private bool ValidatePawn()
        {
            // Invalidate the editing session if ownership, life state, or worn apparel state changes.
            return pawn != null &&
                   !pawn.Destroyed &&
                   !pawn.Dead &&
                   pawn.Faction == Faction.OfPlayer &&
                   states.All(s =>
                       s.IsValid &&
                       s.Apparel.Wearer == pawn);
        }

        private void DrawTabs(Rect rect)
        {
            // General applies a color to all apparel; item tabs limit edits to one preview state.
            var tabs = new List<TabRecord>
            {
                new TabRecord(
                    "General",
                    () => SelectTab(0),
                    selectedTab == 0)
            };

            for (int i = 0; i < states.Count; i++)
            {
                int index = i + 1;

                tabs.Add(new TabRecord(
                    states[i].Label,
                    () => SelectTab(index),
                    selectedTab == index
                ));
            }

            rect.y = rect.yMax;
            TabDrawer.DrawTabs(rect, tabs);
        }

        private void SelectTab(int index)
        {
            selectedTab = index;
            SelectColor(selectedColorIndex);
        }

        private void DrawPawnPreview(Rect rect)
        {
            var buttonsRect = rect
                .BottomPartPixels(ButtonsHeight);

            var previewRect = rect
                .TopPartPixels(rect.height - ButtonsHeight);

            var titleRect = previewRect
                .TopPartPixels(40f);

            using (new TempAnchor(TextAnchor.UpperCenter))
            {
                Widgets.Label(
                    titleRect,
                    "<size=28><b>" +
                    pawn.LabelShortCap +
                    "</b></size>");
            }

            previewRect.yMin += 45f;

            float size = Mathf.Max(
                1f,
                Mathf.Min(
                    previewRect.width - 120f,
                    previewRect.height - 20f));

            var textureRect = new Rect(
                previewRect.center.x - size / 2f,
                previewRect.center.y - size / 2f,
                size,
                size
            );

            var texture = preview.GetTexture();

            if (texture != null)
            {
                GUI.DrawTexture(
                    textureRect,
                    texture,
                    ScaleMode.ScaleToFit);
            }

            var leftButton = new Rect(
                textureRect.xMin - 55f,
                textureRect.center.y - 25f,
                50f,
                50f
            );

            var rightButton = new Rect(
                textureRect.xMax + 5f,
                textureRect.center.y - 25f,
                50f,
                50f
            );

            if (Widgets.ButtonText(leftButton, "<"))
                preview.RotateLeft();

            if (Widgets.ButtonText(rightButton, ">"))
                preview.RotateRight();

            DrawMainButtons(buttonsRect);
        }

        private void DrawPatternPanel(Rect rect)
        {
            Widgets.DrawMenuSection(rect);

            Widgets.Label(
                rect.ContractedBy(10f),
                "Pattern Selection");
        }

        private void DrawColorPanel(Rect rect)
        {
            float pickerHeight = TabDrawer.TabHeight + 250f;

            var pickerSection = rect.TopPartPixels(pickerHeight);
            var paletteSection = rect.BottomPartPixels(
                rect.height - pickerHeight - 10f
            );

            var tabRect = pickerSection.TopPartPixels(
                TabDrawer.TabHeight
            );

            var pickerRect = pickerSection.BottomPartPixels(
                pickerSection.height - TabDrawer.TabHeight
            );

            tabRect.y = tabRect.yMax;

            Widgets.DrawMenuSection(pickerRect);
            TabDrawer.DrawTabs(tabRect, colorTabs);

            var innerRect = pickerRect.ContractedBy(5f);
            var colorRect = innerRect.TopPartPixels(210f);

            colorPicker.Draw(colorRect);

            OnColorChanged(colorPicker.curColour);

            Widgets.DrawMenuSection(paletteSection);

            Widgets.Label(
                paletteSection.ContractedBy(10f),
                "Palette Selection"
            );
        }

        private void DrawMainButtons(Rect rect)
        {
            if (Widgets.ButtonText(
                rect.LeftHalf().ContractedBy(5f),
                "Save All"))
            {
                // Save commits the preview values and refreshes RimWorld's rendered graphics.
                foreach (var state in states)
                    state.Save();

                pawn.Drawer.renderer.SetAllGraphicsDirty();
                preview.Invalidate();

                Messages.Message(
                    "Applied successfully!",
                    MessageTypeDefOf.NeutralEvent,
                    false);
            }

            if (Widgets.ButtonText(
                rect.RightHalf().ContractedBy(5f),
                "Revert All"))
            {
                // Revert restores each item to the values captured when its editing state was created.
                foreach (var state in states)
                    state.Revert();

                preview.Invalidate();
            }
        }

        /// <inheritdoc/>
        public override void PostClose()
        {
            try
            {
                preview.Dispose();
            }
            finally
            {
                base.PostClose();
            }
        }
    }
}
