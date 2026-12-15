using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace WeaponSwitch
{
    /// <summary>
    /// Allows an equipped weapon to transition between configured
    /// weapon modes while preserving its inactive instances.
    /// </summary>
    public class CompSwitchWeapon : ThingComp
    {
        #region State

        /// <summary>
        /// Inactive weapon instances owned by this component.
        /// The currently active weapon is excluded.
        /// </summary>
        public Dictionary<ThingDef, Thing> generatedWeapons;

        /// <summary>
        /// The pending option used by a delayed switching job.
        /// </summary>
        public WeaponSwitchOption curWeaponSwitchOption;

        private List<ThingDef> thingDefs;
        private List<Thing> things;

        private bool switching;
        private bool destroyingCachedWeapons;

        #endregion

        #region Properties

        /// <summary>
        /// Gets the XML configuration for this component.
        /// </summary>
        public CompProperties_SwitchWeapon Props =>
            props as CompProperties_SwitchWeapon;

        /// <summary>
        /// Gets the pawn currently holding this weapon in its
        /// equipment tracker.
        /// </summary>
        public Pawn Pawn =>
            (parent?.ParentHolder as Pawn_EquipmentTracker)?.pawn;

        #endregion

        #region Switching commands

        /// <summary>
        /// Creates commands for the configured weapon modes.
        /// </summary>
        /// <returns>
        /// Commands available to the current wielder.
        /// </returns>
        public IEnumerable<Gizmo> SwitchWeaponOptions()
        {
            if (Props?.weaponsToSwitch == null ||
                Pawn == null)
            {
                yield break;
            }

            foreach (WeaponSwitchOption option in
                Props.weaponsToSwitch)
            {
                if (option?.weapon == null ||
                    option.weapon == parent.def)
                {
                    continue;
                }

                Texture icon = option.weapon.uiIcon;

                if (!string.IsNullOrEmpty(option.texPath))
                {
                    Texture2D customIcon =
                        ContentFinder<Texture2D>.Get(
                            option.texPath,
                            false);

                    if (customIcon != null)
                    {
                        icon = customIcon;
                    }
                }

                Command_Action command = new Command_Action
                {
                    defaultLabel =
                        option.label ??
                        option.weapon.LabelCap.ToString(),

                    defaultDesc =
                        option.description ??
                        option.weapon.description,

                    activateSound = SoundDefOf.Click,
                    icon = icon,

                    action = () => RequestSwitch(option)
                };

                if (!CanSwitchTo(option, out string reason))
                {
                    command.Disable(reason);
                }

                yield return command;
            }
        }

        /// <summary>
        /// Executes an immediate transition or requests a
        /// delayed switching job.
        /// </summary>
        private void RequestSwitch(WeaponSwitchOption option)
        {
            if (!CanSwitchTo(option, out string reason))
            {
                RejectSwitch(reason);
                return;
            }

            if (option.ticksToSwitchWeapon <= 0)
            {
                SwitchWeapon(option);
                return;
            }

            Pawn pawn = Pawn;

            if (WeaponSwitchMod.WS_SwitchWeapon == null ||
                pawn?.jobs == null)
            {
                RejectSwitch(
                    "GW_WeaponSwitch_JobUnavailable".Translate().Resolve());

                return;
            }

            int optionIndex =
                Props.weaponsToSwitch.IndexOf(option);

            if (optionIndex < 0)
            {
                return;
            }

            // Preserve the pending option for historical
            // save compatibility. The job also records its
            // selected option index independently.
            curWeaponSwitchOption = option;

            Job job = JobMaker.MakeJob(
                WeaponSwitchMod.WS_SwitchWeapon,
                parent);

            job.count = optionIndex;

            pawn.jobs.TryTakeOrderedJob(
                job,
                JobTag.Misc);
        }

        #endregion

        #region Eligibility validation

        /// <summary>
        /// Determines whether the current weapon can switch
        /// to the requested mode.
        /// </summary>
        /// <param name="option">
        /// The requested switching configuration.
        /// </param>
        /// <param name="reason">
        /// The reason the transition is unavailable.
        /// </param>
        /// <returns>
        /// True when the basic transition requirements are met.
        /// </returns>
        internal bool CanSwitchTo(
            WeaponSwitchOption option,
            out string reason)
        {
            reason = null;

            if (switching ||
                parent == null ||
                parent.Destroyed)
            {
                reason =
                    "GW_WeaponSwitch_Unavailable".Translate().Resolve();

                return false;
            }

            Pawn pawn = Pawn;

            if (pawn == null ||
                pawn.Destroyed ||
                pawn.Dead ||
                pawn.Downed ||
                pawn.equipment == null ||
                pawn.equipment.Primary != parent ||
                !pawn.equipment.Contains(parent))
            {
                reason =
                    "GW_WeaponSwitch_PrimaryRequired".Translate().Resolve();

                return false;
            }

            if (parent.stackCount != 1)
            {
                reason =
                    "GW_WeaponSwitch_StackedWeapon".Translate().Resolve();

                return false;
            }

            if (option?.weapon == null ||
                option.weapon == parent.def ||
                Props?.weaponsToSwitch == null ||
                !Props.weaponsToSwitch.Any(
                    x => x?.weapon == option.weapon))
            {
                reason =
                    "GW_WeaponSwitch_ModeUnavailable".Translate().Resolve();

                return false;
            }

            ThingDef destination = option.weapon;

            if (destination.thingClass == null ||
                !typeof(ThingWithComps).IsAssignableFrom(
                    destination.thingClass) ||
                destination.equipmentType !=
                    EquipmentType.Primary ||
                !destination.HasComp(
                    typeof(CompSwitchWeapon)) ||
                !destination.HasComp(
                    typeof(CompEquippable)))
            {
                reason =
                    "GW_WeaponSwitch_InvalidDestination".Translate().Resolve();

                return false;
            }

            if (!ValidateSpecialState(
                parent,
                pawn,
                out reason))
            {
                return false;
            }

            // Restrictions belong to the entire weapon,
            // including inactive modes.
            if (generatedWeapons != null)
            {
                foreach (Thing cached in
                    generatedWeapons.Values)
                {
                    if (cached == null ||
                        cached.Destroyed ||
                        cached == parent)
                    {
                        continue;
                    }

                    if (!ValidateSpecialState(
                        cached,
                        pawn,
                        out reason))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// Validates ordinary biocoding and rejects unsupported
        /// special weapon state.
        /// </summary>
        private static bool ValidateSpecialState(
            Thing weapon,
            Pawn pawn,
            out string reason)
        {
            reason = null;

            if (!(weapon is ThingWithComps withComps))
            {
                reason =
                    "GW_WeaponSwitch_ComponentsUnsupported".Translate().Resolve();

                return false;
            }

            foreach (ThingComp comp in withComps.AllComps)
            {
                if (comp == null)
                {
                    continue;
                }

                // Persona and unique weapon state require
                // dedicated migration support.
                if (comp is CompBladelinkWeapon ||
                    IsUniqueWeaponComponent(comp.GetType()))
                {
                    reason =
                        "GW_WeaponSwitch_SpecialStateUnsupported".Translate().Resolve();

                    return false;
                }
            }

            CompBiocodable biocode =
                withComps.GetComp<CompBiocodable>();

            if (biocode != null &&
                biocode.Biocoded &&
                biocode.CodedPawn != pawn)
            {
                reason =
                    "GW_WeaponSwitch_BiocodedToAnotherPawn".Translate().Resolve();

                return false;
            }

            return true;
        }

        /// <summary>
        /// Detects the Odyssey unique weapon component without
        /// introducing an additional component-specific API dependency.
        /// </summary>
        private static bool IsUniqueWeaponComponent(Type type)
        {
            while (type != null)
            {
                if (type.Name == "CompUniqueWeapon")
                {
                    return true;
                }

                type = type.BaseType;
            }

            return false;
        }

        #endregion

        #region Public switching interface

        /// <summary>
        /// Switches the equipped weapon to the requested mode.
        /// </summary>
        /// <param name="weaponSwithOption">
        /// The requested weapon mode.
        /// </param>
        public void SwitchWeapon(
            WeaponSwitchOption weaponSwithOption)
        {
            // Preserve the original public method signature.
            TrySwitchWeapon(weaponSwithOption);
        }

        /// <summary>
        /// Attempts to replace the equipped weapon with its
        /// requested alternate instance.
        /// </summary>
        /// <param name="option">
        /// The requested destination configuration.
        /// </param>
        /// <returns>
        /// True when the equipment transition succeeds.
        /// </returns>
        internal bool TrySwitchWeapon(
            WeaponSwitchOption option)
        {
            if (!CanSwitchTo(option, out string reason))
            {
                RejectSwitch(reason);
                return false;
            }

            Pawn pawn = Pawn;

            Pawn_EquipmentTracker equipment =
                pawn.equipment;

            ThingWithComps destination = null;

            CompSwitchWeapon destinationComp = null;

            bool created = false;
            bool replacementStarted = false;
            bool replacementCompleted = false;

            Dictionary<ThingDef, Thing> nextCache = null;

            switching = true;

            try
            {
                // Work with a separate dictionary until
                // the equipment transition succeeds.
                // Normalize legacy cache ownership before
                // preparing the next weapon instance.
                if (!WeaponCacheNormalizer.TryNormalize(
                    this,
                    out reason))
                {
                    RejectSwitch(reason);
                    return false;
                }

                nextCache = BuildInactiveCache();

                // Normalization can expose previously
                // nested weapon modes. Validate their
                // special state before replacing equipment.
                foreach (Thing cached in nextCache.Values)
                {
                    if (!ValidateSpecialState(
                        cached,
                        pawn,
                        out reason))
                    {
                        RejectSwitch(reason);
                        return false;
                    }
                }

                if (nextCache.TryGetValue(
                    option.weapon,
                    out Thing existing))
                {
                    destination = existing as ThingWithComps;

                    if (destination == null)
                    {
                        throw new InvalidOperationException(
                            "Cached destination is not a " +
                            "ThingWithComps.");
                    }
                }
                else
                {
                    destination =
                        CreateDestination(option.weapon);

                    created = true;
                }

                if (!ValidateDestination(
                    destination,
                    pawn,
                    out destinationComp,
                    out reason))
                {
                    RejectSwitch(reason);
                    return false;
                }

                if (destinationComp.generatedWeapons != null &&
                    destinationComp.generatedWeapons.Count > 0)
                {
                    throw new InvalidOperationException(
                        "Destination owns an unexpected nested " +
                        "weapon cache. Switching was stopped " +
                        "to preserve its existing instances.");
                }

                nextCache.Remove(option.weapon);

                nextCache[parent.def] = parent;

                // Preserve visible weapon state before
                // equipping the alternate instance.
                CopyConditionAndQuality(
                    parent,
                    destination);

                CopyOrdinaryBiocoding(
                    parent,
                    destination,
                    pawn);

                // Revalidate ownership immediately before
                // modifying the equipment tracker.
                if (equipment.Primary != parent ||
                    !equipment.Contains(parent) ||
                    destination.holdingOwner != null ||
                    destination.Spawned ||
                    destination.Destroyed)
                {
                    throw new InvalidOperationException(
                        "Weapon ownership changed during " +
                        "switch preparation.");
                }

                replacementStarted = true;

                equipment.Remove(parent);

                if (equipment.Contains(parent) ||
                    parent.holdingOwner != null)
                {
                    throw new InvalidOperationException(
                        "The original weapon could not " +
                        "be removed.");
                }

                equipment.AddEquipment(destination);

                if (equipment.Primary != destination ||
                    !equipment.Contains(destination))
                {
                    throw new InvalidOperationException(
                        "The alternate weapon could not " +
                        "be equipped.");
                }

                replacementCompleted = true;

                // Transfer cache ownership only after
                // successful equipment replacement.
                destinationComp.generatedWeapons =
                    nextCache;

                generatedWeapons = null;

                curWeaponSwitchOption = null;
                destinationComp.curWeaponSwitchOption = null;

                // Perform optional ammunition transfer
                // only after the equipment transition has
                // completed successfully.
                if (option.retainAmmoOnTransfer &&
                    WeaponSwitchMod.CEActive)
                {
                    CECompat.TransferResult result =
                        CECompat.TryTransferAmmo(
                            parent,
                            destination);

                    if (result ==
                        CECompat.TransferResult.FailedUnrestored)
                    {
                        Log.Error(
                            "[GrimWorld WeaponSwitch] " +
                            "The equipment transition completed, " +
                            "but CE ammunition state could not " +
                            "be fully restored. Both weapon " +
                            "instances have been retained.");
                    }
                }

                PlaySwitchSound(
                    option,
                    pawn);

                return true;
            }
            catch (Exception exception)
            {
                Log.Error(
                    "[GrimWorld WeaponSwitch] " +
                    "Weapon switching failed: " +
                    exception);

                if (replacementCompleted)
                {
                    // The destination is already equipped.
                    // Do not attempt to replace it again
                    // because a subsequent notification
                    // or optional integration failed.
                    return true;
                }

                if (replacementStarted)
                {
                    bool recovered = RestoreOriginalEquipment(
                        equipment,
                        destination);

                    if (!recovered)
                    {
                        PreserveFailedReplacement(
                            equipment,
                            destination,
                            destinationComp,
                            nextCache);

                        Log.Error(
                            "[GrimWorld WeaponSwitch] " +
                            "Automatic equipment recovery " +
                            "was incomplete. Surviving weapon " +
                            "instances were retained where safe.");
                    }
                }

                return false;
            }
            finally
            {
                // Destroy only a newly created candidate that
                // was never successfully equipped or retained.
                if (created &&
                    !replacementCompleted &&
                    destination != null &&
                    !destination.Destroyed &&
                    destination.holdingOwner == null &&
                    !destination.Spawned &&
                    !IsCached(destination) &&
                    destinationComp?.generatedWeapons == null)
                {
                    try
                    {
                        destination.Destroy(
                            DestroyMode.Vanish);
                    }
                    catch (Exception exception)
                    {
                        Log.Error(
                            "[GrimWorld WeaponSwitch] " +
                            "Unable to clean up an unused " +
                            "weapon instance: " +
                            exception);
                    }
                }

                switching = false;
            }
        }

        #endregion

        #region Alternate weapon management

        /// <summary>
        /// Creates a validated copy of the inactive weapon
        /// dictionary without modifying the original.
        /// </summary>
        private Dictionary<ThingDef, Thing> BuildInactiveCache()
        {
            var result =
                new Dictionary<ThingDef, Thing>();

            if (generatedWeapons == null)
            {
                return result;
            }

            foreach (KeyValuePair<ThingDef, Thing> pair in
                generatedWeapons)
            {
                Thing cached = pair.Value;

                if (cached == null ||
                    cached.Destroyed ||
                    cached == parent)
                {
                    continue;
                }

                if (pair.Key == null ||
                    pair.Key != cached.def ||
                    cached.Spawned ||
                    cached.holdingOwner != null)
                {
                    throw new InvalidOperationException(
                        "Unexpected cached weapon ownership " +
                        "or definition.");
                }

                result.Add(
                    pair.Key,
                    cached);
            }

            return result;
        }

        /// <summary>
        /// Creates a new alternate weapon using the source
        /// material when it is valid for the destination.
        /// </summary>
        private ThingWithComps CreateDestination(
            ThingDef definition)
        {
            ThingDef stuff = null;

            if (definition.MadeFromStuff)
            {
                if (parent.Stuff != null &&
                    definition.stuffCategories != null &&
                    parent.Stuff.stuffProps?.categories != null &&
                    definition.stuffCategories.Any(
                        category =>
                            parent.Stuff.stuffProps.categories
                                .Contains(category)))
                {
                    stuff = parent.Stuff;
                }
                else
                {
                    stuff =
                        GenStuff.DefaultStuffFor(definition);
                }

                if (stuff == null)
                {
                    throw new InvalidOperationException(
                        "No valid material is available " +
                        "for the destination weapon.");
                }
            }

            return ThingMaker.MakeThing(
                definition,
                stuff) as ThingWithComps;
        }

        /// <summary>
        /// Validates an actual destination instance before
        /// equipment replacement.
        /// </summary>
        private bool ValidateDestination(
            ThingWithComps destination,
            Pawn pawn,
            out CompSwitchWeapon destinationComp,
            out string reason)
        {
            destinationComp = null;
            reason = null;

            if (destination == null ||
                destination == parent ||
                destination.Destroyed ||
                destination.Spawned ||
                destination.holdingOwner != null ||
                destination.stackCount != 1 ||
                destination.def.equipmentType !=
                    EquipmentType.Primary)
            {
                reason =
                    "GW_WeaponSwitch_AlternateUnavailable".Translate().Resolve();

                return false;
            }

            destinationComp =
                destination.GetComp<CompSwitchWeapon>();

            if (destinationComp == null ||
                destination.GetComp<CompEquippable>() == null)
            {
                reason =
                    "GW_WeaponSwitch_MissingComponents".Translate().Resolve();

                return false;
            }

            return ValidateSpecialState(
                destination,
                pawn,
                out reason);
        }

        /// <summary>
        /// Determines whether a weapon is already retained
        /// by this component.
        /// </summary>
        private bool IsCached(Thing weapon)
        {
            return generatedWeapons != null &&
                   generatedWeapons.Values.Any(
                       item => ReferenceEquals(
                           item,
                           weapon));
        }

        #endregion

        #region Shared weapon state

        /// <summary>
        /// Preserves the original weapon quality and absolute
        /// hit points within the destination's valid range.
        /// </summary>
        private static void CopyConditionAndQuality(
            ThingWithComps source,
            ThingWithComps destination)
        {
            if (source.TryGetQuality(
                out QualityCategory quality))
            {
                destination.GetComp<CompQuality>()
                    ?.SetQuality(quality, null);
            }

            if (source.def.useHitPoints &&
                destination.def.useHitPoints)
            {
                destination.HitPoints = Math.Clamp(
                    source.HitPoints,
                    1,
                    Math.Max(
                        1,
                        destination.MaxHitPoints));
            }
        }

        /// <summary>
        /// Preserves ordinary biocoding when the destination
        /// supports it.
        /// </summary>
        private static void CopyOrdinaryBiocoding(
            ThingWithComps source,
            ThingWithComps destination,
            Pawn pawn)
        {
            CompBiocodable sourceBiocode =
                source.GetComp<CompBiocodable>();

            CompBiocodable destinationBiocode =
                destination.GetComp<CompBiocodable>();

            if (sourceBiocode?.Biocoded == true &&
                sourceBiocode.CodedPawn == pawn &&
                destinationBiocode != null &&
                destinationBiocode.Biocodable &&
                !destinationBiocode.Biocoded)
            {
                destinationBiocode.CodeFor(pawn);
            }

            // If a mode lacks a biocodable component,
            // its coded counterpart remains in the cache.
            // Switching eligibility checks that counterpart.
        }

        #endregion

        #region Equipment recovery

        /// <summary>
        /// Attempts to restore the original primary weapon
        /// following a failed replacement.
        /// </summary>
        private bool RestoreOriginalEquipment(
            Pawn_EquipmentTracker equipment,
            ThingWithComps destination)
        {
            try
            {
                if (destination != null &&
                    equipment.Contains(destination))
                {
                    equipment.Remove(destination);
                }

                if (!equipment.Contains(parent) &&
                    equipment.Primary == null &&
                    !parent.Destroyed &&
                    !parent.Spawned &&
                    parent.holdingOwner == null)
                {
                    equipment.AddEquipment(parent);
                }

                return equipment.Primary == parent &&
                       equipment.Contains(parent);
            }
            catch (Exception exception)
            {
                Log.Error(
                    "[GrimWorld WeaponSwitch] " +
                    "Equipment recovery failed: " +
                    exception);

                return false;
            }
        }

        /// <summary>
        /// Retains surviving instances following an incomplete
        /// recovery without taking ownership of spawned or
        /// externally held weapons.
        /// </summary>
        private void PreserveFailedReplacement(
            Pawn_EquipmentTracker equipment,
            ThingWithComps destination,
            CompSwitchWeapon destinationComp,
            Dictionary<ThingDef, Thing> nextCache)
        {
            Pawn pawn = equipment?.pawn;

            if (pawn == null)
            {
                Log.Error(
                    "[GrimWorld WeaponSwitch] " +
                    "Equipment recovery has no valid pawn.");

                return;
            }

            bool originalAvailable =
                parent != null &&
                !parent.Destroyed;

            bool destinationAvailable =
                destination != null &&
                !destination.Destroyed;

            // If the original is still safely equipped,
            // retain its existing ownership.
            if (originalAvailable &&
                equipment.Primary == parent &&
                equipment.Contains(parent))
            {
                RetainDetachedDestination(
                    destination);

                return;
            }

            // If the destination remained equipped, use it
            // as the logical weapon's cache owner.
            if (destinationAvailable &&
                destinationComp != null &&
                equipment.Primary == destination &&
                equipment.Contains(destination))
            {
                var recoveredCache =
                    FilterRecoverableCache(
                        nextCache,
                        destination);

                destinationComp.generatedWeapons =
                    recoveredCache.Count > 0
                        ? recoveredCache
                        : null;

                generatedWeapons = null;

                curWeaponSwitchOption = null;
                destinationComp.curWeaponSwitchOption =
                    null;

                if (originalAvailable &&
                    !IsDetached(parent))
                {
                    Log.Error(
                        "[GrimWorld WeaponSwitch] " +
                        "The original weapon acquired an " +
                        "external owner during replacement. " +
                        "It was not reclaimed.");
                }

                return;
            }

            if (originalAvailable)
            {
                // Keep the original as the logical owner.
                // Externally owned or spawned alternates
                // must not remain deep-owned by its cache.
                generatedWeapons =
                    FilterRecoverableCache(
                        generatedWeapons,
                        parent);

                RetainDetachedDestination(
                    destination);

                curWeaponSwitchOption = null;

                if (!IsDetached(parent))
                {
                    return;
                }

                if (TryRecoverDetachedWeapon(
                    parent,
                    pawn))
                {
                    Log.Warning(
                        "[GrimWorld WeaponSwitch] " +
                        "The original weapon was recovered " +
                        "outside the equipment tracker.");

                    return;
                }

                Log.Error(
                    "[GrimWorld WeaponSwitch] " +
                    "The original weapon remains detached. " +
                    "Automatic recovery was unsuccessful.");

                return;
            }

            // The original was destroyed. Preserve the
            // destination if it survived, but never recreate
            // destroyed weapon instances.
            if (destinationAvailable &&
                destinationComp != null)
            {
                var recoveredCache =
                    FilterRecoverableCache(
                        nextCache,
                        destination);

                destinationComp.generatedWeapons =
                    recoveredCache.Count > 0
                        ? recoveredCache
                        : null;

                generatedWeapons = null;

                destinationComp.curWeaponSwitchOption =
                    null;

                if (!IsDetached(destination))
                {
                    return;
                }

                if (TryRecoverDetachedWeapon(
                    destination,
                    pawn))
                {
                    Log.Warning(
                        "[GrimWorld WeaponSwitch] " +
                        "The surviving alternate weapon " +
                        "was recovered.");

                    return;
                }

                Log.Error(
                    "[GrimWorld WeaponSwitch] " +
                    "The surviving alternate weapon " +
                    "could not be recovered.");

                return;
            }

            Log.Error(
                "[GrimWorld WeaponSwitch] " +
                "No surviving switchable weapon could " +
                "be recovered.");
        }

        /// <summary>
        /// Determines whether an existing weapon is detached
        /// from all ordinary RimWorld ownership.
        /// </summary>
        private static bool IsDetached(Thing weapon)
        {
            return weapon != null &&
                   !weapon.Destroyed &&
                   !weapon.Spawned &&
                   weapon.holdingOwner == null;
        }

        /// <summary>
        /// Retains only surviving, detached weapon instances
        /// that match their stored definition.
        /// </summary>
        private static Dictionary<ThingDef, Thing>
            FilterRecoverableCache(
                Dictionary<ThingDef, Thing> cache,
                Thing owner)
        {
            var result =
                new Dictionary<ThingDef, Thing>();

            if (cache == null)
            {
                return result;
            }

            foreach (KeyValuePair<ThingDef, Thing> pair in cache)
            {
                if (pair.Key == null ||
                    pair.Value == owner ||
                    !IsDetached(pair.Value) ||
                    pair.Key != pair.Value.def)
                {
                    continue;
                }

                result.Add(
                    pair.Key,
                    pair.Value);
            }

            return result;
        }

        /// <summary>
        /// Retains an alternate weapon only if it remains
        /// detached and does not conflict with an existing
        /// cached instance.
        /// </summary>
        private void RetainDetachedDestination(
            ThingWithComps destination)
        {
            if (!IsDetached(destination) ||
                destination == parent ||
                destination.def == parent.def)
            {
                return;
            }

            generatedWeapons ??=
                new Dictionary<ThingDef, Thing>();

            if (generatedWeapons.TryGetValue(
                destination.def,
                out Thing existing) &&
                !ReferenceEquals(
                    existing,
                    destination))
            {
                Log.Error(
                    "[GrimWorld WeaponSwitch] " +
                    "Recovery found conflicting alternate " +
                    "weapon instances. The existing cache " +
                    "entry was not overwritten.");

                return;
            }

            generatedWeapons[destination.def] =
                destination;
        }

        /// <summary>
        /// Attempts to assign a surviving logical weapon to
        /// the pawn's inventory or place it on the map.
        /// </summary>
        /// <param name="weapon">
        /// The existing weapon instance to recover.
        /// </param>
        /// <param name="pawn">
        /// The pawn involved in the failed transition.
        /// </param>
        /// <returns>
        /// True when the weapon has a valid owner or
        /// has been placed on the map.
        /// </returns>
        private static bool TryRecoverDetachedWeapon(
            ThingWithComps weapon,
            Pawn pawn)
        {
            if (weapon == null ||
                weapon.Destroyed ||
                pawn == null)
            {
                return false;
            }

            if (!IsDetached(weapon))
            {
                return true;
            }

            // Do not merge the logical weapon into another
            // item stack because it owns independent state.
            try
            {
                ThingOwner inventory =
                    pawn.inventory?.innerContainer;

                if (inventory != null)
                {
                    inventory.TryAdd(
                        weapon,
                        canMergeWithExistingStacks: false);

                    if (inventory.Contains(weapon) &&
                        weapon.holdingOwner == inventory)
                    {
                        return true;
                    }
                }
            }
            catch (Exception exception)
            {
                Log.Warning(
                    "[GrimWorld WeaponSwitch] " +
                    "Inventory recovery failed: " +
                    exception);
            }

            // An inventory notification may throw after
            // ownership has already changed.
            if (!IsDetached(weapon))
            {
                return !weapon.Destroyed;
            }

            if (!pawn.Spawned ||
                pawn.Map == null ||
                !pawn.Position.IsValid)
            {
                return false;
            }

            try
            {
                GenPlace.TryPlaceThing(
                    weapon,
                    pawn.Position,
                    pawn.Map,
                    ThingPlaceMode.Near,
                    out Thing placed);

                return ReferenceEquals(
                           placed,
                           weapon) &&
                       weapon.Spawned &&
                       !weapon.Destroyed;
            }
            catch (Exception exception)
            {
                Log.Error(
                    "[GrimWorld WeaponSwitch] " +
                    "Map recovery failed: " +
                    exception);

                return !weapon.Destroyed &&
                       !IsDetached(weapon);
            }
        }

        #endregion

        #region Logical weapon safeguards

        /// <inheritdoc/>
        public override bool AllowStackWith(Thing other)
        {
            // Each switchable weapon owns independent
            // alternate instances and component state.
            return false;
        }

        /// <inheritdoc/>
        public override string CompInspectStringExtra()
        {
            return WeaponBiocodingUtility
                .GetInactiveBiocodingInfo(parent);
        }

        /// <inheritdoc/>
        public override string TransformLabel(string label)
        {
            // Avoid adding a second biocoded label when
            // the active mode already supplies its own.
            if (parent.TryGetComp<CompBiocodable>()
                    ?.Biocoded == true)
            {
                return label;
            }

            foreach (CompBiocodable biocode in
                WeaponBiocodingUtility
                    .GetBiocodedComponents(parent))
            {
                return "Biocoded"
                    .Translate(label, parent.def)
                    .Resolve();
            }

            return label;
        }

        #endregion

        #region Serialization

        /// <inheritdoc/>
        public override void PostExposeData()
        {
            base.PostExposeData();

            Scribe_Deep.Look(
                ref curWeaponSwitchOption,
                "curWeaponSwitchOption");

            // Retain the historical dictionary format.
            // Normal switching excludes the active weapon
            // from this dictionary.
            if (Scribe.mode == LoadSaveMode.Saving)
            {
                RemoveInvalidCacheEntries();
            }

            Scribe_Collections.Look(
                ref generatedWeapons,
                "generatedWeapons",
                LookMode.Def,
                LookMode.Deep,
                ref thingDefs,
                ref things);

            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                RemoveInvalidCacheEntries();
            }
        }

        /// <summary>
        /// Removes invalid, destroyed and self-referencing
        /// entries without destroying surviving weapons.
        /// </summary>
        private void RemoveInvalidCacheEntries()
        {
            if (generatedWeapons == null)
            {
                return;
            }

            ThingDef[] invalidKeys =
                generatedWeapons
                    .Where(pair =>
                        pair.Value == null ||
                        pair.Value.Destroyed ||
                        pair.Value == parent)
                    .Select(pair => pair.Key)
                    .ToArray();

            foreach (ThingDef key in invalidKeys)
            {
                generatedWeapons.Remove(key);
            }
        }

        #endregion

        #region Destruction

        /// <inheritdoc/>
        public override void PostDestroy(
            DestroyMode mode,
            Map previousMap)
        {
            base.PostDestroy(mode, previousMap);

            if (destroyingCachedWeapons ||
                generatedWeapons == null)
            {
                return;
            }

            destroyingCachedWeapons = true;

            Dictionary<ThingDef, Thing> ownedWeapons =
                generatedWeapons;

            // Detach ownership before destroying any
            // inactive instances.
            generatedWeapons = null;

            try
            {
                foreach (Thing cached in
                    ownedWeapons.Values.Distinct().ToArray())
                {
                    if (cached == null ||
                        cached == parent ||
                        cached.Destroyed ||
                        cached.Spawned ||
                        cached.holdingOwner != null)
                    {
                        continue;
                    }

                    try
                    {
                        cached.Destroy(
                            DestroyMode.Vanish);
                    }
                    catch (Exception exception)
                    {
                        Log.Error(
                            "[GrimWorld WeaponSwitch] " +
                            "Cached weapon cleanup failed: " +
                            exception);
                    }
                }
            }
            finally
            {
                destroyingCachedWeapons = false;
            }
        }

        #endregion

        #region Feedback

        /// <summary>
        /// Reports why a requested transition cannot proceed.
        /// </summary>
        private void RejectSwitch(string reason)
        {
            if (!string.IsNullOrEmpty(reason))
            {
                Messages.Message(
                    reason,
                    parent,
                    MessageTypeDefOf.RejectInput,
                    historical: false);
            }
        }

        /// <summary>
        /// Plays the configured sound following a completed
        /// equipment transition.
        /// </summary>
        private static void PlaySwitchSound(
            WeaponSwitchOption option,
            Pawn pawn)
        {
            if (option.sound == null ||
                pawn == null ||
                !pawn.Spawned)
            {
                return;
            }

            try
            {
                option.sound.PlayOneShot(pawn);
            }
            catch (Exception exception)
            {
                Log.Warning(
                    "[GrimWorld WeaponSwitch] " +
                    "Unable to play the switching sound: " +
                    exception);
            }
        }

        #endregion
    }
}
