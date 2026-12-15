using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace Chamber
{
    /// <summary>
    /// Carries an eligible prisoner to an indoctrination chamber
    /// and initiates treatment after successful containment.
    /// </summary>
    public class JobDriver_CarryToChamber : JobDriver
    {
        #region Constants

        private const TargetIndex TakeeInd = TargetIndex.A;
        private const TargetIndex DropPodInd = TargetIndex.B;

        private const int LoadingDuration = 500;

        #endregion

        #region Job targets

        /// <summary>
        /// Gets the prisoner being transported.
        /// </summary>
        protected Pawn Takee =>
            job.GetTarget(TakeeInd).Thing as Pawn;

        /// <summary>
        /// Gets the destination chamber.
        /// </summary>
        protected Building_CryptosleepCasket DropPod =>
            job.GetTarget(DropPodInd).Thing
                as Building_CryptosleepCasket;

        /// <summary>
        /// Gets the destination as an indoctrination chamber.
        /// </summary>
        private Building_Chamber Chamber =>
            DropPod as Building_Chamber;

        #endregion

        #region Reservations

        /// <inheritdoc/>
        public override bool TryMakePreToilReservations(
            bool errorOnFailed)
        {
            if (!CanContinueTreatmentJob())
            {
                return false;
            }

            if (!pawn.Reserve(
                Takee,
                job,
                1,
                -1,
                null,
                errorOnFailed))
            {
                return false;
            }

            // Preserve vanilla reservation behavior. The job
            // system manages cleanup when reservation fails.
            return pawn.Reserve(
                Chamber,
                job,
                1,
                -1,
                null,
                errorOnFailed);
        }

        #endregion

        #region Job validation

        /// <summary>
        /// Determines whether the prisoner and chamber remain
        /// valid throughout the transport job.
        /// </summary>
        /// <returns>
        /// True when the chamber can still accept the prisoner.
        /// </returns>
        private bool CanContinueTreatmentJob()
        {
            Pawn takee = Takee;
            Building_Chamber chamber = Chamber;

            return takee != null &&
                chamber != null &&
                !chamber.Destroyed &&
                chamber.Spawned &&
                chamber.Faction == Faction.OfPlayer &&
                chamber.MapHeld == pawn.MapHeld &&
                takee.MapHeld == pawn.MapHeld &&
                !chamber.IsForbidden(pawn) &&
                Building_Chamber.IsEligibleForTreatment(takee) &&
                chamber.Accepts(takee);
        }

        #endregion

        #region Job lifecycle

        /// <inheritdoc/>
        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDestroyedOrNull(TakeeInd);
            this.FailOnDestroyedOrNull(DropPodInd);
            this.FailOnAggroMentalState(TakeeInd);

            this.FailOn(
                () => !CanContinueTreatmentJob());

            // Reach and collect the intended prisoner.
            Toil goToTakee = Toils_Goto.GotoThing(
                    TakeeInd,
                    PathEndMode.OnCell)
                .FailOnDestroyedNullOrForbidden(TakeeInd)
                .FailOnDespawnedNullOrForbidden(DropPodInd)
                .FailOn(
                    () => Chamber == null ||
                          Chamber.HasAnyContents)
                .FailOn(
                    () => !pawn.CanReach(
                        Takee,
                        PathEndMode.OnCell,
                        Danger.Deadly))
                .FailOnSomeonePhysicallyInteracting(TakeeInd);

            Toil startCarryingTakee =
                Toils_Haul.StartCarryThing(TakeeInd);

            Toil goToChamber = Toils_Goto.GotoThing(
                DropPodInd,
                PathEndMode.InteractionCell);

            // Preserve support for jobs resumed while the
            // prisoner is already being carried.
            yield return Toils_Jump.JumpIf(
                goToChamber,
                () => pawn.IsCarryingPawn(Takee));

            yield return goToTakee;
            yield return startCarryingTakee;
            yield return goToChamber;

            // Preserve the original chamber loading duration.
            Toil loadOccupant = Toils_General.Wait(
                LoadingDuration,
                DropPodInd);

            loadOccupant.FailOnCannotTouch(
                DropPodInd,
                PathEndMode.InteractionCell);

            loadOccupant.WithProgressBarToilDelay(
                DropPodInd);

            yield return loadOccupant;

            // Preserve the historical final toil name.
            Toil acceptOccupant =
                ToilMaker.MakeToil("MakeNewToils");

            acceptOccupant.initAction = delegate
            {
                Pawn takee = Takee;
                Building_Chamber chamber = Chamber;

                if (!CanContinueTreatmentJob() ||
                    !pawn.IsCarryingPawn(takee))
                {
                    EndJobWith(JobCondition.Incompletable);
                    return;
                }

                bool accepted = chamber.TryAcceptThing(takee);

                bool contained = chamber
                    .GetDirectlyHeldThings()
                    .Contains(takee);

                if (!accepted || !contained)
                {
                    EndJobWith(JobCondition.Incompletable);
                }

                // Successful admission initializes treatment
                // through Building_Chamber.TryAcceptThing().
            };

            acceptOccupant.defaultCompleteMode =
                ToilCompleteMode.Instant;

            yield return acceptOccupant;
        }

        /// <inheritdoc/>
        public override object[] TaleParameters()
        {
            return new object[] { pawn, Takee };
        }

        #endregion
    }
}
