using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace Chamber
{
    /// <summary>
    /// Registers the Harmony patches used by the indoctrination
    /// chamber implementation.
    /// </summary>
    public class IndoctrinatingChamber_HarmonyPatches : Mod
    {
        /// <summary>
        /// Initializes Chamber Harmony patches.
        /// </summary>
        /// <param name="content">
        /// The Framework mod content pack.
        /// </param>
        public IndoctrinatingChamber_HarmonyPatches(
            ModContentPack content) : base(content)
        {
            new Harmony("Chamber").PatchAll(
                typeof(IndoctrinatingChamber_HarmonyPatches)
                    .Assembly);
        }
    }

    /// <summary>
    /// Warns the player when an open designation interrupts
    /// an unfinished indoctrination treatment.
    /// </summary>
    [HarmonyPatch(
        typeof(Designator_Open),
        "DesignateThing")]
    public class DesignatorOpen_Chamber_Warning
    {
        /// <summary>
        /// Displays a warning for unfinished treatments only.
        /// </summary>
        /// <param name="t">The designated thing.</param>
        [HarmonyPostfix]
        public static void Postfix(Thing t)
        {
            if (t is Building_Chamber chamber &&
                chamber.TreatmentInProgress)
            {
                Messages.Message(
                    "IndoctrinationChamber_EarlyEjectionWarning".Translate(),
                    chamber,
                    MessageTypeDefOf.CautionInput,
                    historical: false);
            }
        }
    }

    /// <summary>
    /// Prevents indoctrination chambers from being selected
    /// by ordinary cryptosleep transport jobs.
    /// </summary>
    /// <remarks>
    /// The historical class name is retained for compatibility.
    /// Candidate filtering now occurs before vanilla selection
    /// rather than discarding an already selected result.
    /// </remarks>
    [HarmonyPatch(
        typeof(Building_CryptosleepCasket),
        "FindCryptosleepCasketFor")]
    public class CasketPostfix
    {
        /// <summary>
        /// Initializes and filters the vanilla cryptosleep
        /// candidate cache without replacing the search method.
        /// </summary>
        /// <param name="___cachedCaskets">
        /// The vanilla cached list of cryptosleep definitions.
        /// </param>
        [HarmonyPrefix]
        public static void Prefix(
            ref List<ThingDef> ___cachedCaskets)
        {
            if (___cachedCaskets == null)
            {
                // Use the same candidate criteria as vanilla
                // while excluding indoctrination chambers.
                ___cachedCaskets = DefDatabase<ThingDef>
                    .AllDefs
                    .Where(def =>
                        def.IsCryptosleepCasket &&
                        !IsChamberDefinition(def))
                    .ToList();

                return;
            }

            // Also handle a cache previously initialized by
            // vanilla or another compatible mod.
            ___cachedCaskets.RemoveAll(
                IsChamberDefinition);
        }

        /// <summary>
        /// Determines whether a definition represents an
        /// indoctrination chamber.
        /// </summary>
        /// <param name="def">The building definition.</param>
        /// <returns>
        /// True when the definition represents a Chamber.
        /// </returns>
        private static bool IsChamberDefinition(ThingDef def)
        {
            return def != null &&
                (def.GetModExtension<ChamberModExtension>() != null ||
                 (def.thingClass != null &&
                  typeof(Building_Chamber)
                      .IsAssignableFrom(def.thingClass)));
        }
    }

    /// <summary>
    /// Supplies the right-click interaction used to transport
    /// eligible prisoners to an indoctrination chamber.
    /// </summary>
    public class ChamberFloatMenuProvider :
        FloatMenuOptionProvider
    {
        #region Provider configuration

        protected override bool Drafted => false;

        protected override bool Undrafted => true;

        protected override bool Multiselect => false;

        protected override bool RequiresManipulation => true;

        #endregion

        #region Target validation and options

        /// <inheritdoc/>
        public override IEnumerable<FloatMenuOption> GetOptions(
            FloatMenuContext context)
        {
            if (context.FirstSelectedPawn == null)
            {
                yield break;
            }

            // Preserve the historical Thing-based targeting
            // mechanism for prisoner transport interactions.
            foreach (Pawn clickedPawn in
                context.ClickedThings.OfType<Pawn>().Distinct())
            {
                FloatMenuOption option =
                    CreateChamberOption(clickedPawn, context);

                if (option != null)
                {
                    yield return option;
                }
            }
        }

        /// <summary>
        /// Creates a transport option for an eligible prisoner
        /// when an available chamber can be reached.
        /// </summary>
        /// <param name="clickedPawn">The intended occupant.</param>
        /// <param name="context">The float menu context.</param>
        /// <returns>
        /// The available transport option, or null.
        /// </returns>
        private FloatMenuOption CreateChamberOption(
            Pawn clickedPawn,
            FloatMenuContext context)
        {
            Pawn traveler = context.FirstSelectedPawn;

            if (traveler == null ||
                traveler == clickedPawn ||
                !Building_Chamber.IsEligibleForTreatment(
                    clickedPawn))
            {
                return null;
            }

            if (!traveler.CanReserveAndReach(
                clickedPawn,
                PathEndMode.OnCell,
                Danger.Deadly,
                1,
                -1,
                null,
                ignoreOtherReservations: true))
            {
                return null;
            }

            if (Building_Chamber.FindChamberFor(
                clickedPawn,
                traveler,
                ignoreOtherReservations: true) == null)
            {
                return null;
            }

            string label =
                "IndoctrinationChamber_CarryToJob".Translate();

            Action action = () =>
                OrderTransport(clickedPawn, traveler);

            return FloatMenuUtility.DecoratePrioritizedTask(
                new FloatMenuOption(
                    label,
                    action,
                    MenuOptionPriority.Default,
                    null,
                    clickedPawn),
                traveler,
                clickedPawn);
        }

        /// <summary>
        /// Revalidates the intended prisoner and creates
        /// the transport job.
        /// </summary>
        /// <param name="occupant">
        /// The prisoner to transport.
        /// </param>
        /// <param name="traveler">
        /// The selected pawn performing the transport.
        /// </param>
        private static void OrderTransport(
            Pawn occupant,
            Pawn traveler)
        {
            if (traveler == null ||
                traveler.Destroyed ||
                traveler.Dead ||
                !Building_Chamber.IsEligibleForTreatment(
                    occupant))
            {
                return;
            }

            if (!traveler.CanReserveAndReach(
                occupant,
                PathEndMode.OnCell,
                Danger.Deadly,
                1,
                -1,
                null,
                ignoreOtherReservations: true))
            {
                return;
            }

            Building_CryptosleepCasket destination =
                Building_Chamber.FindChamberFor(
                    occupant,
                    traveler)
                ?? Building_Chamber.FindChamberFor(
                    occupant,
                    traveler,
                    ignoreOtherReservations: true);

            if (destination == null)
            {
                Messages.Message(
                    "IndoctrinationChamber_NoAvailableChamber".Translate(),
                    occupant,
                    MessageTypeDefOf.RejectInput,
                    historical: false);

                return;
            }

            Job job = JobMaker.MakeJob(
                DefOfs.CarryToIndoctrinatingChamberJob,
                occupant,
                destination);

            job.count = 1;

            traveler.jobs.TryTakeOrderedJob(
                job,
                JobTag.Misc);
        }

        #endregion
    }
}
