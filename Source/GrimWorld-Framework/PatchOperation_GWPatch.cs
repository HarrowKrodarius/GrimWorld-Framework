using System.Collections.Generic;
using System.Xml;
using Verse;
using GW_Frame.Settings;

namespace GW_Frame
{
    /// <summary>
    /// Conditionally applies GrimWorld XML patch operations according
    /// to Framework settings and active GrimWorld modules.
    /// </summary>
    public class PatchOperation_GWPatch : PatchOperation
    {
        #region XML Configuration

        /// <summary>
        /// Identifies the configurable GrimWorld patch setting.
        /// </summary>
        public string patchName;

        /// <summary>
        /// Patch operations executed when the configured patch
        /// is enabled.
        /// </summary>
        public List<PatchOperation> operations;

        #endregion

        #region Module Detection

        /// <summary>
        /// Determines whether any of the GrimWorld modules supported
        /// by the existing configurable patch system are active.
        /// </summary>
        /// <returns>
        /// True when at least one supported module is active;
        /// otherwise, false.
        /// </returns>
        private static bool AnyGWActive()
        {
            return ModsConfig.IsActive("Grimworld.Core") ||
                   ModsConfig.IsActive("Grimworld.AstraMilitarum") ||
                   ModsConfig.IsActive("grimworld.talonOfTheEmperor") ||
                   ModsConfig.IsActive("grimworld.HighestRulers");
        }

        #endregion

        #region Patch Execution

        /// <inheritdoc />
        protected override bool ApplyWorker(XmlDocument xml)
        {
            SettingsRecord_Patches s =
                SettingsTabRecord_Patches.SettingsRecord;

            // Preserve the original behavior when patch settings
            // are not available.
            if (s == null)
            {
                return true;
            }

            bool enabled = false;

            // Preserve existing setting keys and module requirements.
            switch (patchName)
            {
                case "GWCat":
                    enabled = s.Get("GWCat") && AnyGWActive();
                    break;

                case "GWCore":
                    enabled = s.Get("GWCore") &&
                              ModsConfig.IsActive("Grimworld.Core");
                    break;

                case "GWResearch":
                    enabled = s.Get("GWResearch") && AnyGWActive();
                    break;

                case "GWGravship":
                    enabled = s.Get("GWGravship") && AnyGWActive();
                    break;

                case "GWBalance":
                    enabled = s.Get("GWBalance") && AnyGWActive();
                    break;

                case "GWGene":
                    enabled = s.Get("GWGene") && AnyGWActive();
                    break;

                case "VEHook":
                    enabled = s.Get("VEHook") && AnyGWActive();
                    break;

                case "GWPowerArmorRestrict":
                    enabled = s.Get("GWPowerArmorRestrict") &&
                              AnyGWActive();
                    break;

                default:
                    enabled = false;
                    break;
            }

            // Disabled patches are successful no-ops.
            if (!enabled)
            {
                return true;
            }

            if (!operations.NullOrEmpty())
            {
                foreach (PatchOperation op in operations)
                {
                    // Preserve the original FindMod failure handling
                    // for both supported mod-detection operations.
                    if (op is PatchOperationFindMod ||
                        op is PatchOperation_FindModByPackageId)
                    {
                        if (!op.Apply(xml))
                        {
                            continue;
                        }
                    }
                    // Preserve the original permissive behavior
                    // for direct XML modification operations.
                    else if (op is PatchOperationAdd ||
                             op is PatchOperationRemove ||
                             op is PatchOperationReplace)
                    {
                        op.Apply(xml);
                    }
                    // Other operation types retain strict failure
                    // propagation.
                    else
                    {
                        if (!op.Apply(xml))
                        {
                            return false;
                        }
                    }
                }
            }

            return true;
        }

        #endregion
    }
}
