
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
    /// <summary>
    /// Window for painting colors and selecting patterns across
    /// multiple equipped apparel items.
    /// </summary>
    /// <remarks>
    /// Customization changes are stored independently for each apparel
    /// item and rendered through a temporary pawn preview.
    /// Actual apparel properties are only modified when Save All is used.
    /// </remarks>
    public sealed class Window_MultiApparelPainter : Window
    {
        // The pawn and its paintable apparel define the complete editing session.
        private readonly Pawn pawn;
        private readonly List<ApparelPaintState> states;
        private readonly PawnPaintPreview preview;

        // Index 0 represents General; each remaining index represents one apparel state.
        private int selectedTab;

        // General displays a shared scheme without automatically overwriting individual colors.
        private readonly Color[] generalColors = new Color[3];

        private readonly ColorPickerWidget colorPicker;
        private readonly List<TabRecord> colorTabs;

        private int selectedColorIndex;
        private bool updatingColorPicker;
        private string paletteName = "My Palette";

        // Independent scroll positions prevent one panel from affecting another.
        private Vector2 tabScroll;
        private Vector2 patternScroll;
        private Vector2 paletteScroll;

        // Reuse thumbnail materials instead of allocating new materials every GUI frame.
        private readonly Dictionary<(ApparelPaintState, int), Material>
            patternMaterials =
                new Dictionary<(ApparelPaintState, int), Material>();

        // Maintain independent materials for apparel palette thumbnails.
        // Palette previews must not overwrite pattern thumbnail materials.
        private readonly Dictionary<(ApparelPaintState, Palette), Material>
            paletteMaterials =
                new Dictionary<(ApparelPaintState, Palette), Material>();

        private const float SidebarWidth = 448f;
        private const float PatternWidth = 256f;
        private const float ButtonsHeight = 70f;

        /// <summary>
        /// Gets the initial window size used when RimWorld creates this dialog.
        /// </summary>
        public override Vector2 InitialSize =>
            new Vector2(1500f, 800f);

        /// <summary>
        /// Gets the selected apparel state, or null when the General tab is active.
        /// </summary>
        private ApparelPaintState SelectedState =>
            selectedTab > 0 && selectedTab <= states.Count
                ? states[selectedTab - 1]
                : null;

        /// <summary>
        /// Gets the pending colors associated with the currently selected tab.
        /// </summary>
        private Color[] ActiveColors =>
            SelectedState?.PreviewColors ?? generalColors;

        #region Initialization and validation

        /// <summary>
        /// Opens the multi-apparel painter for a living player-owned pawn
        /// that has paintable worn apparel.
        /// </summary>
        /// <param name="pawn">
        /// The pawn whose paintable apparel will be edited.
        /// </param>
        public static void OpenWindowFor(Pawn pawn)
        {
            // Reject unusable pawns before constructing an editing session.
            if (pawn == null ||
                pawn.Destroyed ||
                pawn.Dead ||
                pawn.Faction != Faction.OfPlayer ||
                pawn.apparel == null)
                return;

            // Only worn apparel with the framework's painting component
            // participates in the customization session.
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

        /// <summary>
        /// Initializes the editing session, pawn preview and color picker.
        /// </summary>
        /// <param name="pawn">The pawn being customized.</param>
        /// <param name="states">
        /// The independent customization states of its paintable apparel.
        /// </param>
        private Window_MultiApparelPainter(
            Pawn pawn,
            List<ApparelPaintState> states)
        {
            this.pawn = pawn;
            this.states = states;

            preview = new PawnPaintPreview(pawn, states);

            // Leave additional room around the pawn for oversized armor
            // accessories, helmets and other apparel graphics.
            preview.SetZoom(0.9f);

            // General starts with the first apparel item's preview
            // so the picker has an initial value.
            Array.Copy(states[0].PreviewColors, generalColors, 3);

            colorTabs = new List<TabRecord>
            {
                new TabRecord("Color 1", () => SelectColor(0), true),
                new TabRecord("Color 2", () => SelectColor(1), false),
                new TabRecord("Color 3", () => SelectColor(2), false)
            };

            // Prevent initialization callbacks from modifying apparel states
            // before the color picker has been fully constructed.
            updatingColorPicker = true;

            colorPicker = new ColorPickerWidget(
                generalColors[0],
                OnColorChanged);

            updatingColorPicker = false;

            SelectColor(0);

            closeOnClickedOutside = false;
            preventCameraMotion = false;

            // Pause gameplay to reduce the likelihood of equipment changes
            // while the player is editing the pawn's apparel.
            forcePause = true;

            resizeable = true;
            draggable = true;
            doCloseX = true;
        }

        /// <summary>
        /// Determines whether the pawn and its tracked apparel
        /// remain valid for customization.
        /// </summary>
        /// <returns>
        /// True when the pawn is living, player-owned and still wearing
        /// every apparel item included in the editing session.
        /// </returns>
        private bool ValidatePawn()
        {
            return pawn != null &&
                   !pawn.Destroyed &&
                   !pawn.Dead &&
                   pawn.Faction == Faction.OfPlayer &&
                   states.All(s =>
                       s.IsValid &&
                       s.Apparel.Wearer == pawn);
        }

        #endregion

        #region Window layout

        /// <inheritdoc/>
        public override void DoWindowContents(Rect inRect)
        {
            // Close the window if tracked equipment or pawn ownership
            // changes during editing.
            if (!ValidatePawn())
            {
                Close();
                return;
            }

            var tabsRect = inRect.TopPartPixels(55f);

            var contentRect = new Rect(
                inRect.x,
                tabsRect.yMax + 5f,
                inRect.width,
                inRect.height - 60f);

            DrawTabs(tabsRect);

            // Allow the sidebar to shrink when the window is resized.
            float sidebarWidth = Mathf.Min(
                SidebarWidth,
                contentRect.width * 0.4f);

            var rightPart = contentRect
                .RightPartPixels(sidebarWidth);

            var center = new Rect(
                contentRect.x,
                contentRect.y,
                contentRect.width - sidebarWidth - 10f,
                contentRect.height);

            if (SelectedState != null)
            {
                float patternWidth = Mathf.Min(
                    PatternWidth,
                    center.width * 0.35f);

                var leftPart = center
                    .LeftPartPixels(patternWidth);

                // Pattern controls reserve the left side only when
                // a specific apparel item is selected.
                DrawPatternPanel(leftPart);

                center.xMin = leftPart.xMax + 10f;
            }

            // Process color controls before drawing the pawn so that
            // pending changes can appear in the current preview.
            DrawColorPanel(rightPart);
            DrawPawnPreview(center);
        }

        /// <summary>
        /// Draws a section heading and divider.
        /// </summary>
        /// <param name="rect">The available heading rectangle.</param>
        /// <param name="title">The heading text.</param>
        private static void DrawTitle(Rect rect, string title)
        {
            var previousFont = Text.Font;

            Text.Font = GameFont.Medium;

            Widgets.Label(
                rect.ContractedBy(4f),
                title);

            Text.Font = previousFont;

            Widgets.DrawLineHorizontal(
                rect.x + 4f,
                rect.yMax,
                rect.width - 8f);
        }

        #endregion

        #region Apparel tabs

        /// <summary>
        /// Draws the General tab and dynamically generated apparel tabs.
        /// </summary>
        /// <param name="rect">The available tab bar rectangle.</param>
        private void DrawTabs(Rect rect)
        {
            var labels = new List<string> { "General" };

            foreach (var state in states)
            {
                // Remove quality suffixes such as "(normal)" to keep
                // equipment tab labels shorter and easier to read.
                string label = state.Apparel
                    .LabelNoParenthesisCap.ToString();

                // Mark individual apparel with unsaved customization.
                if (state.HasChanges)
                    label += " *";

                labels.Add(label);
            }

            var previousFont = Text.Font;
            Text.Font = GameFont.Small;

            // Size each tab according to its label instead of forcing
            // long equipment names into a fixed-width tab.
            var widths = labels.Select(label =>
                Mathf.Max(
                    100f,
                    Text.CalcSize(label).x + 24f))
                .ToList();

            float totalWidth = widths.Sum() +
                (labels.Count - 1) * 4f;

            var viewRect = new Rect(
                0f,
                0f,
                Mathf.Max(rect.width - 1f, totalWidth),
                32f);

            // Horizontal scrolling allows pawns with many paintable
            // apparel items to retain accessible individual tabs.
            Widgets.BeginScrollView(
                rect,
                ref tabScroll,
                viewRect);

            float x = 0f;

            for (int i = 0; i < labels.Count; i++)
            {
                var buttonRect = new Rect(
                    x,
                    0f,
                    widths[i],
                    32f);

                Color previousColor = GUI.color;

                if (selectedTab == i)
                    GUI.color = new Color(1f, 0.85f, 0.55f);

                bool clicked = Widgets.ButtonText(
                    buttonRect,
                    labels[i]);

                GUI.color = previousColor;

                if (clicked)
                    SelectTab(i);

                x += widths[i] + 4f;
            }

            Widgets.EndScrollView();

            Text.Font = previousFont;
        }

        /// <summary>
        /// Selects the General tab or an individual apparel tab.
        /// </summary>
        /// <param name="index">The index of the requested tab.</param>
        private void SelectTab(int index)
        {
            if (selectedTab == index)
                return;

            selectedTab = index;

            // Reset item-specific scrolling when changing apparel.
            patternScroll = Vector2.zero;
            paletteScroll = Vector2.zero;

            if (selectedTab == 0)
                SyncGeneralColors();

            // Synchronize the picker without applying its values
            // to any other apparel.
            SelectColor(selectedColorIndex);
        }

        /// <summary>
        /// Synchronizes the General tab with the first apparel's pending colors.
        /// </summary>
        /// <remarks>
        /// Individual apparel may have different colors. Synchronizing the
        /// General display does not overwrite those differences.
        /// </remarks>
        private void SyncGeneralColors()
        {
            Array.Copy(
                states[0].PreviewColors,
                generalColors,
                3);
        }

        #endregion

        #region Pawn preview

        /// <summary>
        /// Draws the complete pawn preview, rotation controls and save buttons.
        /// </summary>
        /// <param name="rect">The available central preview rectangle.</param>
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

            // Reserve horizontal space for rotation controls and
            // maintain a square aspect ratio for the render texture.
            float size = Mathf.Max(
                1f,
                Mathf.Min(
                    previewRect.width - 120f,
                    previewRect.height - 20f));

            var textureRect = new Rect(
                previewRect.center.x - size / 2f,
                previewRect.center.y - size / 2f,
                size,
                size);

            // The preview renderer only regenerates its texture when invalidated.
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
                50f);

            var rightButton = new Rect(
                textureRect.xMax + 5f,
                textureRect.center.y - 25f,
                50f,
                50f);

            if (Widgets.ButtonText(leftButton, "<"))
                preview.RotateLeft();

            if (Widgets.ButtonText(rightButton, ">"))
                preview.RotateRight();

            DrawMainButtons(buttonsRect);
        }


        /// <summary>
        /// Draws a rotation arrow using the visual style of the
        /// original individual apparel painter.
        /// </summary>
        /// <param name="rect">The available arrow rectangle.</param>
        /// <param name="symbol">The displayed directional arrow.</param>
        /// <param name="onClick">The rotation action to execute.</param>
        private void DrawRotationArrow(
            Rect rect,
            string symbol,
            Action onClick)
        {
            Widgets.DrawHighlightIfMouseover(rect);

            using (new TempAnchor(TextAnchor.MiddleCenter))
            {
                Widgets.Label(
                    rect,
                    $"<size=42><b>{symbol}</b></size>");
            }

            if (Widgets.ButtonInvisible(rect))
                onClick?.Invoke();
        }


        #endregion

        #region Color picker

        /// <summary>
        /// Selects one of the three editable color channels.
        /// </summary>
        /// <param name="index">The zero-based color channel index.</param>
        private void SelectColor(int index)
        {
            selectedColorIndex = index;

            // Prevent synchronous picker assignments from being
            // interpreted as user-initiated color changes.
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

        /// <summary>
        /// Updates color tab labels and their displayed color indicators.
        /// </summary>
        private void RefreshColorTabs()
        {
            for (int i = 0; i < colorTabs.Count; i++)
            {
                colorTabs[i].selected =
                    i == selectedColorIndex;

                colorTabs[i].label =
                    $"<color=#{ColorUtility.ToHtmlStringRGB(ActiveColors[i])}>" +
                    $"██</color> Color {i + 1}";
            }
        }

        /// <summary>
        /// Handles user-initiated changes to the selected color channel.
        /// </summary>
        /// <param name="color">The newly selected color.</param>
        private void OnColorChanged(Color color)
        {
            // Ignore assignments performed while synchronizing the picker.
            if (updatingColorPicker)
                return;

            if (ActiveColors[selectedColorIndex].Equals(color))
                return;

            ActiveColors[selectedColorIndex] = color;

            if (SelectedState == null)
            {
                // General edits fan out to every apparel preview.
                // Only the selected channel is changed; other colors
                // and individual patterns remain untouched.
                foreach (var state in states)
                {
                    state.PreviewColors[selectedColorIndex] = color;
                }
            }

            RefreshColorTabs();
            preview.Invalidate();
        }

        /// <summary>
        /// Determines whether apparel preview colors differ from
        /// the currently displayed General colors.
        /// </summary>
        /// <returns>
        /// True when at least one apparel item has different pending colors.
        /// </returns>
        private bool HasMixedColors()
        {
            return states.Any(s =>
                !s.PreviewColors[0].Equals(generalColors[0]) ||
                !s.PreviewColors[1].Equals(generalColors[1]) ||
                !s.PreviewColors[2].Equals(generalColors[2]));
        }

        /// <summary>
        /// Draws the three-color picker, custom palette saving controls
        /// and palette selection panel.
        /// </summary>
        /// <param name="rect">The available right sidebar rectangle.</param>
        private void DrawColorPanel(Rect rect)
        {
            float pickerHeight =
                TabDrawer.TabHeight + 250f;

            var pickerSection =
                rect.TopPartPixels(pickerHeight);

            var tabRect = pickerSection.TopPartPixels(
                TabDrawer.TabHeight);

            var pickerRect =
                pickerSection.BottomPartPixels(
                    pickerSection.height -
                    TabDrawer.TabHeight);

            tabRect.y = tabRect.yMax;

            Widgets.DrawMenuSection(pickerRect);
            TabDrawer.DrawTabs(tabRect, colorTabs);

            var innerRect = pickerRect.ContractedBy(5f);
            var colorRect = innerRect.TopPartPixels(210f);

            colorPicker.Draw(colorRect);

            // Synchronize picker output using the same change handler
            // used by its callback.
            OnColorChanged(colorPicker.curColour);

            var saveRect = innerRect.BottomPartPixels(30f);

            paletteName = Widgets.TextField(
                saveRect.LeftPartPixels(saveRect.width - 110f),
                paletteName,
                32);

            if (Widgets.ButtonText(
                saveRect.RightPartPixels(100f),
                "Save Palette"))
            {
                TrySavePalette();
            }

            float nextY = pickerSection.yMax + 10f;

            // General-only controls allow the player to explicitly
            // replace mixed apparel colors with a uniform scheme.
            if (SelectedState == null)
            {
                var generalRect = new Rect(
                    rect.x,
                    nextY,
                    rect.width,
                    62f);

                DrawGeneralControls(generalRect);

                nextY = generalRect.yMax + 5f;
            }

            var paletteSection = new Rect(
                rect.x,
                nextY,
                rect.width,
                Mathf.Max(0f, rect.yMax - nextY));

            if (paletteSection.height > 35f)
                DrawPaletteSelection(paletteSection);
        }

        /// <summary>
        /// Draws controls for applying a uniform three-color scheme
        /// to every paintable apparel item.
        /// </summary>
        /// <param name="rect">The available controls rectangle.</param>
        private void DrawGeneralControls(Rect rect)
        {
            var labelRect = rect.TopPartPixels(30f);

            Widgets.Label(
                labelRect,
                HasMixedColors()
                    ? "Mixed apparel colors - showing first item's colors."
                    : "General colors shared by all apparel.");

            if (Widgets.ButtonText(
                rect.BottomPartPixels(30f),
                "Apply all 3 colors to every item"))
            {
                foreach (var state in states)
                    state.SetColors(generalColors);

                preview.Invalidate();
            }
        }

        #endregion

        #region Palette selection

        /// <summary>
        /// Gets the predefined palettes available for an apparel item.
        /// </summary>
        /// <param name="state">The apparel customization state.</param>
        /// <returns>The item's predefined palettes, if available.</returns>
        private IEnumerable<Palette> PresetsFor(ApparelPaintState state)
        {
            var presets = state.Comp.Props.palettePresets;

            if (presets == null || presets.palettes == null)
                return Enumerable.Empty<Palette>();

            return presets.palettes.Where(p => p != null);
        }

        /// <summary>
        /// Gets the predefined palettes available for the selected tab.
        /// </summary>
        /// <returns>
        /// Individual apparel presets or a combined list of unique
        /// preset names when the General tab is selected.
        /// </returns>
        private List<Palette> GetPresetPalettes()
        {
            if (SelectedState != null)
                return PresetsFor(SelectedState).ToList();

            // Multiple apparel definitions may provide differently
            // colored presets under the same chapter name.
            // Show each name only once in the General palette list.
            return states
                .SelectMany(state => PresetsFor(state))
                .GroupBy(p => p.name)
                .Select(group => group.First())
                .ToList();
        }

        /// <summary>
        /// Draws the scrollable predefined and custom palette lists.
        /// </summary>
        /// <param name="rect">The available palette panel rectangle.</param>
        private void DrawPaletteSelection(Rect rect)
        {
            Widgets.DrawMenuSection(rect);

            var titleRect = rect.TopPartPixels(30f);

            DrawTitle(titleRect, "Palette Selection");

            var scrollRect = new Rect(
                rect.x + 5f,
                titleRect.yMax + 2f,
                rect.width - 10f,
                rect.height - 37f);

            if (scrollRect.height <= 0f)
                return;

            var presets = GetPresetPalettes();

            // Use the existing game component so custom palettes
            // remain shared with the original individual item painter.
            var customPalettes = PaletteStorage.Current
                .Palettes.ToList();

            const float rowHeight = 76f;
            const float headingHeight = 24f;

            float height =
                (presets.Count + customPalettes.Count) * rowHeight +
                headingHeight * 2f;

            float width = scrollRect.width - 18f;

            var viewRect = new Rect(
                0f,
                0f,
                width,
                height);

            Widgets.BeginScrollView(
                scrollRect,
                ref paletteScroll,
                viewRect);

            float y = 0f;

            Widgets.Label(
                new Rect(0f, y, width, headingHeight),
                "Chapter Presets");

            y += headingHeight;

            for (int i = 0; i < presets.Count; i++)
            {
                var row = new Rect(
                    0f, y, width, rowHeight);

                DrawPaletteRow(
                    row, presets[i], i, false);

                y += rowHeight;
            }

            Widgets.Label(
                new Rect(0f, y, width, headingHeight),
                "Custom Palettes");

            y += headingHeight;

            for (int i = 0; i < customPalettes.Count; i++)
            {
                var row = new Rect(
                    0f, y, width, rowHeight);

                DrawPaletteRow(
                    row, customPalettes[i], i, true);

                y += rowHeight;
            }

            Widgets.EndScrollView();
        }

        /// <summary>
        /// Draws a selectable palette row with its name and three color swatches.
        /// </summary>
        /// <param name="rect">The available palette row rectangle.</param>
        /// <param name="palette">The palette being displayed.</param>
        /// <param name="index">The row index used for alternating highlights.</param>
        /// <param name="custom">Whether the palette is user-created.</param>
        private void DrawPaletteRow(
            Rect rect,
            Palette palette,
            int index,
            bool custom)
        {
            if (palette == null)
                return;

            if (index % 2 == 0)
                Widgets.DrawHighlight(rect);

            Widgets.DrawHighlightIfMouseover(rect);

            var titleRect = rect
                .TopPartPixels(24f)
                .ContractedBy(3f);

            Widgets.Label(
                titleRect,
                palette.name ?? "---");

            var colorsRect = rect
                .BottomPartPixels(44f)
                .ContractedBy(4f);

            float width = colorsRect.width / 3f;

            Color[] colors =
            {
                palette.colorA,
                palette.colorB,
                palette.colorC
            };

            for (int i = 0; i < 3; i++)
            {
                var part = new Rect(
                    colorsRect.x + width * i,
                    colorsRect.y,
                    width,
                    colorsRect.height);

                using (new TempAnchor(TextAnchor.UpperCenter))
                {
                    Widgets.Label(
                        part.TopHalf(),
                        $"Color {(char)('A' + i)}");
                }

                Widgets.DrawBoxSolid(
                    part.BottomHalf(),
                    colors[i]);
            }

            if (Widgets.ButtonInvisible(rect))
                ApplyPalette(palette, custom);
        }

        /// <summary>
        /// Applies a predefined or custom palette to the pending
        /// customization state of the selected tab.
        /// </summary>
        /// <param name="palette">The selected palette.</param>
        /// <param name="custom">Whether the palette is user-created.</param>
        private void ApplyPalette(Palette palette, bool custom)
        {
            if (SelectedState != null)
            {
                // Individual tabs only modify their corresponding apparel.
                SelectedState.SetPalette(palette);
            }
            else if (custom)
            {
                // Custom palettes represent an identical set of three
                // colors and can be applied uniformly to all apparel.
                foreach (var state in states)
                    state.SetPalette(palette);
            }
            else
            {
                // Chapter presets may use different colors for different
                // apparel pieces despite sharing the same name.
                //
                // Resolve each item's corresponding preset independently
                // to preserve its intended chapter-specific appearance.
                foreach (var state in states)
                {
                    var matchingPreset = PresetsFor(state)
                        .FirstOrDefault(p =>
                            p.name == palette.name);

                    // Apparel without a matching preset remains unchanged.
                    if (matchingPreset != null)
                        state.SetPalette(matchingPreset);
                }
            }

            // Palettes only modify colors and never replace mask indices.
            SyncGeneralColors();

            paletteName = palette.name ?? "My Palette";

            SelectColor(selectedColorIndex);
            preview.Invalidate();
        }

        /// <summary>
        /// Saves the currently displayed three-color scheme as a custom palette.
        /// </summary>
        /// <remarks>
        /// Custom palettes share storage with the original item painter.
        /// Saving a palette does not commit pending apparel changes.
        /// An existing custom palette with the same name is overwritten.
        /// </remarks>
        private void TrySavePalette()
        {
            paletteName = paletteName.Trim();

            if (string.IsNullOrWhiteSpace(paletteName))
            {
                Messages.Message(
                    "Must provide a name for this palette!",
                    MessageTypeDefOf.RejectInput,
                    false);

                return;
            }

            var palettes = PaletteStorage.Current.Palettes;

            var palette = palettes.FirstOrDefault(p =>
                p.name == paletteName);

            bool created = palette == null;

            if (created)
            {
                palette = new Palette
                {
                    name = paletteName,
                    canBeDeleted = true
                };

                palettes.Add(palette);
            }

            // General palettes store the displayed shared colors,
            // not a complete collection of individual apparel settings.
            palette.colorA = ActiveColors[0];
            palette.colorB = ActiveColors[1];
            palette.colorC = ActiveColors[2];

            Messages.Message(
                created
                    ? $"Saved new palette '{paletteName}'"
                    : $"Overwrote palette '{paletteName}'",
                MessageTypeDefOf.PositiveEvent,
                false);
        }

        #endregion

        #region Individual apparel patterns

        /// <summary>
        /// Determines whether an apparel texture requires a body type suffix.
        /// </summary>
        /// <param name="apparel">The apparel being evaluated.</param>
        /// <returns>
        /// True when its worn graphic depends on the pawn's body type.
        /// </returns>
        private bool NeedsBodyType(Apparel apparel)
        {
            // Headgear, eye covers and backpacks do not use the same
            // body type texture selection as ordinary body apparel.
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
        /// Gets the main texture used for an apparel pattern thumbnail.
        /// </summary>
        /// <param name="state">The apparel customization state.</param>
        /// <returns>The south-facing apparel texture, if available.</returns>
        private Texture2D GetPatternMainTexture(ApparelPaintState state)
        {
            var apparel = state.Apparel;

            // Use the reference body type employed by mask discovery
            // to keep the main thumbnail texture and mask aligned.
            var bodyType = BodyTypeDefOf.Male;

            if (ApparelGraphicRecordGetter.TryGetGraphicApparel(
                    apparel,
                    bodyType,
                    false,
                    out var record))
            {
                return record.graphic?
                    .MatAt(Rot4.South, apparel)?
                    .mainTexture as Texture2D;
            }

            return null;
        }

        /// <summary>
        /// Gets or allocates a reusable material for a pattern thumbnail.
        /// </summary>
        /// <param name="state">The apparel customization state.</param>
        /// <param name="index">The actual mask index.</param>
        /// <returns>A material used to render the pattern thumbnail.</returns>
        private Material GetPatternMaterial(
            ApparelPaintState state,
            int index)
        {
            // Each apparel and mask combination receives its own material
            // so queued drawing operations do not share mutable settings.
            var key = (state, index);

            if (!patternMaterials.TryGetValue(
                    key, out var material) ||
                material == null)
            {
                material = MaterialPool.Get();
                patternMaterials[key] = material;
            }

            return material;
        }

        /// <summary>
        /// Draws available mask patterns for the selected apparel item.
        /// </summary>
        /// <param name="rect">The available left sidebar rectangle.</param>
        private void DrawPatternPanel(Rect rect)
        {
            var state = SelectedState;

            if (state == null)
                return;

            Widgets.DrawMenuSection(rect);

            var titleRect = rect.TopPartPixels(30f);

            DrawTitle(titleRect, "Pattern Selection");

            bool needsBodyType =
                NeedsBodyType(state.Apparel);

            var masks = state.Comp.Masks;

            // Retrieve actual available mask indices instead of assuming
            // every apparel definition has sequential mask variants.
            var indices = masks.GetAvailableMaskIndices(
                state.Comp.Props.TexPath,
                needsBodyType,
                true).ToList();

            if (indices.Count == 0)
            {
                Widgets.Label(
                    rect.ContractedBy(10f)
                        .BottomPartPixels(rect.height - 40f),
                    "No additional patterns available.");

                return;
            }

            var scrollRect = new Rect(
                rect.x + 5f,
                titleRect.yMax + 5f,
                rect.width - 10f,
                rect.height - 40f);

            const int columns = 2;
            const float spacing = 5f;

            float width = scrollRect.width - 18f;

            float cellSize = Mathf.Max(
                1f,
                (width - spacing * 3f) / columns);

            int rows =
                (indices.Count + columns - 1) / columns;

            float height =
                rows * (cellSize + spacing) + spacing;

            var viewRect = new Rect(
                0f,
                0f,
                width,
                height);

            var mainTexture =
                GetPatternMainTexture(state) ??
                BaseContent.BadTex;

            Widgets.BeginScrollView(
                scrollRect,
                ref patternScroll,
                viewRect);

            for (int i = 0; i < indices.Count; i++)
            {
                int index = indices[i];

                int column = i % columns;
                int row = i / columns;

                var cellRect = new Rect(
                    spacing + column * (cellSize + spacing),
                    spacing + row * (cellSize + spacing),
                    cellSize,
                    cellSize);

                // Use the same reference body type as mask discovery
                // to keep the thumbnail and mask textures aligned.
                var textureID = new TextureID
                {
                    BodyType = needsBodyType
                        ? BodyTypeDefOf.Male
                        : null,

                    Index = index,
                    Rotation = Rot4.South.AsByte
                };

                var maskTexture = masks.GetTexture(textureID);

                // Avoid rendering an invalid mask with the custom shader.
                if (maskTexture == null)
                {
                    Widgets.DrawTextureFitted(
                        cellRect.ContractedBy(3f),
                        BaseContent.BadTex,
                        1f);

                    continue;
                }

                var material = GetPatternMaterial(state, index);

                // Display each available pattern using the selected
                // apparel's pending colors rather than its saved colors.
                material.SetColor(
                    "_Color", state.PreviewColors[0]);

                material.SetColor(
                    "_ColorTwo", state.PreviewColors[1]);

                material.SetColor(
                    "_ColorThree", state.PreviewColors[2]);

                material.SetTexture(
                    "_MaskTex", maskTexture);

                GUI.BeginGroup(cellRect.ContractedBy(3f));

                Graphics.DrawTexture(
                    new Rect(
                        0f,
                        0f,
                        cellRect.width - 6f,
                        cellRect.height - 6f),
                    mainTexture,
                    new Rect(0f, 0f, 1f, 1f),
                    0, 0, 0, 0,
                    material);

                GUI.EndGroup();

                // Highlight the currently selected pending mask.
                if (state.PreviewMaskIndex == index)
                {
                    Color previousColor = GUI.color;

                    GUI.color = Color.yellow;
                    Widgets.DrawBox(cellRect, 2);

                    GUI.color = previousColor;
                }

                Widgets.DrawHighlightIfMouseover(cellRect);

                if (Widgets.ButtonInvisible(cellRect))
                {
                    // Store the actual mask index, not its position
                    // in the thumbnail grid.
                    state.PreviewMaskIndex = index;

                    preview.Invalidate();
                }
            }

            Widgets.EndScrollView();
        }

        #endregion

        #region Save and revert

        /// <summary>
        /// Draws the controls for committing or reverting all
        /// pending apparel customizations.
        /// </summary>
        /// <param name="rect">The available button rectangle.</param>
        private void DrawMainButtons(Rect rect)
        {
            if (Widgets.ButtonText(
                rect.LeftHalf().ContractedBy(5f),
                "Save All"))
            {
                SaveAll();
            }

            if (Widgets.ButtonText(
                rect.RightHalf().ContractedBy(5f),
                "Revert All"))
            {
                RevertAll();
            }
        }

        /// <summary>
        /// Commits all pending colors and mask patterns to their
        /// corresponding equipped apparel items.
        /// </summary>
        private void SaveAll()
        {
            if (!ValidatePawn())
                return;

            // Each apparel state applies its pending customization
            // and updates its last-saved baseline.
            foreach (var state in states)
                state.Save();

            // Refresh normal gameplay graphics and cached portraits.
            pawn.Drawer.renderer.SetAllGraphicsDirty();

            // Keep the displayed General values and active picker
            // synchronized with the newly committed customization.
            SyncGeneralColors();
            SelectColor(selectedColorIndex);

            preview.Invalidate();

            Messages.Message(
                "Applied successfully!",
                MessageTypeDefOf.NeutralEvent,
                false);
        }

        /// <summary>
        /// Discards all pending apparel customization changes and
        /// restores each item's last-saved colors and mask pattern.
        /// </summary>
        private void RevertAll()
        {
            foreach (var state in states)
                state.Revert();

            // Reverting must refresh both the picker and the pawn
            // preview so stale GUI values cannot overwrite restored colors.
            SyncGeneralColors();
            SelectColor(selectedColorIndex);

            preview.Invalidate();

            Messages.Message(
                "Reverted pending customization.",
                MessageTypeDefOf.NeutralEvent,
                false);
        }

        #endregion

        #region Resource cleanup


        /// <inheritdoc/>
        public override void PostClose()
        {
            try
            {
                // Return pattern thumbnail materials to the shared material pool.
                foreach (var material in patternMaterials.Values)
                {
                    if (material != null)
                        MaterialPool.Return(material);
                }

                patternMaterials.Clear();

                // Return palette thumbnail materials independently.
                foreach (var material in paletteMaterials.Values)
                {
                    if (material != null)
                        MaterialPool.Return(material);
                }

                paletteMaterials.Clear();
            }
            finally
            {
                try
                {
                    // Release the dedicated pawn render texture.
                    // Unsaved apparel changes are discarded with the session.
                    preview.Dispose();
                }
                finally
                {
                    base.PostClose();
                }
            }
        }

        #endregion
    }
}
