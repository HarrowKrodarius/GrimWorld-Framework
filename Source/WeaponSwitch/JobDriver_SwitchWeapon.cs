using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace WeaponSwitch
{
    /// <summary>
    /// Performs a configurable delayed weapon mode transition
    /// while validating the pawn's equipment throughout the job.
    /// </summary>
    public class JobDriver_SwitchWeapon : JobDriver
    {
        #region State

        private WeaponSwitchOption requestedOption;

        #endregion

        #region Properties

        /// <summary>
        /// Gets the switching component belonging to the
        /// original weapon targeted by this job.
        /// </summary>
        private CompSwitchWeapon SwitchComponent =>
            job?.targetA.Thing
                ?.TryGetComp<CompSwitchWeapon>();

        #endregion

        #region Job validation

        /// <inheritdoc/>
        public override bool TryMakePreToilReservations(
            bool errorOnFailed)
        {
            // Equipped weapons do not require a separate
            // map reservation.
            return ResolveRequestedOption() &&
                   CanContinueSwitching();
        }

        /// <summary>
        /// Captures the switching option independently of
        /// subsequent commands issued to the component.
        /// </summary>
        private bool ResolveRequestedOption()
        {
            if (requestedOption?.weapon != null)
            {
                return true;
            }

            CompSwitchWeapon component =
                SwitchComponent;

            if (component == null)
            {
                return false;
            }

            var options =
                component.Props?.weaponsToSwitch;

            if (options != null &&
                job.count >= 0 &&
                job.count < options.Count)
            {
                requestedOption =
                    CopyOption(options[job.count]);
            }
            else
            {
                // Older saves and jobs used only the
                // component's pending switching option.
                requestedOption =
                    CopyOption(
                        component.curWeaponSwitchOption);
            }

            return requestedOption?.weapon != null;
        }

        /// <summary>
        /// Creates an independent copy of the selected
        /// switching configuration.
        /// </summary>
        private static WeaponSwitchOption CopyOption(
            WeaponSwitchOption option)
        {
            if (option == null)
            {
                return null;
            }

            return new WeaponSwitchOption
            {
                label = option.label,
                description = option.description,
                texPath = option.texPath,
                weapon = option.weapon,
                retainAmmoOnTransfer =
                    option.retainAmmoOnTransfer,
                ticksToSwitchWeapon =
                    option.ticksToSwitchWeapon,
                sound = option.sound
            };
        }

        /// <summary>
        /// Determines whether the original weapon remains
        /// equipped and eligible for the requested transition.
        /// </summary>
        private bool CanContinueSwitching()
        {
            if (pawn == null ||
                pawn.Destroyed ||
                pawn.Dead ||
                pawn.Downed ||
                pawn.equipment == null ||
                job == null ||
                requestedOption?.weapon == null)
            {
                return false;
            }

            Thing weapon = job.targetA.Thing;

            if (weapon == null ||
                weapon.Destroyed ||
                pawn.equipment.Primary != weapon ||
                !pawn.equipment.Contains(weapon))
            {
                return false;
            }

            CompSwitchWeapon component =
                SwitchComponent;

            return component != null &&
                   component.Pawn == pawn &&
                   component.CanSwitchTo(
                       requestedOption,
                       out _);
        }

        #endregion

        #region Job execution

        /// <inheritdoc/>
        protected override IEnumerable<Toil> MakeNewToils()
        {
            ResolveRequestedOption();

            this.FailOn(
                () => !CanContinueSwitching());

            AddFinishAction(
                _ => ClearPendingOption());

            // Preserve the original two-toil layout so
            // historical pending jobs retain their indices.
            int duration =
                System.Math.Max(
                    1,
                    requestedOption?.ticksToSwitchWeapon
                        ?? 1);

            yield return Toils_General.Wait(duration)
                .WithProgressBarToilDelay(
                    TargetIndex.A,
                    false,
                    -0.5f);

            Toil completeSwitch =
                ToilMaker.MakeToil(
                    "CompleteWeaponSwitch");

            completeSwitch.initAction = () =>
            {
                if (!CanContinueSwitching())
                {
                    EndJobWith(
                        JobCondition.Incompletable);

                    return;
                }

                CompSwitchWeapon component =
                    SwitchComponent;

                if (component == null ||
                    !component.TrySwitchWeapon(
                        requestedOption))
                {
                    EndJobWith(
                        JobCondition.Incompletable);
                }

                // Complete immediately after replacing the weapon.
                // The original equipment validation no longer applies.
                else
                {
                    EndJobWith(JobCondition.Succeeded);
                }
            };

            completeSwitch.defaultCompleteMode =
                ToilCompleteMode.Instant;

            yield return completeSwitch;
        }

        /// <summary>
        /// Clears pending component state when the job ends,
        /// provided another switching job has not taken over.
        /// </summary>
        private void ClearPendingOption()
        {
            CompSwitchWeapon component =
                SwitchComponent;

            if (component == null ||
                requestedOption?.weapon == null)
            {
                return;
            }

            Job currentJob = pawn?.CurJob;

            if (currentJob != null &&
                currentJob != job &&
                currentJob.def ==
                    WeaponSwitchMod.WS_SwitchWeapon &&
                currentJob.targetA.Thing ==
                    job?.targetA.Thing)
            {
                return;
            }

            if (component.curWeaponSwitchOption?.weapon ==
                requestedOption.weapon)
            {
                component.curWeaponSwitchOption = null;
            }
        }

        #endregion

        #region Serialization

        /// <inheritdoc/>
        public override void ExposeData()
        {
            base.ExposeData();

            // Additional backward-compatible job state.
            // Historical jobs fall back to the component's
            // original curWeaponSwitchOption field.
            Scribe_Deep.Look(
                ref requestedOption,
                "requestedOption");
        }

        #endregion
    }
}
