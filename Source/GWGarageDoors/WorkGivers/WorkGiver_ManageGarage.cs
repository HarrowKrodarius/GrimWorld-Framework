using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace Vehicles_of_Grimworld
{
    /// <summary>
    /// Provides shared work giver functionality for manually
    /// operated garage doors.
    /// </summary>
    /// <remarks>
    /// The original garage door registry, pathfinding behavior,
    /// and reservation settings are preserved.
    /// </remarks>
    public abstract class WorkGiver_ManageGarage :
        WorkGiver_Scanner
    {
        #region Pathfinding

        /// <inheritdoc />
        public sealed override PathEndMode PathEndMode =>
            PathEndMode.Touch;

        /// <inheritdoc />
        public sealed override Danger MaxPathDanger(Pawn pawn)
        {
            // Preserve the original maximum path danger.
            return Danger.Deadly;
        }

        #endregion

        #region Garage Door Discovery

        /// <inheritdoc />
        public sealed override IEnumerable<Thing>
            PotentialWorkThingsGlobal(Pawn pawn)
        {
            if (pawn == null ||
                pawn.Map == null ||
                GarageDoor.GarageDoors == null)
            {
                yield break;
            }

            Map map = pawn.Map;

            foreach (GarageDoor garageDoor
                in GarageDoor.GarageDoors)
            {
                // Ignore invalid registry entries and doors
                // belonging to other maps.
                if (garageDoor == null ||
                    garageDoor.Destroyed ||
                    !garageDoor.Spawned ||
                    garageDoor.Map != map)
                {
                    continue;
                }

                // Powered garage doors do not require manual
                // pawn operation jobs.
                if (garageDoor is GarageAutodoor)
                {
                    continue;
                }

                yield return garageDoor;
            }
        }

        #endregion

        #region Operation Validation

        /// <summary>
        /// Determines whether a pawn can perform a requested
        /// manual garage door operation.
        /// </summary>
        /// <param name="pawn">
        /// The pawn being evaluated for the operation.
        /// </param>
        /// <param name="target">
        /// The potential garage door target.
        /// </param>
        /// <param name="designationDef">
        /// The designation required for the operation.
        /// </param>
        /// <param name="forced">
        /// Whether the player explicitly ordered the job.
        /// </param>
        /// <returns>
        /// True if the requested operation exists and the pawn
        /// can reserve and reach the garage door.
        /// </returns>
        protected bool CanOperateGarage(
            Pawn pawn,
            Thing target,
            DesignationDef designationDef,
            bool forced)
        {
            if (pawn == null ||
                pawn.Map == null ||
                designationDef == null)
            {
                return false;
            }

            if (target is not GarageDoor garageDoor ||
                garageDoor is GarageAutodoor ||
                garageDoor.Destroyed ||
                !garageDoor.Spawned ||
                garageDoor.Map != pawn.Map)
            {
                return false;
            }

            // Check the designation before performing the more
            // expensive reservation and pathfinding checks.
            if (garageDoor.Map.designationManager.DesignationOn(
                garageDoor,
                designationDef) == null)
            {
                return false;
            }

            // Preserve the original reservation capacity,
            // interaction distance, and forced-job behavior.
            return pawn.CanReserveAndReach(
                garageDoor,
                PathEndMode,
                MaxPathDanger(pawn),
                maxPawns: 1,
                stackCount: -1,
                layer: null,
                ignoreOtherReservations: forced);
        }

        #endregion
    }
}