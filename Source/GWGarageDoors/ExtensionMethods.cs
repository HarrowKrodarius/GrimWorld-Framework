namespace Vehicles_of_Grimworld
{
    /// <summary>
    /// Provides mathematical extension methods used by garage doors.
    /// </summary>
    public static class ExtensionMethods
    {
        #region Mathematical Extensions

        /// <summary>
        /// Maps a floating-point value from one numerical range
        /// to another using linear interpolation.
        /// </summary>
        /// <param name="value">
        /// The value to map.
        /// </param>
        /// <param name="minSource">
        /// The minimum value of the source range.
        /// </param>
        /// <param name="maxSource">
        /// The maximum value of the source range.
        /// </param>
        /// <param name="minTarget">
        /// The minimum value of the target range.
        /// </param>
        /// <param name="maxTarget">
        /// The maximum value of the target range.
        /// </param>
        /// <returns>
        /// The corresponding value in the target range.
        /// </returns>
        /// <remarks>
        /// The original calculation is preserved, including its
        /// ability to extrapolate beyond the supplied source range.
        /// The source range must have a nonzero length.
        /// </remarks>
        public static float Map(
            this float value,
            float minSource,
            float maxSource,
            float minTarget,
            float maxTarget)
        {
            return (value - minSource)
                / (maxSource - minSource)
                * (maxTarget - minTarget)
                + minTarget;
        }

        #endregion
    }
}