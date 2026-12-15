using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace GW_Frame
{
    /// <summary>
    /// Evaluates gene, xenotype, and hediff equipment restrictions
    /// without modifying shared equipment definitions.
    /// </summary>
    public static class EquipRestrictUtility
    {
        #region Public API

        /// <summary>
        /// Determines whether a pawn satisfies the equipment
        /// restrictions configured on a thing definition.
        /// </summary>
        /// <param name="pawn">The pawn attempting to equip the item.</param>
        /// <param name="def">The equipment definition.</param>
        /// <param name="reason">
        /// A localized rejection reason when eligibility fails.
        /// </param>
        /// <returns>
        /// True when all configured restrictions are satisfied.
        /// </returns>
        public static bool CanEquip(
            Pawn pawn,
            ThingDef def,
            out string reason)
        {
            reason = null;

            EquipRestrictExtension extension =
                def?.GetModExtension<EquipRestrictExtension>();

            if (extension == null)
                return true;

            if (pawn == null)
                return false;

            return CheckXenotypes(pawn, extension, out reason)
                && CheckGenes(pawn, extension, out reason)
                && CheckHediffs(pawn, extension, out reason);
        }

        #endregion

        #region Xenotype restrictions

        /// <summary>
        /// Evaluates allowed and forbidden xenotypes independently
        /// of the number of genes possessed by the pawn.
        /// </summary>
        private static bool CheckXenotypes(
            Pawn pawn,
            EquipRestrictExtension extension,
            out string reason)
        {
            reason = null;

            XenotypeDef xenotype = pawn.genes?.Xenotype;

            List<XenotypeDef> required =
                extension.requireOneOfXenotypeToEquip;

            List<XenotypeDef> forbidden =
                extension.forbiddenXenotypesToEquip;

            if (!required.NullOrEmpty()
                && (xenotype == null || !required.Contains(xenotype)))
            {
                XenotypeDef first = required[0];

                reason = required.Count == 1 && first != null
                    ? "GW_XenoRestrictedEquipment_One"
                        .Translate(first.LabelCap).Resolve()
                    : "GW_XenoRestrictedEquipment_AnyOne"
                        .Translate().Resolve();

                return false;
            }

            if (xenotype != null
                && !forbidden.NullOrEmpty()
                && forbidden.Contains(xenotype))
            {
                reason = "GW_XenoRestrictedEquipment_None"
                    .Translate(xenotype.LabelCap).Resolve();

                return false;
            }

            return true;
        }

        #endregion

        #region Gene restrictions

        /// <summary>
        /// Evaluates required and forbidden genes while preserving
        /// the historical presence-based restriction behavior.
        /// </summary>
        private static bool CheckGenes(
            Pawn pawn,
            EquipRestrictExtension extension,
            out string reason)
        {
            reason = null;

            List<GeneDef> required = extension.requiredGenesToEquip;
            List<GeneDef> anyOf = extension.requireOneOfGenesToEquip;
            List<GeneDef> forbidden = extension.forbiddenGenesToEquip;

            if (required.NullOrEmpty()
                && anyOf.NullOrEmpty()
                && forbidden.NullOrEmpty())
            {
                return true;
            }

            if (pawn.genes == null
                && (!required.NullOrEmpty() || !anyOf.NullOrEmpty()))
            {
                reason = "GW_GenesNotFound".Translate().Resolve();

                return false;
            }

            return CheckRequirements(
                required,
                anyOf,
                forbidden,
                gene => HasGene(pawn, gene),
                "GW_GeneRestrictedEquipment",
                out reason);
        }

        /// <summary>
        /// Checks whether a pawn possesses a gene, regardless of
        /// whether that gene is currently active or overridden.
        /// </summary>
        private static bool HasGene(Pawn pawn, GeneDef geneDef)
        {
            if (geneDef == null || pawn?.genes == null)
                return false;

            List<Gene> genes = pawn.genes.GenesListForReading;

            if (genes == null)
                return false;

            foreach (Gene gene in genes)
            {
                if (gene?.def == geneDef)
                    return true;
            }

            return false;
        }

        #endregion

        #region Hediff restrictions

        /// <summary>
        /// Evaluates health condition requirements, including pawns
        /// without any existing hediffs.
        /// </summary>
        private static bool CheckHediffs(
            Pawn pawn,
            EquipRestrictExtension extension,
            out string reason)
        {
            HediffSet hediffSet = pawn.health?.hediffSet;

            return CheckRequirements(
                extension.requiredHediffsToEquip,
                extension.requireOneOfHediffsToEquip,
                extension.forbiddenHediffsToEquip,
                hediff => hediff != null
                    && hediffSet?.HasHediff(hediff) == true,
                "GW_HediffRestrictedEquipment",
                out reason);
        }

        #endregion

        #region Shared requirement evaluation

        /// <summary>
        /// Evaluates all-of, any-of, and forbidden definition lists
        /// without modifying the configured collections.
        /// </summary>
        private static bool CheckRequirements<T>(
            List<T> required,
            List<T> anyOf,
            List<T> forbidden,
            Func<T, bool> isPresent,
            string translationPrefix,
            out string reason)
            where T : Def
        {
            reason = null;

            // Forbidden attributes take precedence.
            if (!forbidden.NullOrEmpty())
            {
                foreach (T entry in forbidden)
                {
                    if (entry == null || !isPresent(entry))
                        continue;

                    reason = (translationPrefix + "_None")
                        .Translate(entry.LabelCap).Resolve();

                    return false;
                }
            }

            // Every required attribute must be present.
            if (!required.NullOrEmpty())
            {
                foreach (T entry in required)
                {
                    if (entry != null && isPresent(entry))
                        continue;

                    reason = required.Count == 1 && entry != null
                        ? (translationPrefix + "_One")
                            .Translate(entry.LabelCap).Resolve()
                        : (translationPrefix + "_All")
                            .Translate().Resolve();

                    return false;
                }
            }

            // At least one alternative attribute must be present.
            if (!anyOf.NullOrEmpty())
            {
                foreach (T entry in anyOf)
                {
                    if (entry != null && isPresent(entry))
                        return true;
                }

                T first = anyOf[0];

                reason = anyOf.Count == 1 && first != null
                    ? (translationPrefix + "_One")
                        .Translate(first.LabelCap).Resolve()
                    : (translationPrefix + "_AnyOne")
                        .Translate().Resolve();

                return false;
            }

            return true;
        }

        #endregion
    }
}
