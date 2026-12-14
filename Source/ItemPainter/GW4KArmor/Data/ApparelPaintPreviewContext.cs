using System;
using System.Collections.Generic;

namespace GW4KArmor.Data
{
    internal static class ApparelPaintPreviewContext
    {
        [ThreadStatic]
        private static Dictionary<Comp_TriColorMask, ApparelPaintState>
            activeOverrides;

        public static bool IsActive => activeOverrides != null;

        public static bool TryGetState(
            Comp_TriColorMask comp,
            out ApparelPaintState state)
        {
            state = null;

            return comp != null &&
                   activeOverrides != null &&
                   activeOverrides.TryGetValue(comp, out state);
        }

        public static IDisposable Begin(
            IEnumerable<ApparelPaintState> states)
        {
            return new PreviewScope(states);
        }

        private sealed class PreviewScope : IDisposable
        {
            private readonly Dictionary<
                Comp_TriColorMask, ApparelPaintState> previousOverrides;

            private bool disposed;

            public PreviewScope(
                IEnumerable<ApparelPaintState> states)
            {
                previousOverrides = activeOverrides;

                var overrides = new Dictionary<
                    Comp_TriColorMask, ApparelPaintState>();

                foreach (var state in states)
                {
                    if (state != null && state.IsValid)
                    {
                        overrides[state.Comp] = state;
                    }
                }

                activeOverrides = overrides;
            }

            public void Dispose()
            {
                if (disposed)
                    return;

                activeOverrides = previousOverrides;
                disposed = true;
            }
        }
    }
}
