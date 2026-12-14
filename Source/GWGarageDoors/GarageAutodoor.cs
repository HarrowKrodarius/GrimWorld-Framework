using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace Vehicles_of_Grimworld
{
    /// <summary>
    /// Represents a powered garage door that can be operated
    /// directly without requiring a pawn interaction job.
    /// </summary>
    /// <remarks>
    /// Automatic garage doors use the same transition, rendering,
    /// serialization, and building replacement systems as manually
    /// operated garage doors.
    /// </remarks>
    public sealed class GarageAutodoor : GarageDoor
    {
        #region Properties

        /// <summary>
        /// Gets whether the garage door currently has an active
        /// power supply.
        /// </summary>
        private bool HasPower =>
            CompPower != null && CompPower.PowerOn;

        #endregion

        #region Operation Gizmos

        /// <inheritdoc />
        protected override IEnumerable<Gizmo> GetGarageDoorGizmos()
        {
            switch (_doorState)
            {
                case DoorState.Closed:

                    Command_Action openAction = new Command_Action
                    {
                        defaultLabel = "GW_Open".Translate(),

                        defaultDesc =
                            "GW_Autodoor_OpenDescription".Translate(),

                        icon = ContentFinder<Texture2D>.Get(
                            "Things/Building/GarageDoors/" +
                            "GW_GarageDoor_Open"),

                        action = TryStartOpening
                    };

                    if (!HasPower)
                    {
                        openAction.Disable("NoPower".Translate());
                    }

                    yield return openAction;

                    break;

                case DoorState.Open:

                    Command_Action closeAction = new Command_Action
                    {
                        defaultLabel = "GW_Close".Translate(),

                        defaultDesc =
                            "GW_Autodoor_CloseDescription".Translate(),

                        icon = ContentFinder<Texture2D>.Get(
                            "Things/Building/GarageDoors/" +
                            "GW_GarageDoor_Close"),

                        action = TryStartClosing
                    };

                    if (!HasPower)
                    {
                        closeAction.Disable("NoPower".Translate());
                    }

                    yield return closeAction;

                    break;
            }
        }

        #endregion

        #region Powered Operations

        /// <summary>
        /// Starts opening the garage door if it is still spawned,
        /// closed, and supplied with power.
        /// </summary>
        private void TryStartOpening()
        {
            // Recheck power when the command is executed rather
            // than relying exclusively on the gizmo's enabled state.
            if (!Spawned ||
                !HasPower ||
                _doorState != DoorState.Closed)
            {
                return;
            }

            StartOpening();
        }

        /// <summary>
        /// Starts closing the garage door if it is still spawned,
        /// open, and supplied with power.
        /// </summary>
        private void TryStartClosing()
        {
            // Power availability may have changed since the gizmo
            // was originally generated.
            if (!Spawned ||
                !HasPower ||
                _doorState != DoorState.Open)
            {
                return;
            }

            StartClosing();
        }

        #endregion

        #region Building Replacement

        /// <inheritdoc />
        protected override void SpawnGarage(
            GarageDoor replacementGarage)
        {
            base.SpawnGarage(replacementGarage);

            // The replacement must have been successfully spawned
            // before attempting to connect its power component.
            if (replacementGarage == null ||
                !replacementGarage.Spawned)
            {
                return;
            }

            CompPowerTrader replacementPower =
                replacementGarage.CompPower;

            if (replacementPower == null)
            {
                return;
            }

            // Preserve the original immediate reconnection attempt.
            // Vanilla handles the power component's initialization
            // through its normal PostSpawnSetup lifecycle.
            PowerConnectionMaker.TryConnectToAnyPowerNet(
                replacementPower);

            // Do not force PowerOn to true. The vanilla power
            // network determines whether sufficient power is
            // available to operate the replacement building.
        }

        #endregion
    }
}