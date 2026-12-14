using RimWorld;
using Verse;

namespace Vehicles_of_Grimworld
{
    /// <summary>
    /// Provides strongly typed references to the definitions used
    /// by manual garage door operations.
    /// </summary>
    [DefOf]
    public static class VehiclesOfGrimworldDefOf
    {
        #region Designation Definitions

        /// <summary>
        /// Designation requesting that a manual garage door be opened.
        /// </summary>
        public static DesignationDef GW_OpenGarageDoorRequest;

        /// <summary>
        /// Designation requesting that a manual garage door be closed.
        /// </summary>
        public static DesignationDef GW_CloseGarageDoorRequest;

        #endregion

        #region Job Definitions

        /// <summary>
        /// Job responsible for opening a manual garage door.
        /// </summary>
        public static JobDef GW_OpenGarageDoor;

        /// <summary>
        /// Job responsible for closing a manual garage door.
        /// </summary>
        public static JobDef GW_CloseGarageDoor;

        #endregion

        #region Initialization

        /// <summary>
        /// Ensures that RimWorld initializes the definition references
        /// before they are accessed.
        /// </summary>
        static VehiclesOfGrimworldDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(
                typeof(VehiclesOfGrimworldDefOf));
        }

        #endregion
    }
}