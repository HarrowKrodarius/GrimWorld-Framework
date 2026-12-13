using RimWorld.Planet;
using System.Collections.Generic;
using System.Linq;
using Verse;

namespace GW_Frame
{
    /// <summary>
    /// Tracks completed extra study requirements for research projects across the world save.
    /// </summary>
    public class WorldComponent_StudyManager : WorldComponent
    {
        /// <summary>Creates a study manager and caches research projects that define extra prerequisites.</summary>
        /// <param name="world">The world instance that owns this component.</param>
        public WorldComponent_StudyManager(World world) : base(world)
        {
            ResearchProjects = DefDatabase<ResearchProjectDef>.AllDefs.Where(p => p.GetModExtension<DefModExtension_ExtraPrerequisiteActions>() != null);
        }

        /// <summary>Gets research projects that have an extra study requirement definition.</summary>
        public IEnumerable<ResearchProjectDef> ResearchProjects { get; }

        /// <summary>Marks one extra prerequisite object as completed for a research project.</summary>
        /// <param name="project">The research project being tracked.</param>
        /// <param name="itemCompleted">The study object that was completed.</param>
        public void AddCompletedRequirement(ResearchProjectDef project, ThingDef itemCompleted)
        {
            if (!_extraRequisitesTracker.ContainsKey(project))
                _extraRequisitesTracker.Add(project, new ScribeDictionary<ThingDef, bool>(LookMode.Def, LookMode.Value));

            var projectRequisites = _extraRequisitesTracker[project];
            if (!projectRequisites.ContainsKey(itemCompleted))
            {
                projectRequisites.Add(itemCompleted, true);
                return;
            }

            projectRequisites[itemCompleted] = true;
        }

        /// <summary>Marks every extra prerequisite of a project as completed.</summary>
        /// <param name="project">The research project to complete.</param>
        public void CompleteAllRequirements(ResearchProjectDef project)
        {
            var extraReqExtension = project.GetModExtension<DefModExtension_ExtraPrerequisiteActions>();

            foreach (var req in extraReqExtension.ItemStudyRequirements)
            {
                AddCompletedRequirement(project, req.StudyObject);
            }
        }

        /// <summary>Determines whether every extra prerequisite has been completed.</summary>
        /// <param name="project">The research project to inspect.</param>
        /// <returns><see langword="true"/> when all extra prerequisites are complete; otherwise, <see langword="false"/>.</returns>
        public bool CompletedAllRequirements(ResearchProjectDef project)
        {
            var extraReqExtension = project.GetModExtension<DefModExtension_ExtraPrerequisiteActions>();
            if (!_extraRequisitesTracker.ContainsKey(project))
                return false;
            var tracked = _extraRequisitesTracker[project];
            var completed = true;
            foreach (var req in extraReqExtension.ItemStudyRequirements)
            {
                if (tracked.TryGetValue(req.StudyObject, out bool foundResult))
                    completed &= foundResult;
                else return false;
            }
            return completed;
        }

        /// <summary>Determines whether one extra prerequisite has been completed.</summary>
        /// <param name="project">The research project to inspect.</param>
        /// <param name="itemCompleted">The completed study object.</param>
        /// <returns><see langword="true"/> if the study object is tracked as complete; otherwise, <see langword="false"/>.</returns>
        public bool CompletedRequirement(ResearchProjectDef project, ThingDef itemCompleted)
        {
            if (_extraRequisitesTracker.TryGetValue(project, out ScribeDictionary<ThingDef, bool> projectTracker))
                if (projectTracker.TryGetValue(itemCompleted, out bool foundResult))
                    return foundResult;
            return false;
        }

        /// <summary>Stores completed-state dictionaries keyed by research project.</summary>
        public Dictionary<ResearchProjectDef, ScribeDictionary<ThingDef, bool>> _extraRequisitesTracker = new Dictionary<ResearchProjectDef, ScribeDictionary<ThingDef, bool>>();

        /// <inheritdoc/>
        public override void ExposeData()
        {
            Scribe_Collections.Look(ref _extraRequisitesTracker, "ExtraRequisitesTracker", LookMode.Def, LookMode.Deep);
            base.ExposeData();
        }
    }
}