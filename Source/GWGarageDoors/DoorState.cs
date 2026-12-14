namespace Vehicles_of_Grimworld
{
    /// <summary>
    /// Represents the current operational state of a garage door.
    /// </summary>
    /// <remarks>
    /// The original numeric values must remain unchanged to preserve
    /// compatibility with existing saved games.
    /// </remarks>
    public enum DoorState : byte
    {
        /// <summary>
        /// The garage door is fully closed.
        /// </summary>
        Closed = 0,

        /// <summary>
        /// The garage door is fully open.
        /// </summary>
        Open = 1,

        /// <summary>
        /// The garage door is transitioning from closed to open.
        /// </summary>
        Opening = 2,

        /// <summary>
        /// The garage door is transitioning from open to closed.
        /// </summary>
        Closing = 3
    }
}