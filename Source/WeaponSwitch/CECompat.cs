using System;
using System.Collections;
using System.Reflection;
using Verse;

namespace WeaponSwitch
{
    /// <summary>
    /// Provides optional Combat Extended ammunition integration
    /// without requiring a compile-time CE assembly reference.
    /// </summary>
    public static class CECompat
    {
        #region Configuration and cached API

        private const string CEPackageId =
            "CETeam.CombatExtended";

        private const string AmmoUserTypeName =
            "CombatExtended.CompAmmoUser";

        private const string AmmoDefTypeName =
            "CombatExtended.AmmoDef";

        private const string AmmoSetTypeName =
            "CombatExtended.AmmoSetDef";

        private const string AmmoLinkTypeName =
            "CombatExtended.AmmoLink";

        private const BindingFlags PublicInstance =
            BindingFlags.Public | BindingFlags.Instance;

        private static AmmoApi cachedApi;
        private static bool discoveryAttempted;
        private static bool discoveryWarningIssued;
        private static bool transferWarningIssued;

        #endregion

        #region Transfer results

        /// <summary>
        /// Describes the outcome of an optional ammunition
        /// transfer operation.
        /// </summary>
        internal enum TransferResult
        {
            Skipped,
            Transferred,
            FailedRestored,
            FailedUnrestored
        }

        #endregion

        #region Public compatibility interface

        /// <summary>
        /// Attempts to transfer compatible ammunition between
        /// two weapon modes.
        /// </summary>
        /// <param name="source">
        /// The weapon currently holding the ammunition.
        /// </param>
        /// <param name="dest">
        /// The destination weapon.
        /// </param>
        public static void TransferAmmo(
            Thing source,
            Thing dest)
        {
            // Preserve the original public method signature.
            TryTransferAmmo(source, dest);
        }

        #endregion

        #region Ammunition transfer

        /// <summary>
        /// Transfers ammunition only when the complete source
        /// magazine can be accepted without overwriting existing
        /// destination ammunition.
        /// </summary>
        /// <param name="source">
        /// The source weapon.
        /// </param>
        /// <param name="destination">
        /// The destination weapon.
        /// </param>
        /// <returns>
        /// The outcome of the transfer, including whether a
        /// failed mutation could be restored.
        /// </returns>
        internal static TransferResult TryTransferAmmo(
            Thing source,
            Thing destination)
        {
            if (!ModsConfig.IsActive(CEPackageId) ||
                source == null ||
                destination == null ||
                source == destination ||
                source.Destroyed ||
                destination.Destroyed)
            {
                return TransferResult.Skipped;
            }

            AmmoApi api = GetApi();

            if (api == null)
            {
                return TransferResult.Skipped;
            }

            ThingComp sourceComp = null;
            ThingComp destinationComp = null;

            AmmoState sourceState = default;
            AmmoState destinationState = default;

            bool mutationStarted = false;

            try
            {
                sourceComp = FindAmmoComponent(
                    source,
                    api);

                destinationComp = FindAmmoComponent(
                    destination,
                    api);

                if (sourceComp == null ||
                    destinationComp == null ||
                    ReferenceEquals(
                        sourceComp,
                        destinationComp))
                {
                    return TransferResult.Skipped;
                }

                sourceState = ReadState(
                    sourceComp,
                    api);

                destinationState = ReadState(
                    destinationComp,
                    api);

                if (!CanTransfer(
                    sourceComp,
                    destinationComp,
                    sourceState,
                    destinationState,
                    api))
                {
                    return TransferResult.Skipped;
                }

                mutationStarted = true;

                // Remove the source magazine count before
                // assigning ammunition to the destination.
                // This avoids temporarily duplicating rounds.
                SetMagazineCount(
                    sourceComp,
                    0,
                    api);

                if (sourceState.UsesAmmo)
                {
                    // Preserve the selected and currently
                    // loaded ammunition independently.
                    api.SelectedAmmo.SetValue(
                        destinationComp,
                        sourceState.SelectedAmmo);

                    api.CurrentAmmo.SetValue(
                        destinationComp,
                        sourceState.CurrentAmmo);
                }

                SetMagazineCount(
                    destinationComp,
                    sourceState.MagazineCount,
                    api);

                // Keep valid ammunition selections on the
                // emptied source weapon. Only its loaded
                // magazine count is transferred.
                if (ReadMagazineCount(sourceComp, api) != 0 ||
                    ReadMagazineCount(destinationComp, api) !=
                        sourceState.MagazineCount)
                {
                    throw new InvalidOperationException(
                        "CE magazine transfer verification failed.");
                }

                if (sourceState.UsesAmmo &&
                    (!ReferenceEquals(
                        api.SelectedAmmo.GetValue(
                            destinationComp),
                        sourceState.SelectedAmmo) ||
                     !ReferenceEquals(
                        api.CurrentAmmo.GetValue(
                            destinationComp),
                        sourceState.CurrentAmmo)))
                {
                    throw new InvalidOperationException(
                        "CE ammunition type verification failed.");
                }

                return TransferResult.Transferred;
            }
            catch (Exception exception)
            {
                if (!mutationStarted)
                {
                    WarnTransferFailure(
                        "Unable to inspect ammunition state.",
                        exception);

                    return TransferResult.Skipped;
                }

                // Restore the empty destination first before
                // restoring the source magazine.
                bool destinationRestored = RestoreState(
                    destinationComp,
                    destinationState,
                    api);

                if (!destinationRestored)
                {
                    // Restoring source rounds while destination
                    // state is uncertain could duplicate ammo.
                    Log.Error(
                        "[GrimWorld WeaponSwitch] " +
                        "Unable to restore the CE destination " +
                        "magazine after a failed transfer. " +
                        exception);

                    return TransferResult.FailedUnrestored;
                }

                bool sourceRestored = RestoreState(
                    sourceComp,
                    sourceState,
                    api);

                if (!sourceRestored)
                {
                    Log.Error(
                        "[GrimWorld WeaponSwitch] " +
                        "Unable to restore the CE source " +
                        "magazine after a failed transfer. " +
                        exception);

                    return TransferResult.FailedUnrestored;
                }

                WarnTransferFailure(
                    "Ammunition transfer failed. " +
                    "Both original magazine states were restored.",
                    exception);

                return TransferResult.FailedRestored;
            }
        }

