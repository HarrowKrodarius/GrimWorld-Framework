namespace Vehicles_of_Grimworld
{
    /// <summary>
    /// Executes a pawn job that manually opens a garage door.
    /// </summary>
    public sealed class JobDriver_OpenGarage :
        JobDriver_GarageControlBase
    {
        #region Job Execution

        /// <inheritdoc />
        public override void DoWork()
        {
            GarageDoor garageDoor = GarageDoor;

            // Revalidate the operation immediately before
            // starting the opening transition.
            if (garageDoor == null ||
                !garageDoor.Spawned ||
                RequestCancelled())
            {
                return;
            }

            garageDoor.StartOpening();
        }

        /// <inheritdoc />
        public override bool RequestCancelled()
        {
            GarageDoor garageDoor = GarageDoor;

            if (garageDoor == null || !garageDoor.Spawned)
            {
                return true;
            }

            // The operation remains valid only while its
            // original opening designation exists.
            return garageDoor.Map.designationManager.DesignationOn(
                garageDoor,
                VehiclesOfGrimworldDefOf.GW_OpenGarageDoorRequest)
                == null;
        }

        #endregion
    }
}