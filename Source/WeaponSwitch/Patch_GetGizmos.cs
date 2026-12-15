using System.Collections.Generic;
using HarmonyLib;
using Verse;

namespace WeaponSwitch
{
    /// <summary>
    /// Adds weapon mode switching commands to eligible
    /// player-controlled colonists.
    /// </summary>
    [HarmonyPatch(
        typeof(Pawn),
        nameof(Pawn.GetGizmos))]
    public static class Patch_GetGizmos
    {
        #region Harmony patch

        /// <summary>
        /// Appends the configured switching commands to
        /// the pawn's existing gizmos.
        /// </summary>
        /// <param name="__instance">
        /// The pawn whose gizmos are being generated.
        /// </param>
        /// <param name="__result">
        /// The existing gizmo collection.
        /// </param>
        [HarmonyPostfix]
        public static void Postfix(
            Pawn __instance,
            ref IEnumerable<Gizmo> __result)
        {
            if (__instance == null ||
                !__instance.IsColonistPlayerControlled)
            {
                return;
            }

            CompSwitchWeapon component =
                __instance.equipment?.Primary
                    ?.TryGetComp<CompSwitchWeapon>();

            if (component == null)
            {
                return;
            }

            // Preserve existing gizmos and defer enumeration
            // instead of allocating a new list every time.
            __result = AppendSwitchingCommands(
                __result,
                component);
        }

        #endregion

        #region Gizmo enumeration

        /// <summary>
        /// Enumerates the original gizmos followed by the
        /// available weapon switching commands.
        /// </summary>
        private static IEnumerable<Gizmo>
            AppendSwitchingCommands(
                IEnumerable<Gizmo> original,
                CompSwitchWeapon component)
        {
            if (original != null)
            {
                foreach (Gizmo gizmo in original)
                {
                    yield return gizmo;
                }
            }

            if (component?.parent == null ||
                component.parent.Destroyed)
            {
                yield break;
            }

            foreach (Gizmo gizmo in
                component.SwitchWeaponOptions())
            {
                yield return gizmo;
            }
        }

        #endregion
    }
}