        #endregion

        #region Compatibility validation

        /// <summary>
        /// Determines whether the destination can receive the
        /// complete source magazine without losing ammunition.
        /// </summary>
        private static bool CanTransfer(
            ThingComp source,
            ThingComp destination,
            AmmoState sourceState,
            AmmoState destinationState,
            AmmoApi api)
        {
            if (sourceState.MagazineCount <= 0 ||
                destinationState.MagazineCount != 0)
            {
                return false;
            }

            if (!(bool)api.HasMagazine.GetValue(source) ||
                !(bool)api.HasMagazine.GetValue(destination))
            {
                return false;
            }

            int destinationCapacity =
                (int)api.MagSize.GetValue(destination);

            if (destinationCapacity <= 0 ||
                sourceState.MagazineCount >
                    destinationCapacity)
            {
                return false;
            }

            // Do not transfer between different ammunition
            // system modes.
            if (sourceState.UsesAmmo !=
                destinationState.UsesAmmo)
            {
                return false;
            }

            object sourceAmmoSet =
                api.CurAmmoSet.GetValue(source);

            object destinationAmmoSet =
                api.CurAmmoSet.GetValue(destination);

            if (!sourceState.UsesAmmo)
            {
                // With ammunition disabled, require matching
                // ammunition sets before transferring the
                // remaining magazine count.
                return ReferenceEquals(
                    sourceAmmoSet,
                    destinationAmmoSet);
            }

            if (sourceState.CurrentAmmo == null ||
                sourceState.SelectedAmmo == null ||
                destinationAmmoSet == null)
            {
                return false;
            }

            return SupportsAmmo(
                       sourceAmmoSet,
                       sourceState.CurrentAmmo,
                       api) &&
                   SupportsAmmo(
                       sourceAmmoSet,
                       sourceState.SelectedAmmo,
                       api) &&
                   SupportsAmmo(
                       destinationAmmoSet,
                       sourceState.CurrentAmmo,
                       api) &&
                   SupportsAmmo(
                       destinationAmmoSet,
                       sourceState.SelectedAmmo,
                       api);
        }

        /// <summary>
        /// Checks whether an ammunition set contains the
        /// specified ammunition definition.
        /// </summary>
        private static bool SupportsAmmo(
            object ammoSet,
            object ammo,
            AmmoApi api)
        {
            if (ammoSet == null || ammo == null)
            {
                return false;
            }

            if (!(api.AmmoTypes.GetValue(ammoSet)
                is IEnumerable ammoLinks))
            {
                return false;
            }

            foreach (object link in ammoLinks)
            {
                if (link != null &&
                    ReferenceEquals(
                        api.LinkedAmmo.GetValue(link),
                        ammo))
                {
                    return true;
                }
            }

            return false;
        }

