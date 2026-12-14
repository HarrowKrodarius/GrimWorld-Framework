using System;
using System.Collections.Generic;
using GW4KArmor.Data;
using RimWorld;
using UnityEngine;
using Verse;
using Object = UnityEngine.Object;

namespace GW4KArmor.UI
{
    internal sealed class PawnPaintPreview : IDisposable
    {
        private readonly Pawn pawn;
        private readonly IReadOnlyList<ApparelPaintState> states;

        private RenderTexture texture;
        private bool dirty = true;
        private bool disposed;

        private Rot4 rotation = Rot4.South;
        private float zoom = 1f;

        public Rot4 Rotation => rotation;

        public PawnPaintPreview(
            Pawn pawn,
            IReadOnlyList<ApparelPaintState> states)
        {
            this.pawn = pawn ??
                throw new ArgumentNullException(nameof(pawn));

            this.states = states ??
                throw new ArgumentNullException(nameof(states));
        }

        public void Invalidate()
        {
            dirty = true;
        }

        public void RotateLeft()
        {
            rotation = new Rot4((rotation.AsInt + 3) % 4);
            Invalidate();
        }

        public void RotateRight()
        {
            rotation = new Rot4((rotation.AsInt + 1) % 4);
            Invalidate();
        }

        public void SetZoom(float value)
        {
            value = Mathf.Clamp(value, 0.5f, 2f);

            if (zoom.Equals(value))
                return;

            zoom = value;
            Invalidate();
        }

        public RenderTexture GetTexture(
            int width = 768,
            int height = 768)
        {
            if (disposed || pawn.Destroyed || pawn.Dead)
                return null;

            if (texture == null ||
                texture.width != width ||
                texture.height != height)
            {
                DestroyTexture();

                texture = new RenderTexture(width, height, 24)
                {
                    name = "GW4K Apparel Paint Preview",
                    useMipMap = false,
                    filterMode = FilterMode.Bilinear
                };

                dirty = true;
            }

            if (!texture.IsCreated())
            {
                texture.Create();
                dirty = true;
            }

            if (dirty)
            {
                RenderPreview();
                dirty = false;
            }

            return texture;
        }

        private void RenderPreview()
        {
            var renderer = pawn.Drawer.renderer;

            try
            {
                using (ApparelPaintPreviewContext.Begin(states))
                {
                    renderer.renderTree.SetDirty();

                    Find.PawnCacheRenderer.RenderPawn(
                        pawn,
                        texture,
                        Vector3.zero,
                        zoom,
                        0f,
                        rotation,
                        renderHead: true,
                        renderHeadgear: true,
                        renderClothes: true,
                        portrait: true
                    );
                }
            }
            finally
            {
                // Remove render nodes containing preview graphics
                // so normal gameplay uses the saved apparel values.
                renderer.renderTree.SetDirty();
            }
        }

        private void DestroyTexture()
        {
            if (texture == null)
                return;

            Object.Destroy(texture);
            texture = null;
        }

        public void Dispose()
        {
            if (disposed)
                return;

            DestroyTexture();
            disposed = true;
        }
    }
}
