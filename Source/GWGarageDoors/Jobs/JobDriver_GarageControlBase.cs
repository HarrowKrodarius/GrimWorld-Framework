using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace Vehicles_of_Grimworld
{
    /// <summary>
    /// Provides the shared job behavior for manually opening
    /// and closing garage doors.
    /// </summary>
    /// <remarks>
    /// The original reservation behavior, interaction distance,
    /// and interaction duration are preserved.
    /// </remarks>
    public abstract class JobDriver_GarageControlBase : JobDriver
    {
        #region Constants

        /// <summary>
        /// The number of game ticks required for a pawn to
        /// interact with a manual garage door.
        /// </summary>
        private const int InteractionTicks = 15;

        #endregion

        #region Properties

        /// <summary>
        /// Gets the garage door targeted by the current job.
        /// </summary>
        protected GarageDoor GarageDoor =>
            job?.targetA.Thing as GarageDoor;

        #endregion

        #region Reservations

        /// <inheritdoc />
        public sealed override bool TryMakePreToilReservations(
            bool errorOnFailed)
        {
            if (GarageDoor == null || !GarageDoor.Spawned)
            {
                return false;
            }

            // Preserve the original single-pawn reservation.
            return pawn.Reserve(
                job.targetA,
                job,
                maxPawns: 1,
                stackCount: -1,
                layer: null,
                errorOnFailed: errorOnFailed,
                ignoreOtherReservations: false);
        }

        #endregion

        #region Job Execution

        /// <inheritdoc />
        protected sealed override IEnumerable<Toil> MakeNewToils()
        {
            // End the job if the target is destroyed,
            // despawned, or no longer available.
            this.FailOnDespawnedOrNull(TargetIndex.A);

            // End the job if the player cancels the requested
            // garage door operation.
            this.FailOn(RequestCancelled);

            // Move the pawn within touching distance of the door.
            yield return Toils_Goto.GotoThing(
                TargetIndex.A,
                PathEndMode.Touch);

            // Preserve the original interaction delay.
            // The pawn must remain able to touch the target
            // throughout the interaction.
            yield return Toils_General.Wait(
                InteractionTicks,
                TargetIndex.None)
                .FailOnCannotTouch(
                    TargetIndex.A,
                    PathEndMode.Touch);

            // Use RimWorld's toil factory so the final operation
            // participates in the normal toil pooling lifecycle.
            Toil operateGarageDoor = ToilMaker.MakeToil(
                "OperateGarageDoor");

            operateGarageDoor.initAction = DoWork;

            operateGarageDoor.defaultCompleteMode =
                ToilCompleteMode.Instant;

            yield return operateGarageDoor;
        }

        /// <summary>
        /// Performs the garage door operation associated
        /// with the current job.
        /// </summary>
        public abstract void DoWork();

        /// <summary>
        /// Determines whether the requested garage door
        /// operation is no longer valid.
        /// </summary>
        /// <returns>
        /// True if the operation has been canceled or its
        /// target is no longer valid; otherwise, false.
        /// </returns>
        public abstract bool RequestCancelled();

        #endregion
    }
}
