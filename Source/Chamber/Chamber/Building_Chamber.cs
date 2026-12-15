using System;
using System.Collections.Generic;
using System.Linq;
using Chamber.Settings;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace Chamber
{
    /// <summary>
    /// Provides a single-occupant chamber for removing unwavering
    /// loyalty and prisoner resistance through indoctrination.
    /// </summary>
    [StaticConstructorOnStartup]
    public class Building_Chamber :
        Building_CryptosleepCasket,
        IThingHolderWithDrawnPawn
    {
        #region Constants

        private const int TicksPerDay = 60000;

        private const float EarlyEjectionDissociationChance = 0.2f;

        #endregion

        #region Fields and properties

        private Graphic chamberTopGraphic;

        /// <summary>
        /// Remaining treatment ticks, or -1 when no treatment is active.
        /// </summary>
        public int ticksToFinish = -1;

        /// <summary>
        /// Indicates whether the current occupant's treatment completed.
        /// </summary>
        public bool conversionReady;

        // Historical public fields retained for binary compatibility.
        // SettingsRecord_Chamber is the authoritative settings source.

        public static int daysToFinish =
            SettingsRecord_Chamber.DefaultDaysToFinish;

        public static float brainDamageChance =
            SettingsRecord_Chamber.DefaultBrainDamageChance;

        /// <summary>
        /// Gets the pawn currently contained within the chamber.
        /// </summary>
        public Pawn Occupant => ContainedThing as Pawn;

        /// <summary>
        /// Indicates whether releasing the current occupant would
        /// interrupt an unfinished treatment.
        /// </summary>
        public bool TreatmentInProgress =>
            Occupant is Pawn pawn &&
            !pawn.Dead &&
            !conversionReady;

        /// <summary>
        /// Gets the extension containing chamber-specific configuration.
        /// </summary>
        private ChamberModExtension ChamberExtension =>
            def.GetModExtension<ChamberModExtension>();

        /// <inheritdoc/>
        public float HeldPawnDrawPos_Y => DrawPos.y + 1f;

        /// <inheritdoc/>
        public float HeldPawnBodyAngle => Rotation.AsAngle;

        /// <inheritdoc/>
        public PawnPosture HeldPawnPosture => PawnPosture.Standing;

        #endregion

        #region Occupant eligibility

        /// <summary>
        /// Determines whether a pawn is eligible for indoctrination.
        /// </summary>
        /// <param name="pawn">The prospective occupant.</param>
        /// <returns>
        /// True when the pawn is a living, eligible, non-recruitable
        /// prisoner of the player colony.
        /// </returns>
        public static bool IsEligibleForTreatment(Pawn pawn)
        {
            return pawn != null &&
                !pawn.Destroyed &&
                !pawn.Dead &&
                !pawn.IsColonyMech &&
                !pawn.IsSubhuman &&
                !pawn.IsQuestLodger() &&
                pawn.RaceProps.IsFlesh &&
                !pawn.RaceProps.IsMechanoid &&
                !pawn.RaceProps.IsAnomalyEntity &&
                pawn.guest != null &&
                pawn.IsPrisonerOfColony &&
                !pawn.guest.Recruitable;
        }

        /// <inheritdoc/>
        public override bool Accepts(Thing thing)
        {
            return !Destroyed &&
                Spawned &&
                !HasAnyContents &&
                thing is Pawn pawn &&
                IsEligibleForTreatment(pawn) &&
                base.Accepts(thing);
        }

        /// <inheritdoc/>
        public override bool TryAcceptThing(
            Thing thing,
            bool allowSpecialEffects = true)
        {
            if (!Accepts(thing) || thing is not Pawn pawn)
            {
                return false;
            }

            // Vanilla handles the transfer and acceptance sound.
            // Verify containment separately because the vanilla method
            // can report success after an unsuccessful transfer.
            if (!base.TryAcceptThing(thing, allowSpecialEffects) ||
                !innerContainer.Contains(pawn))
            {
                return false;
            }

            BeginTreatment(pawn);

            return true;
        }

        #endregion

        #region Treatment lifecycle

        /// <inheritdoc/>
        public override void SpawnSetup(
            Map map,
            bool respawningAfterLoad)
        {
            base.SpawnSetup(map, respawningAfterLoad);

            if (!HasAnyContents)
            {
                ResetTreatment();
            }
            else if (conversionReady)
            {
                ticksToFinish = 0;
            }
        }

        /// <summary>
        /// Calculates and initializes treatment for an admitted pawn.
        /// </summary>
        /// <param name="pawn">The successfully admitted occupant.</param>
        private void BeginTreatment(Pawn pawn)
        {
            SettingsRecord_Chamber.ValidateSettings();

            float resistance = pawn.guest.Resistance;

            float multiplier = resistance switch
            {
                < 5f => 1f,
                < 10f => 1.5f,
                < 15f => 2f,
                _ => 2.5f
            };

            ticksToFinish = (int)(
                SettingsRecord_Chamber.daysToFinish *
                TicksPerDay *
                multiplier);

            conversionReady = false;
        }

        /// <inheritdoc/>
        protected override void Tick()
        {
            base.Tick();

            if (!HasAnyContents)
            {
                ResetTreatment();
                return;
            }

            Pawn pawn = Occupant;

            if (pawn == null ||
                pawn.Destroyed ||
                pawn.Dead ||
                pawn.guest == null)
            {
                return;
            }

            if (conversionReady)
            {
                return;
            }

            // Do not complete treatment for an occupant that is no
            // longer a valid prisoner of the player colony.
            if (!pawn.IsPrisonerOfColony || pawn.IsSubhuman)
            {
                return;
            }

            // Recover invalid or uninitialized timers from older saves.
            // Preserve all valid, non-negative saved treatment timers.
            if (ticksToFinish < 0)
            {
                BeginTreatment(pawn);
            }

            if (ticksToFinish > 0)
            {
                ticksToFinish--;
            }

            if (ticksToFinish == 0)
            {
                CompleteTreatment(pawn);
            }
        }

        /// <summary>
        /// Completes the current treatment and applies its effects once.
        /// </summary>
        /// <param name="pawn">The current chamber occupant.</param>
        private void CompleteTreatment(Pawn pawn)
        {
            if (conversionReady ||
                pawn == null ||
                pawn.Dead ||
                pawn.Destroyed ||
                pawn.guest == null ||
                !innerContainer.Contains(pawn) ||
                !pawn.IsPrisonerOfColony ||
                pawn.IsSubhuman)
            {
                return;
            }

            // Record completion before applying effects to prevent
            // duplicate completion on subsequent ticks or save reloads.
            ticksToFinish = 0;
            conversionReady = true;

            pawn.guest.Recruitable = true;
            pawn.guest.resistance = 0f;

            Messages.Message(
                "IndoctrinationChamber_TreatmentCompleted"
                .Translate(pawn.LabelShortCap),
                new LookTargets(pawn),
                MessageTypeDefOf.NeutralEvent);

            SettingsRecord_Chamber.ValidateSettings();

            if (Rand.Chance(
                SettingsRecord_Chamber.brainDamageChance))
            {
                ApplyBrainDamage(pawn);
            }
        }

        /// <summary>
        /// Applies the configured permanent brain injury, if possible.
        /// </summary>
        /// <param name="pawn">The treated occupant.</param>
        private void ApplyBrainDamage(Pawn pawn)
        {
            ChamberModExtension extension = ChamberExtension;

            BodyPartRecord brain =
                pawn.health?.hediffSet?.GetBrain();

            if (brain == null ||
                extension == null ||
                DefOfs.IndoctrinationChamber_BrainDamage == null ||
                extension.brainDamageSeverity <= 0f)
            {
                return;
            }

            Hediff injury = HediffMaker.MakeHediff(
                DefOfs.IndoctrinationChamber_BrainDamage,
                pawn,
                brain);

            if (injury == null)
            {
                return;
            }

            injury.Severity = extension.brainDamageSeverity;

            HediffComp_GetsPermanent permanentComp =
                injury.TryGetComp<HediffComp_GetsPermanent>();

            if (permanentComp != null)
            {
                permanentComp.IsPermanent = true;
            }

            pawn.health.AddHediff(injury, brain);

            Messages.Message(
                "IndoctrinationChamber_TreatmentBrainDamage"
                .Translate(pawn.LabelShortCap),
                new LookTargets(pawn),
                MessageTypeDefOf.NegativeEvent);
        }

        /// <summary>
        /// Clears treatment state after the chamber becomes empty.
        /// </summary>
        private void ResetTreatment()
        {
            ticksToFinish = -1;
            conversionReady = false;
        }

        #endregion

        #region Occupant release

        /// <inheritdoc/>
        public override void Open()
        {
            // Vanilla Open invokes our virtual EjectContents method.
            base.Open();

            if (!HasAnyContents)
            {
                ResetTreatment();
            }
        }

        /// <inheritdoc/>
        public override void EjectContents()
        {
            if (!HasAnyContents)
            {
                ResetTreatment();
                return;
            }

            if (Destroyed || !Spawned || Map == null)
            {
                return;
            }

            bool interrupted = !conversionReady;

            // Snapshot occupants because the base method modifies
            // innerContainer while releasing its contents.
            List<Pawn> previousOccupants = innerContainer
                .OfType<Pawn>()
                .ToList();

            // Vanilla applies cryptosleep sickness, slime, sound,
            // and attempts to release the contained things.
            base.EjectContents();

            if (interrupted)
            {
                foreach (Pawn pawn in previousOccupants)
                {
                    if (innerContainer.Contains(pawn) ||
                        pawn.Destroyed ||
                        pawn.Dead ||
                        !pawn.RaceProps.IsFlesh ||
                        pawn.health == null ||
                        DefOfs.GW_PersonaDisso == null)
                    {
                        continue;
                    }

                    // Roll only after actual premature release.
                    if (Rand.Chance(
                        EarlyEjectionDissociationChance))
                    {
                        pawn.health.AddHediff(
                            DefOfs.GW_PersonaDisso);
                    }
                }
            }

            // A failed drop must not erase the active treatment.
            if (!HasAnyContents)
            {
                ResetTreatment();
            }
        }

        #endregion

        #region Serialization

        /// <inheritdoc/>
        public override void ExposeData()
        {
            base.ExposeData();

            Scribe_Values.Look(
                ref ticksToFinish,
                "ticksToFinish",
                -1);

            Scribe_Values.Look(
                ref conversionReady,
                "conversionReady",
                false);
        }

        #endregion

        #region Inspection and rendering

        /// <inheritdoc/>
        public override string GetInspectString()
        {
            string baseInspection = base.GetInspectString();

            string treatmentInspection;

            if (!HasAnyContents)
            {
                treatmentInspection =
                    "IndoctrinationChamber_Empty".Translate();
            }
            else if (conversionReady)
            {
                treatmentInspection =
                    "IndoctrinationChamber_Finished".Translate();
            }
            else if (Occupant == null ||
                     Occupant.Dead ||
                     Occupant.guest == null ||
                     !Occupant.IsPrisonerOfColony ||
                     Occupant.IsSubhuman)
            {
                treatmentInspection =
                    "IndoctrinationChamber_TreatmentUnavailable".Translate();
            }
            else
            {
                float remainingDays =
                    Math.Max(0, ticksToFinish).TicksToDays();

                treatmentInspection =
                    "IndoctrinationChamber_ProgressDays"
                    .Translate(remainingDays.ToString("F3"));
            }

            if (string.IsNullOrEmpty(baseInspection))
            {
                return treatmentInspection;
            }

            return baseInspection + "\n" + treatmentInspection;
        }

        /// <inheritdoc/>
        protected override void DrawAt(
            Vector3 drawLoc,
            bool flip = false)
        {
            base.DrawAt(drawLoc, flip);

            chamberTopGraphic ??=
                ChamberExtension?.chamberTopGraphic?.Graphic;

            if (chamberTopGraphic != null)
            {
                // Preserve the established chamber artwork offsets.
                Vector3 topPosition =
                    Position.ToVector3ShiftedWithAltitude(
                        AltitudeLayer.BuildingOnTop);

                topPosition += new Vector3(0f, 2f, 0.5f);

                chamberTopGraphic.Draw(
                    topPosition,
                    Rot4.North,
                    this);
            }

            Pawn pawn = Occupant;

            if (pawn != null &&
                !pawn.Destroyed &&
                !pawn.Dead)
            {
                Vector3 pawnPosition =
                    Position.ToVector3ShiftedWithAltitude(
                        AltitudeLayer.BuildingBelowTop);

                pawnPosition += new Vector3(0f, 2f, -0.15f);

                // Render south-facing without changing the pawn's
                // actual rotation during rendering.
                pawn.Drawer.renderer.RenderPawnAt(
                    pawnPosition,
                    Rot4.South,
                    neverAimWeapon: true);
            }
        }

        #endregion

        #region Player interaction

        /// <inheritdoc/>
        public override IEnumerable<FloatMenuOption> GetFloatMenuOptions(
            Pawn myPawn)
        {
            // The chamber intentionally does not offer the vanilla
            // self-entry cryptosleep action.
            if (myPawn == null)
            {
                yield break;
            }

            if (myPawn.IsQuestLodger())
            {
                yield return new FloatMenuOption(
                    "CannotUseReason".Translate(
                        "CryptosleepCasketGuestsNotAllowed".Translate()),
                    null);

                yield break;
            }

            if (HasAnyContents)
            {
                yield break;
            }

            if (!myPawn.CanReach(
                this,
                PathEndMode.InteractionCell,
                Danger.Deadly))
            {
                yield return new FloatMenuOption(
                    "CannotUseNoPath".Translate(),
                    null);
            }
        }

        /// <inheritdoc/>
        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (Gizmo gizmo in base.GetGizmos())
            {
                if (gizmo is Command_Action command)
                {
                    // Replace only the inherited cryptosleep
                    // ejection command.
                    if (command.defaultLabel ==
                        "CommandPodEject".Translate())
                    {
                        continue;
                    }

                    // Preserve the vanilla development open command,
                    // but warn only when treatment is unfinished.
                    if (command.defaultLabel == "DEV: Open")
                    {
                        Action originalAction = command.action;

                        command.action = () =>
                        {
                            if (TreatmentInProgress)
                            {
                                Messages.Message(
                                    "IndoctrinationChamber_EarlyEjectionWarning".Translate(),
                                    MessageTypeDefOf.CautionInput,
                                    historical: false);
                            }

                            originalAction?.Invoke();
                        };
                    }
                }

                yield return gizmo;
            }

            if (Faction == Faction.OfPlayer &&
                HasAnyContents &&
                def.building.isPlayerEjectable)
            {
                yield return new Command_Action
                {
                    action = RequestEjection,

                    defaultLabel = "IndoctrinationChamber_EjectOccupant".Translate(),

                    defaultDesc = TreatmentInProgress
                        ? "IndoctrinationChamber_EjectOccupantEarlyDesc".Translate()
                        : "IndoctrinationChamber_EjectOccupantDesc".Translate(),

                    hotKey = KeyBindingDefOf.Misc8,

                    icon = ContentFinder<Texture2D>.Get(
                        "UI/Commands/PodEject")
                };
            }

            if (DebugSettings.godMode &&
                TreatmentInProgress)
            {
                yield return new Command_Action
                {
                    defaultLabel = "IndoctrinationChamber_DevFinish".Translate(),

                    defaultDesc =
                        "IndoctrinationChamber_DevFinishDesc".Translate(),

                    action = () =>
                    {
                        CompleteTreatment(Occupant);
                    },

                    icon = ContentFinder<Texture2D>.Get(
                        "UI/Buttons/DevRoot",
                        false)
                };
            }
        }

        /// <summary>
        /// Requests occupant release, confirming premature ejection.
        /// </summary>
        private void RequestEjection()
        {
            if (!HasAnyContents)
            {
                return;
            }

            if (!TreatmentInProgress)
            {
                EjectContents();
                return;
            }

            // Retain the expected occupant so an outdated dialog cannot
            // accidentally release a newly admitted prisoner.
            Pawn expectedOccupant = Occupant;

            Find.WindowStack.Add(
                Dialog_MessageBox.CreateConfirmation(
                    "IndoctrinationChamber_EarlyEjectionWarning".Translate(),
                    () =>
                    {
                        if (Occupant == expectedOccupant &&
                            !Destroyed &&
                            Spawned)
                        {
                            EjectContents();
                        }
                    }));
        }

        #endregion

        #region Chamber selection

        /// <summary>
        /// Finds a reachable, available indoctrination chamber.
        /// </summary>
        /// <param name="p">The prospective occupant.</param>
        /// <param name="traveler">The pawn carrying the occupant.</param>
        /// <param name="ignoreOtherReservations">
        /// Whether reservations held by other pawns may be ignored.
        /// </param>
        /// <returns>
        /// An available chamber, or null when none can be reached.
        /// </returns>
        public static Building_CryptosleepCasket FindChamberFor(
            Pawn p,
            Pawn traveler,
            bool ignoreOtherReservations = false)
        {
            if (!IsEligibleForTreatment(p) ||
                traveler == null ||
                traveler.Destroyed ||
                traveler.Dead ||
                p.MapHeld == null ||
                traveler.MapHeld != p.MapHeld)
            {
                return null;
            }

            bool queuing =
                KeyBindingDefOf.QueueOrder.IsDownEvent;

            Building_Chamber closest = null;
            float closestDistanceSquared = float.MaxValue;

            foreach (ThingDef chamberDef in
                DefDatabase<ThingDef>.AllDefsListForReading)
            {
                if (chamberDef.thingClass == null ||
                    !typeof(Building_Chamber).IsAssignableFrom(
                        chamberDef.thingClass) ||
                    chamberDef.GetModExtension<ChamberModExtension>() == null)
                {
                    continue;
                }

                Thing candidate = GenClosest.ClosestThingReachable(
                    p.PositionHeld,
                    p.MapHeld,
                    ThingRequest.ForDef(chamberDef),
                    PathEndMode.InteractionCell,
                    TraverseParms.For(traveler),
                    9999f,
                    thing =>
                        thing is Building_Chamber chamber &&
                        chamber.Faction == Faction.OfPlayer &&
                        !chamber.IsForbidden(traveler) &&
                        chamber.Accepts(p) &&
                        (!queuing || !traveler.HasReserved(chamber)) &&
                        traveler.CanReserve(
                            chamber,
                            1,
                            -1,
                            null,
                            ignoreOtherReservations));

                if (candidate is not Building_Chamber available)
                {
                    continue;
                }

                float distanceSquared =
                    (available.Position - p.PositionHeld)
                    .LengthHorizontalSquared;

                if (distanceSquared < closestDistanceSquared)
                {
                    closest = available;
                    closestDistanceSquared = distanceSquared;
                }
            }

            return closest;
        }

        #endregion
    }
}
