using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace Vehicles_of_Grimworld
{
    /// <summary>
    /// Represents a manually operated garage door that transitions
    /// between open and closed building definitions.
    /// </summary>
    /// <remarks>
    /// The original building replacement system, animation duration,
    /// designation identifiers, and serialization keys are preserved
    /// for compatibility with existing GrimWorld content and saved games.
    /// </remarks>
    public class GarageDoor : Building
    {
        #region Constants

        /// <summary>
        /// The number of game ticks required to open or close the door.
        /// </summary>
        private const float OpenSpeed = 100f;

        private const float OpenOpacity = 0.6f;
        private const float ClosedOpacity = 1f;

        #endregion

        #region Fields

        /// <summary>
        /// The current operational state of the garage door.
        /// </summary>
        protected DoorState _doorState;

        private int _transitionEnd;
        private bool _transitionRequested;

        #endregion

        #region Properties

        /// <summary>
        /// Contains the currently registered garage door instances.
        /// </summary>
        /// <remarks>
        /// Work givers use this collection to discover garage doors
        /// that require manual operation.
        /// </remarks>
        public static List<GarageDoor> GarageDoors { get; set; }
            = new List<GarageDoor>();

        /// <summary>
        /// Gets or sets the cached power component, if present.
        /// </summary>
        public CompPowerTrader CompPower { get; set; }

        /// <inheritdoc />
        public override Color DrawColor
        {
            get
            {
                Color drawColor = base.DrawColor;

                switch (_doorState)
                {
                    case DoorState.Open:
                        drawColor.a = OpenOpacity;
                        break;

                    case DoorState.Opening:
                        drawColor.a = CalculateProgress().Map(
                            0f,
                            1f,
                            OpenOpacity,
                            ClosedOpacity);
                        break;

                    case DoorState.Closing:
                        drawColor.a = CalculateProgress().Map(
                            0f,
                            1f,
                            ClosedOpacity,
                            OpenOpacity);
                        break;
                }

                return drawColor;
            }

            set
            {
                // Use the standard ThingWithComps coloring mechanism.
                this.SetColor(value);
            }
        }

        #endregion

        #region Building Lifecycle

        /// <inheritdoc />
        public override void SpawnSetup(
            Map map,
            bool respawningAfterLoad)
        {
            base.SpawnSetup(map, respawningAfterLoad);

            // Prevent duplicate entries if the building is registered
            // more than once during its lifecycle.
            if (!GarageDoors.Contains(this))
            {
                GarageDoors.Add(this);
            }

            CompPower = GetComp<CompPowerTrader>();
        }

        /// <inheritdoc />
        public override void DeSpawn(
            DestroyMode mode = DestroyMode.Vanish)
        {
            base.DeSpawn(mode);

            GarageDoors.Remove(this);
        }

        /// <inheritdoc />
        public override void ExposeData()
        {
            base.ExposeData();

            // Preserve the original serialization identifiers and
            // default values for compatibility with existing saves.
            Scribe_Values.Look(
                ref _doorState,
                "doorState",
                DoorState.Closed);

            Scribe_Values.Look(
                ref _transitionEnd,
                "transitionEnd",
                0);

            Scribe_Values.Look(
                ref _transitionRequested,
                "transitionRequested",
                false);
        }

        #endregion

        #region Door Operations

        /// <summary>
        /// Starts the opening transition and removes the corresponding
        /// manual operation designation.
        /// </summary>
        public void StartOpening()
        {
            if (!Spawned || _doorState != DoorState.Closed)
            {
                return;
            }

            _transitionRequested = false;

            Map.designationManager.DesignationOn(
                this,
                VehiclesOfGrimworldDefOf.GW_OpenGarageDoorRequest)
                ?.Delete();

            _transitionEnd =
                Find.TickManager.TicksGame + (int)OpenSpeed;

            _doorState = DoorState.Opening;
        }

        /// <summary>
        /// Starts the closing transition and removes the corresponding
        /// manual operation designation.
        /// </summary>
        public void StartClosing()
        {
            if (!Spawned || _doorState != DoorState.Open)
            {
                return;
            }

            _transitionRequested = false;

            Map.designationManager.DesignationOn(
                this,
                VehiclesOfGrimworldDefOf.GW_CloseGarageDoorRequest)
                ?.Delete();

            _transitionEnd =
                Find.TickManager.TicksGame + (int)OpenSpeed;

            _doorState = DoorState.Closing;
        }

        /// <inheritdoc />
        protected override void Tick()
        {
            base.Tick();

            if (!Spawned)
            {
                return;
            }

            switch (_doorState)
            {
                case DoorState.Opening:

                    if (Find.TickManager.TicksGame >= _transitionEnd)
                    {
                        Open();
                    }

                    break;

                case DoorState.Closing:

                    if (Find.TickManager.TicksGame >= _transitionEnd)
                    {
                        Close();
                    }

                    break;
            }
        }

        /// <summary>
        /// Calculates the remaining proportion of the current
        /// opening or closing transition.
        /// </summary>
        /// <returns>
        /// A value between zero and one, where one represents
        /// the beginning of the transition.
        /// </returns>
        private float CalculateProgress()
        {
            return Mathf.Clamp01(
                (_transitionEnd - Find.TickManager.TicksGame)
                / OpenSpeed);
        }

        #endregion

        #region Rendering

        /// <inheritdoc />
        protected override void DrawAt(
            Vector3 drawLoc,
            bool flip = false)
        {
            if (!ComponentsPreventDrawing())
            {
                DrawGarageDoor(drawLoc, flip);
            }

            // Preserve both component rendering hooks used by
            // the RimWorld 1.7 ThingWithComps implementation.
            Comps_DrawAt(drawLoc, flip);
            Comps_PostDraw();
        }

        /// <summary>
        /// Determines whether any attached component prevents
        /// the garage door's parent graphic from being rendered.
        /// </summary>
        /// <returns>
        /// True if an attached component suppresses parent rendering;
        /// otherwise, false.
        /// </returns>
        /// <remarks>
        /// Reproduces the behavior of RimWorld 1.7's private
        /// ThingWithComps.CompsPreventDrawing method using the
        /// publicly accessible component collection.
        /// </remarks>
        private bool ComponentsPreventDrawing()
        {
            List<ThingComp> components = AllComps;

            if (components == null)
            {
                return false;
            }

            for (int i = 0; i < components.Count; i++)
            {
                if (components[i].DontDrawParent())
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Draws the garage door mesh and its associated shadow
        /// at the position corresponding to its current state.
        /// </summary>
        /// <param name="drawLoc">
        /// The requested drawing position.
        /// </param>
        /// <param name="flip">
        /// Whether the drawing mesh should be flipped.
        /// </param>
        private void DrawGarageDoor(
            Vector3 drawLoc,
            bool flip)
        {
            float displacement = _doorState switch
            {
                DoorState.Open => 1f,

                DoorState.Opening =>
                    1f - CalculateProgress(),

                DoorState.Closing =>
                    CalculateProgress(),

                _ => 0f
            };

            Vector2 drawSize = new Vector2(
                def.size.x,
                def.size.z);

            // Preserve the original rotation-dependent direction
            // of the garage door animation.
            if (Rotation == Rot4.North)
            {
                drawLoc.z -= displacement;
            }
            else if (Rotation == Rot4.South)
            {
                drawLoc.z += displacement;
            }
            else if (Rotation == Rot4.East)
            {
                drawLoc.x -= displacement;
            }
            else if (Rotation == Rot4.West)
            {
                drawLoc.x += displacement;
            }

            // Construct a correctly sized mesh without changing
            // the shared Graphic or ThingDef drawing dimensions.
            Mesh mesh = MeshPool.GridPlane(drawSize, flip);

            Graphic graphic =
                def.graphicData.GraphicColoredFor(this);

            Graphics.DrawMesh(
                mesh,
                drawLoc,
                Rotation.AsQuat,
                graphic.MatAt(Rotation),
                0);

            Graphic_Shadow shadowGraphic = Graphic.ShadowGraphic;

            shadowGraphic?.DrawWorker(
                drawLoc,
                Rotation,
                def,
                this,
                0f);
        }

        #endregion

        #region Gizmos

        /// <inheritdoc />
        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (Gizmo gizmo in base.GetGizmos())
            {
                yield return gizmo;
            }

            foreach (Gizmo gizmo in GetGarageDoorGizmos())
            {
                yield return gizmo;
            }
        }

        /// <summary>
        /// Provides the operation gizmos appropriate for the current
        /// state of a manually operated garage door.
        /// </summary>
        /// <returns>
        /// The available garage door operation commands.
        /// </returns>
        protected virtual IEnumerable<Gizmo> GetGarageDoorGizmos()
        {
            if (_transitionRequested)
            {
                yield return new Command_Action
                {
                    defaultLabel = "Cancel".Translate(),

                    icon = ContentFinder<Texture2D>.Get(
                        "UI/Designators/Cancel"),

                    action = Cancel
                };

                yield break;
            }

            switch (_doorState)
            {
                case DoorState.Closed:

                    yield return new Command_Action
                    {
                        defaultLabel = "GW_Open".Translate(),

                        defaultDesc =
                            "GW_OpenDescription".Translate(),

                        icon = ContentFinder<Texture2D>.Get(
                            "Things/Building/GarageDoors/" +
                            "GW_GarageDoor_Open"),

                        action = RequestOpen
                    };

                    break;

                case DoorState.Open:

                    yield return new Command_Action
                    {
                        defaultLabel = "GW_Close".Translate(),

                        defaultDesc =
                            "GW_CloseDescription".Translate(),

                        icon = ContentFinder<Texture2D>.Get(
                            "Things/Building/GarageDoors/" +
                            "GW_GarageDoor_Close"),

                        action = RequestClose
                    };

                    break;
            }
        }

        #endregion

        #region Building Replacement

        /// <summary>
        /// Replaces the current garage door with its corresponding
        /// open or closed building instance.
        /// </summary>
        /// <param name="replacementGarage">
        /// The initialized replacement garage door.
        /// </param>
        protected virtual void SpawnGarage(
            GarageDoor replacementGarage)
        {
            if (!Spawned || replacementGarage == null)
            {
                return;
            }

            Map map = Map;
            IntVec3 position = Position;
            Rot4 rotation = Rotation;

            // Preserve the original building's persistent properties.
            replacementGarage.HitPoints = HitPoints;

            replacementGarage.SetFaction(Faction);

            replacementGarage.ChangePaint(PaintColorDef);

            bool wasSelected = Find.Selector.IsSelected(this);

            // Both ThingDefs use different passability settings.
            // Replacing the building allows RimWorld to update its
            // normal pathfinding and building registration systems.
            Destroy(DestroyMode.Vanish);

            Thing spawnedGarage = GenSpawn.Spawn(
                replacementGarage,
                position,
                map,
                rotation,
                WipeMode.Vanish);

            if (spawnedGarage == null || !spawnedGarage.Spawned)
            {
                Log.Error(
                    "[GrimWorld] Failed to spawn replacement " +
                    $"garage door {replacementGarage.def.defName}.");

                return;
            }

            if (wasSelected)
            {
                Find.Selector.Select(
                    replacementGarage,
                    playSound: true,
                    forceDesignatorDeselect: true);
            }
        }

        /// <summary>
        /// Completes the opening transition by replacing the closed
        /// garage door with its open building definition.
        /// </summary>
        private void Open()
        {
            ReplaceGarageDoor(
                "Closed",
                "Open",
                DoorState.Open,
                DoorState.Closed);
        }

        /// <summary>
        /// Completes the closing transition by replacing the open
        /// garage door with its closed building definition.
        /// </summary>
        private void Close()
        {
            ReplaceGarageDoor(
                "Open",
                "Closed",
                DoorState.Closed,
                DoorState.Open);
        }

        /// <summary>
        /// Validates and creates the replacement building required
        /// to complete a garage door transition.
        /// </summary>
        /// <param name="sourceSuffix">
        /// The suffix identifying the current building definition.
        /// </param>
        /// <param name="targetSuffix">
        /// The suffix identifying the replacement building definition.
        /// </param>
        /// <param name="targetState">
        /// The state assigned to the replacement building.
        /// </param>
        /// <param name="fallbackState">
        /// The stable state restored if validation fails before
        /// the original building is destroyed.
        /// </param>
        private void ReplaceGarageDoor(
            string sourceSuffix,
            string targetSuffix,
            DoorState targetState,
            DoorState fallbackState)
        {
            if (!Spawned)
            {
                return;
            }

            string currentDefName = def.defName;

            // Validate the expected naming convention before
            // attempting to resolve the replacement definition.
            if (!currentDefName.EndsWith(
                sourceSuffix,
                System.StringComparison.Ordinal))
            {
                AbortTransition(
                    fallbackState,
                    $"Unexpected garage door definition: " +
                    currentDefName);

                return;
            }

            string replacementDefName =
                currentDefName.Substring(
                    0,
                    currentDefName.Length - sourceSuffix.Length)
                + targetSuffix;

            ThingDef replacementDef =
                DefDatabase<ThingDef>.GetNamedSilentFail(
                    replacementDefName);

            if (replacementDef == null)
            {
                AbortTransition(
                    fallbackState,
                    $"Missing replacement definition: " +
                    replacementDefName);

                return;
            }

            if (replacementDef.thingClass == null ||
                !typeof(GarageDoor).IsAssignableFrom(
                    replacementDef.thingClass))
            {
                AbortTransition(
                    fallbackState,
                    $"Invalid replacement garage door class: " +
                    replacementDefName);

                return;
            }

            // Open and closed variants must occupy the same footprint.
            // Refuse to replace the building if their dimensions differ.
            if (replacementDef.size.x != def.size.x ||
                replacementDef.size.z != def.size.z)
            {
                AbortTransition(
                    fallbackState,
                    $"Replacement footprint does not match: " +
                    replacementDefName);

                return;
            }

            CellRect replacementRect = GenAdj.OccupiedRect(
                Position,
                Rotation,
                replacementDef.Size);

            if (!Position.InBounds(Map) ||
                !replacementRect.InBounds(Map))
            {
                AbortTransition(
                    fallbackState,
                    $"Replacement footprint is outside the map: " +
                    replacementDefName);

                return;
            }

            GarageDoor replacementGarage;

            try
            {
                replacementGarage = ThingMaker.MakeThing(
                    replacementDef,
                    Stuff) as GarageDoor;
            }
            catch (System.Exception exception)
            {
                AbortTransition(
                    fallbackState,
                    $"Could not create {replacementDefName}: " +
                    exception);

                return;
            }

            if (replacementGarage == null)
            {
                AbortTransition(
                    fallbackState,
                    $"Replacement is not a garage door: " +
                    replacementDefName);

                return;
            }

            replacementGarage._doorState = targetState;

            SpawnGarage(replacementGarage);
        }

        /// <summary>
        /// Returns the original garage door to its previous stable
        /// state after a failed replacement validation.
        /// </summary>
        /// <param name="fallbackState">
        /// The state to restore.
        /// </param>
        /// <param name="reason">
        /// The reason the replacement was rejected.
        /// </param>
        private void AbortTransition(
            DoorState fallbackState,
            string reason)
        {
            _doorState = fallbackState;
            _transitionEnd = 0;
            _transitionRequested = false;

            Log.Error(
                $"[GrimWorld] Garage door transition aborted " +
                $"for {def.defName}: {reason}");
        }

        #endregion

        #region Manual Operation Requests

        /// <summary>
        /// Cancels the pending manual garage door operation.
        /// </summary>
        private void Cancel()
        {
            _transitionRequested = false;

            if (!Spawned)
            {
                return;
            }

            Map.designationManager.TryRemoveDesignationOn(
                this,
                VehiclesOfGrimworldDefOf.GW_OpenGarageDoorRequest);

            Map.designationManager.TryRemoveDesignationOn(
                this,
                VehiclesOfGrimworldDefOf.GW_CloseGarageDoorRequest);
        }

        /// <summary>
        /// Requests that a pawn manually open the garage door.
        /// </summary>
        private void RequestOpen()
        {
            if (!Spawned ||
                _doorState != DoorState.Closed ||
                _transitionRequested)
            {
                return;
            }

            _transitionRequested = true;

            DesignationDef designationDef =
                VehiclesOfGrimworldDefOf.GW_OpenGarageDoorRequest;

            if (Map.designationManager.DesignationOn(
                this,
                designationDef) == null)
            {
                Map.designationManager.AddDesignation(
                    new Designation(this, designationDef));
            }
        }

        /// <summary>
        /// Requests that a pawn manually close the garage door.
        /// </summary>
        private void RequestClose()
        {
            if (!Spawned ||
                _doorState != DoorState.Open ||
                _transitionRequested)
            {
                return;
            }

            _transitionRequested = true;

            DesignationDef designationDef =
                VehiclesOfGrimworldDefOf.GW_CloseGarageDoorRequest;

            if (Map.designationManager.DesignationOn(
                this,
                designationDef) == null)
            {
                Map.designationManager.AddDesignation(
                    new Designation(this, designationDef));
            }
        }

        #endregion
    }
}