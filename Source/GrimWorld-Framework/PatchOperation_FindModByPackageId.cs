using System.Collections.Generic;
using System.Xml;
using Verse;

namespace GW_Frame
{
    /// <summary>
    /// Conditionally applies XML patch operations based on the package
    /// identifiers of active mods rather than their display names.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Package identifiers remain independent of mod display names,
    /// allowing renamed modules to retain XML patch compatibility.
    /// </para>
    /// <para>
    /// Multiple package identifiers use OR semantics, meaning that
    /// only one listed mod needs to be active.
    /// </para>
    /// </remarks>
    public class PatchOperation_FindModByPackageId : PatchOperation
    {
        #region XML Configuration

        /// <summary>
        /// Package identifiers used to determine whether any of the
        /// specified mods are active.
        /// </summary>
        public List<string> packageIds;

        /// <summary>
        /// Optional patch operation applied when at least one of the
        /// specified package identifiers belongs to an active mod.
        /// </summary>
        public PatchOperation match;

        /// <summary>
        /// Optional patch operation applied when none of the specified
        /// package identifiers belong to an active mod.
        /// </summary>
        public PatchOperation nomatch;

        #endregion

        #region Mod Detection

        /// <summary>
        /// Determines whether any of the configured package identifiers
        /// belong to an active mod.
        /// </summary>
        /// <returns>
        /// True when at least one configured mod is active;
        /// otherwise, false.
        /// </returns>
        private bool HasActiveMod()
        {
            if (packageIds.NullOrEmpty())
            {
                return false;
            }

            foreach (string packageId in packageIds)
            {
                // Ignore empty or whitespace-only identifiers.
                if (string.IsNullOrWhiteSpace(packageId))
                {
                    continue;
                }

                // Use RimWorld's native identifier lookup to handle
                // normalization and Workshop package ID postfixes.
                if (ModLister.GetActiveModWithIdentifier(
                        packageId,
                        ignorePostfix: true) != null)
                {
                    return true;
                }
            }

            return false;
        }

        #endregion

        #region Patch Execution

        /// <inheritdoc />
        protected override bool ApplyWorker(XmlDocument xml)
        {
            // Select the appropriate operation using OR semantics.
            PatchOperation operation = HasActiveMod()
                ? match
                : nomatch;

            // An omitted branch is a successful no-op.
            if (operation == null)
            {
                return true;
            }

            // Use Apply rather than ApplyWorker to preserve the
            // child operation's success modes and internal tracking.
            return operation.Apply(xml);
        }

        #endregion
    }
}
