using Verse;
using Verse.AI;

namespace Vehicles_of_Grimworld
{
    /// <summary>
    /// Discovers manual garage doors that have been designated
    /// for closing and creates their associated pawn jobs.
    /// </summary>
    public sealed class WorkGiver_CloseGarage :
        WorkGiver_ManageGarage
    {
        #region Job Availability

        /// <inheritdoc />
        public sealed override bool HasJobOnThing(
            Pawn pawn,
            Thing t,
            bool forced = false)
        {
            return CanOperateGarage(
                pawn,
                t,
                VehiclesOfGrimworldDefOf.GW_CloseGarageDoorRequest,
                forced);
        }

        #endregion

        #region Job Creation

        /// <inheritdoc />
        public sealed override Job JobOnThing(
            Pawn pawn,
            Thing t,
            bool forced = false)
        {
            // Revalidate the request before constructing the
            // job in case the target or designation has changed.
            if (!HasJobOnThing(pawn, t, forced))
            {
                return null;
            }

            return JobMaker.MakeJob(
                VehiclesOfGrimworldDefOf.GW_CloseGarageDoor,
                t);
        }

        #endregion
    }
}