        #endregion

        #region Component and state access

        /// <summary>
        /// Locates a CE ammunition component without using a
        /// generic CE-specific type reference.
        /// </summary>
        private static ThingComp FindAmmoComponent(
            Thing weapon,
            AmmoApi api)
        {
            if (!(weapon is ThingWithComps withComps))
            {
                return null;
            }

            foreach (ThingComp comp in withComps.AllComps)
            {
                if (comp != null &&
                    api.ComponentType.IsInstanceOfType(comp))
                {
                    return comp;
                }
            }

            return null;
        }

        /// <summary>
        /// Captures the ammunition state before any mutation.
        /// </summary>
        private static AmmoState ReadState(
            ThingComp comp,
            AmmoApi api)
        {
            bool usesAmmo =
                (bool)api.UseAmmo.GetValue(comp);

            return new AmmoState(
                usesAmmo,
                usesAmmo
                    ? api.SelectedAmmo.GetValue(comp)
                    : null,
                usesAmmo
                    ? api.CurrentAmmo.GetValue(comp)
                    : null,
                ReadMagazineCount(comp, api));
        }

        /// <summary>
        /// Reads the current magazine count through the
        /// verified CE property.
        /// </summary>
        private static int ReadMagazineCount(
            ThingComp comp,
            AmmoApi api)
        {
            return (int)api.CurMagCount.GetValue(comp);
        }

        /// <summary>
        /// Assigns and verifies a magazine count.
        /// </summary>
        private static void SetMagazineCount(
            ThingComp comp,
            int count,
            AmmoApi api)
        {
            api.CurMagCount.SetValue(comp, count);

            if (ReadMagazineCount(comp, api) != count)
            {
                throw new InvalidOperationException(
                    "CE rejected the requested magazine count.");
            }
        }

        /// <summary>
        /// Attempts to restore a previously captured state.
        /// </summary>
        private static bool RestoreState(
            ThingComp comp,
            AmmoState state,
            AmmoApi api)
        {
            try
            {
                SetMagazineCount(comp, 0, api);

                if (state.UsesAmmo)
                {
                    api.SelectedAmmo.SetValue(
                        comp,
                        state.SelectedAmmo);

                    api.CurrentAmmo.SetValue(
                        comp,
                        state.CurrentAmmo);
                }

                SetMagazineCount(
                    comp,
                    state.MagazineCount,
                    api);

                AmmoState restored = ReadState(
                    comp,
                    api);

                return restored.UsesAmmo == state.UsesAmmo &&
                       restored.MagazineCount ==
                           state.MagazineCount &&
                       ReferenceEquals(
                           restored.SelectedAmmo,
                           state.SelectedAmmo) &&
                       ReferenceEquals(
                           restored.CurrentAmmo,
                           state.CurrentAmmo);
            }
            catch
            {
                return false;
            }
        }

        #endregion

        #region Runtime API discovery

