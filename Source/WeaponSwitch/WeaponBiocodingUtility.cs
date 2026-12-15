using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace WeaponSwitch
{
    /// <summary>
    /// Inspects existing biocoding restrictions across the
    /// active and inactive modes of a switchable weapon.
    /// </summary>
    internal static class WeaponBiocodingUtility
    {
        #region State inspection

        /// <summary>
        /// Enumerates the biocoded components belonging to
        /// a logical switchable weapon.
        /// </summary>
        /// <param name="weapon">
        /// The currently visible weapon instance.
        /// </param>
        /// <returns>
        /// Biocoded components belonging to the active
        /// weapon and its reachable inactive modes.
        /// </returns>
        internal static IEnumerable<CompBiocodable>
            GetBiocodedComponents(Thing weapon)
        {
            if (weapon == null || weapon.Destroyed)
            {
                yield break;
            }

            var visited =
                new HashSet<Thing>(
                    ReferenceEqualityComparer.Instance);

            var pending = new Stack<Thing>();

            pending.Push(weapon);

            while (pending.Count > 0)
            {
                Thing current = pending.Pop();

                if (current == null ||
                    current.Destroyed ||
                    !visited.Add(current))
                {
                    continue;
                }

                CompBiocodable biocode =
                    current.TryGetComp<CompBiocodable>();

                if (biocode?.Biocoded == true)
                {
                    yield return biocode;
                }

                CompSwitchWeapon component =
                    current.TryGetComp<CompSwitchWeapon>();

                if (component?.generatedWeapons == null)
                {
                    continue;
                }

                foreach (Thing cached in
                    component.generatedWeapons.Values)
                {
                    if (cached == null ||
                        cached.Destroyed ||
                        cached.Spawned ||
                        cached.holdingOwner != null)
                    {
                        continue;
                    }

                    pending.Push(cached);
                }
            }
        }

        /// <summary>
        /// Determines whether all existing biocoding
        /// restrictions belong to the supplied pawn.
        /// </summary>
        /// <param name="weapon">
        /// The logical switchable weapon.
        /// </param>
        /// <param name="pawn">
        /// The pawn being checked.
        /// </param>
        /// <param name="hasBiocoding">
        /// Whether at least one mode is biocoded.
        /// </param>
        /// <returns>
        /// True when no discovered biocoding restriction
        /// conflicts with the supplied pawn.
        /// </returns>
        internal static bool IsCompatibleWithPawn(
            Thing weapon,
            Pawn pawn,
            out bool hasBiocoding)
        {
            hasBiocoding = false;

            bool compatible = true;

            foreach (CompBiocodable biocode in
                GetBiocodedComponents(weapon))
            {
                hasBiocoding = true;

                // An unresolved or discarded coded pawn
                // must not remove an existing restriction.
                if (pawn == null ||
                    biocode.CodedPawn == null ||
                    biocode.CodedPawn != pawn)
                {
                    compatible = false;
                }
            }

            return compatible;
        }

        /// <summary>
        /// Returns biocoding inspection information when
        /// only an inactive weapon mode is biocoded.
        /// </summary>
        internal static string GetInactiveBiocodingInfo(
            Thing weapon)
        {
            if (weapon == null ||
                weapon.TryGetComp<CompBiocodable>()
                    ?.Biocoded == true)
            {
                return null;
            }

            var descriptions = new HashSet<string>();

            foreach (CompBiocodable biocode in
                GetBiocodedComponents(weapon))
            {
                string description =
                    biocode.CompInspectStringExtra();

                if (!string.IsNullOrEmpty(description))
                {
                    descriptions.Add(description);
                }
            }

            return descriptions.Count == 0
                ? null
                : string.Join("\n", descriptions);
        }

        #endregion
    }

    /// <summary>
    /// Extends RimWorld's biocoding query for switchable
    /// weapons without modifying ordinary weapon results.
    /// </summary>
    [HarmonyPatch(
        typeof(CompBiocodable),
        nameof(CompBiocodable.IsBiocoded))]
    internal static class Patch_IsBiocoded
    {
        /// <summary>
        /// Preserves the original result and recognizes
        /// restrictions stored by inactive weapon modes.
        /// </summary>
        [HarmonyPostfix]
        private static void Postfix(
            Thing thing,
            ref bool __result)
        {
            if (__result ||
                thing?.TryGetComp<CompSwitchWeapon>() == null)
            {
                return;
            }

            foreach (CompBiocodable biocode in
                WeaponBiocodingUtility
                    .GetBiocodedComponents(thing))
            {
                __result = true;
                return;
            }
        }
    }

    /// <summary>
    /// Ensures a switchable weapon's biocoding is valid
    /// for the queried pawn across all existing modes.
    /// </summary>
    [HarmonyPatch(
        typeof(CompBiocodable),
        nameof(CompBiocodable.IsBiocodedFor))]
    internal static class Patch_IsBiocodedFor
    {
        /// <summary>
        /// Evaluates all existing biocoding restrictions
        /// belonging to a logical switchable weapon.
        /// </summary>
        [HarmonyPostfix]
        private static void Postfix(
            Thing thing,
            Pawn pawn,
            ref bool __result)
        {
            if (thing?.TryGetComp<CompSwitchWeapon>() == null)
            {
                return;
            }

            bool compatible =
                WeaponBiocodingUtility.IsCompatibleWithPawn(
                    thing,
                    pawn,
                    out bool hasBiocoding);

            if (hasBiocoding)
            {
                __result = compatible;
            }
        }
    }
}
