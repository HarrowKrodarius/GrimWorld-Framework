using System;
using System.Collections.Generic;
using Verse;

namespace WeaponSwitch
{
    /// <summary>
    /// Normalizes historical weapon caches without creating,
    /// destroying or arbitrarily discarding weapon instances.
    /// </summary>
    internal static class WeaponCacheNormalizer
    {
        #region Public normalization interface

        /// <summary>
        /// Validates and flattens all reachable inactive
        /// weapon caches owned by the supplied component.
        /// </summary>
        /// <param name="owner">
        /// The component that owns the logical weapon.
        /// </param>
        /// <param name="reason">
        /// The reason normalization could not be completed.
        /// </param>
        /// <returns>
        /// True when the cache was already valid or was
        /// successfully normalized.
        /// </returns>
        internal static bool TryNormalize(
            CompSwitchWeapon owner,
            out string reason)
        {
            reason = null;

            if (owner?.parent == null ||
                owner.parent.Destroyed)
            {
                reason =
                    "GW_WeaponSwitch_CacheOwnerUnavailable".Translate().Resolve();

                return false;
            }

            if (owner.generatedWeapons == null)
            {
                return true;
            }

            var normalized =
                new Dictionary<ThingDef, Thing>();

            var visited =
                new HashSet<Thing>(
                    ReferenceEqualityComparer.Instance);

            var inactiveComponents =
                new HashSet<CompSwitchWeapon>(
                    ReferenceEqualityComparer.Instance);

            var pending =
                new Stack<CompSwitchWeapon>();

            Thing activeWeapon = owner.parent;

            visited.Add(activeWeapon);
            pending.Push(owner);

            // Phase one: inspect the entire reachable
            // cache without modifying any component.
            while (pending.Count > 0)
            {
                CompSwitchWeapon component =
                    pending.Pop();

                if (component.generatedWeapons == null)
                {
                    continue;
                }

                foreach (KeyValuePair<ThingDef, Thing> pair in
                    component.generatedWeapons)
                {
                    Thing cached = pair.Value;

                    if (cached == null ||
                        cached.Destroyed)
                    {
                        continue;
                    }

                    if (pair.Key == null ||
                        pair.Key != cached.def)
                    {
                        reason =
                            "GW_WeaponSwitch_CacheDefinitionMismatch".Translate().Resolve();

                        return false;
                    }

                    if (ReferenceEquals(
                        cached,
                        activeWeapon))
                    {
                        // Historical caches may contain a
                        // reference back to their owner.
                        continue;
                    }

                    if (cached.Spawned ||
                        cached.holdingOwner != null)
                    {
                        reason =
                            "GW_WeaponSwitch_CacheExternalOwner".Translate().Resolve();

                        return false;
                    }

                    if (cached.def == activeWeapon.def)
                    {
                        reason =
                            "GW_WeaponSwitch_CacheActiveDefinitionConflict".Translate().Resolve();

                        return false;
                    }

                    if (normalized.TryGetValue(
                        pair.Key,
                        out Thing existing))
                    {
                        if (!ReferenceEquals(
                            existing,
                            cached))
                        {
                            reason =
                                "GW_WeaponSwitch_CacheDuplicateDefinition".Translate().Resolve();

                            return false;
                        }
                    }
                    else
                    {
                        normalized.Add(
                            pair.Key,
                            cached);
                    }

                    // Repeated references and cycles must
                    // not cause repeated traversal.
                    if (!visited.Add(cached))
                    {
                        continue;
                    }

                    CompSwitchWeapon cachedComponent =
                        cached.TryGetComp<CompSwitchWeapon>();

                    if (cachedComponent == null)
                    {
                        reason =
                            "GW_WeaponSwitch_CacheMissingComponent".Translate().Resolve();

                        return false;
                    }

                    inactiveComponents.Add(
                        cachedComponent);

                    pending.Push(
                        cachedComponent);
                }
            }

            // Phase two: all surviving instances and their
            // ownership have been validated.
            //
            // Inactive modes must not own their own nested
            // dictionaries after normalization.
            foreach (CompSwitchWeapon component in
                inactiveComponents)
            {
                component.generatedWeapons = null;
            }

            owner.generatedWeapons =
                normalized.Count > 0
                    ? normalized
                    : null;

            return true;
        }

        #endregion
    }
}