        /// <summary>
        /// Discovers and caches the installed CE ammunition API
        /// only when Combat Extended is active.
        /// </summary>
        private static AmmoApi GetApi()
        {
            if (!ModsConfig.IsActive(CEPackageId))
            {
                return null;
            }

            if (discoveryAttempted)
            {
                return cachedApi;
            }

            discoveryAttempted = true;

            try
            {
                Assembly ceAssembly = null;

                foreach (Assembly assembly in
                    AppDomain.CurrentDomain.GetAssemblies())
                {
                    if (string.Equals(
                        assembly.GetName().Name,
                        "CombatExtended",
                        StringComparison.Ordinal))
                    {
                        ceAssembly = assembly;
                        break;
                    }
                }

                if (ceAssembly == null)
                {
                    throw new InvalidOperationException(
                        "The active CE assembly is unavailable.");
                }

                Type componentType = ceAssembly.GetType(
                    AmmoUserTypeName,
                    throwOnError: true);

                Type ammoDefType = ceAssembly.GetType(
                    AmmoDefTypeName,
                    throwOnError: true);

                Type ammoSetType = ceAssembly.GetType(
                    AmmoSetTypeName,
                    throwOnError: true);

                Type ammoLinkType = ceAssembly.GetType(
                    AmmoLinkTypeName,
                    throwOnError: true);

                if (!typeof(ThingComp).IsAssignableFrom(
                    componentType) ||
                    !typeof(ThingDef).IsAssignableFrom(
                    ammoDefType) ||
                    !typeof(Def).IsAssignableFrom(
                    ammoSetType))
                {
                    throw new InvalidOperationException(
                        "Unexpected CE ammunition API types.");
                }

                cachedApi = new AmmoApi
                {
                    ComponentType = componentType,

                    SelectedAmmo = RequireProperty(
                        componentType,
                        "SelectedAmmo",
                        ammoDefType,
                        writable: true),

                    CurrentAmmo = RequireProperty(
                        componentType,
                        "CurrentAmmo",
                        ammoDefType,
                        writable: true),

                    CurMagCount = RequireProperty(
                        componentType,
                        "CurMagCount",
                        typeof(int),
                        writable: true),

                    MagSize = RequireProperty(
                        componentType,
                        "MagSize",
                        typeof(int)),

                    HasMagazine = RequireProperty(
                        componentType,
                        "HasMagazine",
                        typeof(bool)),

                    UseAmmo = RequireProperty(
                        componentType,
                        "UseAmmo",
                        typeof(bool)),

                    CurAmmoSet = RequireProperty(
                        componentType,
                        "CurAmmoSet",
                        ammoSetType),

                    AmmoTypes = RequireField(
                        ammoSetType,
                        "ammoTypes",
                        typeof(IEnumerable)),

                    LinkedAmmo = RequireField(
                        ammoLinkType,
                        "ammo",
                        ammoDefType)
                };

                return cachedApi;
            }
            catch (Exception exception)
            {
                cachedApi = null;

                if (!discoveryWarningIssued)
                {
                    discoveryWarningIssued = true;

                    Log.Warning(
                        "[GrimWorld WeaponSwitch] " +
                        "Optional CE ammunition integration " +
                        "is unavailable. Normal weapon switching " +
                        "can continue without ammunition transfer. " +
                        exception);
                }

                return null;
            }
        }

        /// <summary>
        /// Validates a required public instance property.
        /// </summary>
        private static PropertyInfo RequireProperty(
            Type type,
            string name,
            Type expectedType,
            bool writable = false)
        {
            PropertyInfo property = type.GetProperty(
                name,
                PublicInstance);

            if (property == null ||
                property.PropertyType != expectedType ||
                property.GetGetMethod() == null ||
                property.GetIndexParameters().Length != 0 ||
                (writable &&
                 property.GetSetMethod() == null))
            {
                throw new MissingMemberException(
                    type.FullName,
                    name);
            }

            return property;
        }

        /// <summary>
        /// Validates a required public instance field.
        /// </summary>
        private static FieldInfo RequireField(
            Type type,
            string name,
            Type expectedType)
        {
            FieldInfo field = type.GetField(
                name,
                PublicInstance);

            if (field == null ||
                !expectedType.IsAssignableFrom(
                    field.FieldType))
            {
                throw new MissingMemberException(
                    type.FullName,
                    name);
            }

            return field;
        }

        #endregion

        #region Diagnostics

        /// <summary>
        /// Reports an optional integration failure without
        /// repeatedly flooding the runtime log.
        /// </summary>
        private static void WarnTransferFailure(
            string message,
            Exception exception)
        {
            if (transferWarningIssued)
            {
                return;
            }

            transferWarningIssued = true;

            Log.Warning(
                "[GrimWorld WeaponSwitch] " +
                message + " " + exception);
        }

        #endregion

        #region Internal data structures

        /// <summary>
        /// Stores validated reflection accessors for the
        /// installed Combat Extended API.
        /// </summary>
        private sealed class AmmoApi
        {
            public Type ComponentType;

            public PropertyInfo SelectedAmmo;
            public PropertyInfo CurrentAmmo;
            public PropertyInfo CurMagCount;
            public PropertyInfo MagSize;
            public PropertyInfo HasMagazine;
            public PropertyInfo UseAmmo;
            public PropertyInfo CurAmmoSet;

            public FieldInfo AmmoTypes;
            public FieldInfo LinkedAmmo;
        }

        /// <summary>
        /// Represents the ammunition state of one weapon
        /// before a transfer is attempted.
        /// </summary>
        private readonly struct AmmoState
        {
            public readonly bool UsesAmmo;
            public readonly object SelectedAmmo;
            public readonly object CurrentAmmo;
            public readonly int MagazineCount;

            public AmmoState(
                bool usesAmmo,
                object selectedAmmo,
                object currentAmmo,
                int magazineCount)
            {
                UsesAmmo = usesAmmo;
                SelectedAmmo = selectedAmmo;
                CurrentAmmo = currentAmmo;
                MagazineCount = magazineCount;
            }
        }

        #endregion
    }
}
