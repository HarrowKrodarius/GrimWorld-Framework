using System;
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
        private readonly Pawn pawn;
        private readonly List<ApparelPaintState> states;
        private readonly PawnPaintPreview preview;

        private int selectedTab;

        private const float SidebarWidth = 448f;
        private const float PatternWidth = 256f;
        private const float ButtonsHeight = 70f;

        public override Vector2 InitialSize =>
            new Vector2(1500f, 800f);

        private ApparelPaintState SelectedState =>
            selectedTab > 0 && selectedTab <= states.Count
                ? states[selectedTab - 1]
                : null;

        public static void OpenWindowFor(Pawn pawn)
        {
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

            closeOnClickedOutside = false;
            preventCameraMotion = false;
            forcePause = true;
            resizeable = true;
            draggable = true;
            doCloseX = true;
        }

        public override void DoWindowContents(Rect inRect)
        {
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

                DrawPatternPanel(leftPart);

                center.xMin = leftPart.xMax + 10f;
            }

            DrawPawnPreview(center);
            DrawColorPanel(rightPart);
        }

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

        private void DrawTabs(Rect rect)
        {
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
            Widgets.DrawMenuSection(rect);

            var title = SelectedState == null
                ? "General Paint Scheme"
                : SelectedState.Label;

            Widgets.Label(
                rect.ContractedBy(10f),
                title);
        }

        private void DrawMainButtons(Rect rect)
        {
            if (Widgets.ButtonText(
                rect.LeftHalf().ContractedBy(5f),
                "Save All"))
            {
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
                foreach (var state in states)
                    state.Revert();

                preview.Invalidate();
            }
        }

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
