# GrimWorld 40,000 - Unofficial Continuation Roadmap

![GrimWorld Framework - Unofficial Continuation](About/Preview.png)

![RimWorld](https://img.shields.io/badge/RimWorld-1.7-orange)
![Status](https://img.shields.io/badge/Status-Active_Development-green)
![Continuation](https://img.shields.io/badge/Continuation-Unofficial-yellow)

## Project Vision

The goal of this project is not simply to update GrimWorld to RimWorld 1.7, but to establish a long-term, independently maintained continuation of the GrimWorld collection.

The project aims to preserve the original developers' work, restore existing functionality, improve maintainability, support future RimWorld versions and gradually introduce new gameplay opportunities.

The initial development priority is restoring the existing released collection before introducing major new gameplay systems or faction expansions.

**Restore. Release. Modernize. Expand.**

## Roadmap Overview

| Phase | Objective | Status |
| --- | --- | --- |
| 01 | Framework restoration and modernization | Initial restoration completed; final smoke testing passed |
| 02 | Multi-apparel painter | Completed |
| 03 | Existing content module restoration | Next development phase |
| 04 | Steam Workshop release | First major milestone |
| 05 | Base Genetics Framework and racial support | Post-release |
| 06 | Undying Legions restoration | Post-release |
| 07 | Optional Psychic Framework | Concept |
| 08 | Advanced genetics and biological overhauls | Concept |
| 09 | Legacy quest system restoration | Future development |
| 10 | Further faction and gameplay expansions | Long-term |
| Ongoing | Compatibility, palettes, maintenance and future versions | Continuous |

The order of post-release projects may change depending on technical requirements, development capacity and community feedback.

## Phase 01 - Framework Restoration and Modernization

**Status: Initial restoration completed; final smoke testing passed**

The primary objective is to restore the original GrimWorld Framework and establish a maintainable technical foundation for the continuation.

### RimWorld 1.7 Migration

- [x] Inventory original source projects.
- [x] Inventory original distributed assemblies.
- [x] Migrate all 11 available original C# projects to .NET 10.
- [x] Convert legacy project configurations to SDK-style projects.
- [x] Update references to RimWorld 1.7 assemblies.
- [x] Update Harmony references.
- [x] Remove bundled Harmony from the active 1.7 distribution.
- [x] Standardize active assembly output directories.
- [x] Preserve original package ID.
- [x] Preserve historical RimWorld version directories.
- [x] Successfully compile the migrated original projects.
- [x] Reconstruct and compile ExplosiveJump.
- [x] Retain unchanged original legacy assemblies.
- [x] Complete basic Framework smoke testing.
- [ ] Verify the final rebuilt distribution in-game.
- [ ] Complete detailed module-specific regression testing during Phase 03.

### Rendering Modernization

- [x] Investigate broken apparel textures in RimWorld 1.7.
- [x] Analyze the original Unity shader implementation.
- [x] Port three-channel apparel masking to GLSL.
- [x] Implement native Waylith shader support.
- [x] Register shaders through native XML definitions.
- [x] Restore apparel rendering.
- [x] Restore apparel color customization.
- [x] Correct reference body type selection for pattern thumbnails.
- [x] Remove the migrated painter's dependency on legacy Unity shader AssetBundles.
- [x] Complete basic rendering and apparel painting regression testing.
- [ ] Perform detailed module-specific rendering regression testing during Phase 03.

### Apparel Mask Resolution and Maintenance

- [x] Identify inherited mask discovery caching defects.
- [x] Centralize body-type and rotation resolution.
- [x] Correct parameter-specific mask discovery caching.
- [x] Correct clipboard mask selection.
- [x] Protect against empty mask discovery results.
- [x] Preserve shared texture asset ownership.
- [x] Compile updated apparel painter.
- [x] Perform basic armor painting regression testing.
- [x] Merge completed mask resolution fixes into the migration branch and permanent staging.

### Legacy Component Review

- [x] Identify legacy assemblies without available source projects.
- [x] Preserve unchanged original legacy assemblies.
- [x] Reconstruct the ExplosiveJump source project.
- [x] Investigate the original eridanus_quests project.
- [x] Identify inactive parent-faction and Deathwatch quest functionality.
- [x] Preserve migrated legacy quest source code.
- [x] Redirect legacy quest compilation outside the active distribution.
- [x] Successfully compile the inactive quest project independently.
- [x] Remove the inactive quest assembly from the RimWorld 1.7 distribution.
- [x] Verify the active distribution contains 24 assemblies.
- [ ] Verify runtime behavior after excluding the legacy quest assembly.
- [ ] Complete historical assembly directory cleanup.
- [x] Test reconstructed ExplosiveJump functionality during normal gameplay.
- [x] Test saving and loading during explosive jumps.
- [x] Inventory remaining legacy assemblies, classes and static dependencies.
- [ ] Verify their detailed runtime behavior during consuming module migrations.
- [ ] Verify component-specific attribution and redistribution permissions.

### Documentation and Repository Management

- [x] Establish an independent continuation repository.
- [x] Preserve original development history.
- [x] Update mod metadata.
- [x] Update supported version declarations.
- [x] Update preview artwork.
- [x] Add source code documentation and explanatory comments.
- [x] Add README documentation.
- [x] Add LICENSE documentation.
- [x] Add NOTICE documentation.
- [x] Establish a collection-wide development roadmap.
- [x] Establish a centralized [mod compatibility list](COMPATIBILITY.md).
- [x] Establish a centralized [module list](MODULES.md).
- [x] Publish and verify updated previews for nine existing content modules and the Framework on their development or current branches.
- [ ] Complete individual contributor attribution review.
- [ ] Merge completed migration and painter branches into main.
- [x] Establish the permanent staging branch.
- [ ] Establish release versioning conventions.
- [ ] Prepare final release documentation.

### Build Infrastructure and Smoke Testing

- [x] Replace internal DLL references with project references.
- [x] Centralize shared properties in `Source/Directory.Build.props`.
- [x] Create and test `Source/build.sh`.
- [x] Compile all 12 source projects with zero errors.
- [x] Verify identical hashes for all 24 active DLLs across two consecutive builds in the current environment.
- [x] Generate XML documentation for all 11 active source projects.
- [x] Verify original legacy binary integrity.
- [x] Test shield parry, equipped aura mechanics and settings persistence.
- [x] Verify Autoforge placement.
- [ ] Verify final rebuilt distribution in-game.
- [ ] Review remaining licensing and attribution requirements.

Seven unused-member compiler warnings remain documented in [BUILDING.md](BUILDING.md). Detailed assembly findings are in [ASSEMBLIES.md](ASSEMBLIES.md).

### Active Assembly Inventory

| Assembly Category | Count |
| --- | ---: |
| Migrated original source projects actively distributed | 10 |
| Reconstructed components actively distributed | 1 |
| Retained original legacy assemblies | 13 |
| **Total active Framework assemblies** | **24** |
| Inactive migrated original source projects | 1 |

The inactive legacy quest project remains available for future restoration but is not loaded by the current Framework.

## Phase 02 - Multi-Apparel Painter

**Status: Completed; acceptance testing passed and integrated into permanent staging**

The original apparel painter has been retained, with a new interface for customizing multiple equipped apparel items simultaneously.

### Implemented Functionality

- [x] Preserve the original individual apparel painter.
- [x] Add a multi-apparel painting interface.
- [x] Add a live full-pawn preview.
- [x] Add four-direction preview rotation.
- [x] Add dynamically generated individual apparel tabs.
- [x] Add General color customization.
- [x] Add individual apparel color customization.
- [x] Add individual apparel pattern selection.
- [x] Preserve item-specific chapter palette colors.
- [x] Integrate the existing custom palette storage.
- [x] Add palette creation and overwriting.
- [x] Add custom palette deletion with confirmation.
- [x] Add apparel palette preview thumbnails.
- [x] Add Save All and Revert All functionality.
- [x] Preserve pending customization when switching tabs.
- [x] Add reusable thumbnail material caches.
- [x] Add preview and thumbnail resource cleanup.
- [x] Successfully compile the updated implementation.

### Remaining Testing
- [x] Pass overall multi-apparel painter acceptance testing.
- [x] Integrate the multi-apparel painter into the 1.7 migration branch.

The detailed checks below remain available for future regression testing.

- [ ] Verify all palette preview thumbnails.
- [ ] Verify custom palette creation, overwriting and deletion.
- [ ] Verify preview rotation.
- [ ] Verify General and individual apparel customization.
- [ ] Verify pattern selection.
- [ ] Verify Save All and Revert All.
- [ ] Verify unsaved changes are discarded when closing.
- [ ] Verify save and load persistence.
- [ ] Verify original individual painter functionality.
- [ ] Verify repeated opening and closing.
- [ ] Review game logs for rendering errors and exceptions.
- [ ] Complete feature integration into the stable branch.

Additional chapter color palettes and apparel patterns will be developed continuously rather than delaying the initial release.

## Phase 03 - Existing Content Module Restoration

**Status: Planned**

Once the Framework is sufficiently stable, development will focus on restoring the existing released GrimWorld content modules.

Each module will retain its independent identity wherever practical.

The exact migration order will be determined by the original dependencies and technical requirements of each module.

### Module Overview

| Module | Development Status |
| --- | --- |
| Core Imperialis | Pending migration |
| Hammer of the Imperium | Pending migration |
| Regiments of Renown | Pending migration |
| Angels of Death | Pending migration |
| Aspectus Imperialis | Pending migration |
| Masters of Mankind | Pending migration |
| Scattered Sons | Pending migration |
| Talons of the Emperor | Pending migration; Shield Host mask fix completed |
| Dead Men | Pending migration |
| Undying Legions | Separate post-release restoration project |

### Core Imperialis

- [ ] Investigate resilience against third-party wall inheritance conflicts, including the known Vault-Tec research issue.
- [ ] Consolidate the duplicate Framework garage door assemblies after reviewing source availability and permissions.
- [ ] Inspect the garage door DrawColor setter IL and verify behavior.
- [ ] Resolve duplicate garage JobDefs and DesignationDefs between Framework and Core Imperialis.
- [ ] Test manual and automatic garage doors, pawn jobs, power, rendering and save/load.
- [ ] Test Indoctrination Chamber insertion, processing and release.

- [ ] Audit original source code and dependencies.
- [ ] Migrate available C# source projects.
- [ ] Restore existing definitions and gameplay functionality.
- [ ] Verify Framework compatibility.
- [ ] Verify existing Combat Extended compatibility.
- [ ] Complete regression testing.

### Hammer of the Imperium

- [ ] Audit original source code and dependencies.
- [ ] Migrate available C# source projects.
- [ ] Restore existing weapons, equipment and gameplay systems.
- [ ] Verify textures and rendering.
- [ ] Verify existing Combat Extended compatibility.
- [ ] Complete regression testing.

### Regiments of Renown

- [ ] Audit original source code and dependencies.
- [ ] Restore existing regiment content.
- [ ] Restore equipment and apparel functionality.
- [ ] Verify apparel painting and palette compatibility.
- [ ] Verify existing Combat Extended compatibility.
- [ ] Complete regression testing.

### Angels of Death

- [ ] Audit original source code and dependencies.
- [ ] Migrate available C# source projects.
- [ ] Restore existing Astartes content and gameplay systems.
- [ ] Verify armor and equipment functionality.
- [ ] Verify existing chapter palettes and apparel patterns.
- [ ] Verify existing Combat Extended compatibility.
- [ ] Complete regression testing.

The advanced Astartes genetics overhaul and Deathwatch deployment quest restoration are separate post-release projects.

### Aspectus Imperialis

- [ ] Audit original source code and dependencies.
- [ ] Restore existing content and functionality.
- [ ] Verify rendering and equipment compatibility.
- [ ] Verify existing Combat Extended compatibility where applicable.
- [ ] Complete regression testing.

### Masters of Mankind

- [ ] Test Vulkan's Autoforge full crafting cycle (placement already verified).
- [ ] Test Rally the Legion activation, effects and expiration.
- [ ] Audit original source code and dependencies.
- [ ] Migrate available C# source projects.
- [ ] Restore existing content and gameplay systems.
- [ ] Verify Framework compatibility.
- [ ] Verify existing Combat Extended compatibility.
- [ ] Complete regression testing.

### Scattered Sons

- [ ] Audit original source code and dependencies.
- [ ] Restore existing content and gameplay systems.
- [ ] Verify rendering and equipment functionality.
- [ ] Verify existing Combat Extended compatibility.
- [ ] Complete regression testing.

### Talons of the Emperor

- [x] Establish module staging branch.
- [x] Identify missing body-independent Shield Host armor masks.
- [x] Restore missing Custodian Shield Host armor masks.
- [x] Verify restored Shield Host armor masks in-game.
- [x] Integrate the isolated texture fix into module staging.

The Shield Host painting issue has been resolved and verified in-game.

- [ ] Audit original source code and dependencies.
- [ ] Migrate available C# source projects.
- [ ] Restore existing Custodes and associated content.
- [ ] Verify armor and equipment functionality.
- [ ] Verify existing Combat Extended compatibility.
- [ ] Complete regression testing.

Advanced Custodes biological mechanics will be considered as part of the future Genetics Framework.

### Dead Men

- [ ] Audit original source code and dependencies.
- [ ] Restore existing Death Korps of Krieg content.
- [ ] Verify armor, weapons and faction functionality.
- [ ] Preserve the module's original package ID.
- [ ] Preserve existing definition names where practical.
- [ ] Verify existing Combat Extended compatibility.
- [ ] Complete regression testing.

Dead Men will remain an independent module rather than being merged into Regiments of Renown.

### Collection-Wide Testing

- [ ] Test WeaponSwitch with and without Combat Extended in consuming modules.
- [ ] Identify active consumers of ChainProjectiles and CraftingLimit and test where applicable.
- [ ] Review retained legacy binaries in the context of their consumers.
- [ ] Verify module dependency relationships.
- [ ] Verify module load order.
- [ ] Verify shared Framework functionality.
- [ ] Verify apparel painting across supported modules.
- [ ] Verify existing faction generation.
- [ ] Verify existing equipment and gameplay systems.
- [ ] Test supported module combinations without Combat Extended.
- [ ] Test supported module combinations with Combat Extended.
- [ ] Investigate missing textures and definitions.
- [ ] Investigate save compatibility.
- [ ] Resolve critical errors before public release.

Existing features will be restored before introducing major expansions.

## Phase 04 - Steam Workshop Release

**Status: Planned**

The first major public release will focus on the restored Framework and existing released content modules.

Major genetics, psychic and quest expansions will not be required for this milestone.

### Release Preparation

- [ ] Complete Framework acceptance testing.
- [ ] Complete content module acceptance testing.
- [ ] Resolve critical compatibility issues.
- [ ] Verify applicable redistribution permissions.
- [ ] Complete individual contributor attribution.
- [ ] Review third-party components and licenses.
- [ ] Finalize README files.
- [ ] Finalize NOTICE files.
- [ ] Prepare module-specific changelogs.
- [ ] Prepare Workshop descriptions.
- [ ] Prepare consistent Workshop preview artwork.
- [ ] Establish version numbers.
- [ ] Prepare release packages.
- [ ] Verify clean installation procedures.
- [ ] Document known limitations.

### Public Release

- [ ] Publish the GrimWorld Framework continuation.
- [ ] Publish restored content modules where permissions allow.
- [ ] Create a GrimWorld Unofficial Continuation Workshop collection.
- [ ] Provide GitHub source and issue tracker links.
- [ ] Establish dedicated community support channels.
- [ ] Establish bug reporting guidelines.
- [ ] Collect community feedback.
- [ ] Address post-release issues.

Public distribution remains subject to applicable licensing and redistribution permissions.

## Phase 05 - Optional Genetics Framework

**Status: Post-release development**

Develop a separate GrimWorld Genetics Framework providing reusable racial, biological and genetic functionality.

The framework will make use of established technologies such as Humanoid Alien Races and Biotech wherever appropriate.

The objective is to avoid unnecessarily reinventing existing modding frameworks while providing the functionality required by GrimWorld-specific races and gameplay systems.

### Architectural Principles

- The Genetics Framework will be a separate mod.
- The main GrimWorld Framework will not require the Genetics Framework.
- Existing Imperial content modules should remain usable without the advanced genetics overhaul.
- Individual modules will contain their own genetic definitions and faction-specific mechanics.
- Optional genetic content will automatically load when the Genetics Framework is active.
- Certain future modules may require the Genetics Framework when their fundamental gameplay depends on custom racial functionality.
- External dependencies will be evaluated before implementation.
- Combat Extended compatibility will remain optional.

### Base Racial Foundation

- [ ] Investigate Humanoid Alien Races integration.
- [ ] Investigate Biotech integration.
- [ ] Determine required external dependencies.
- [ ] Establish the Genetics Framework repository.
- [ ] Establish shared racial utilities.
- [ ] Support custom anatomy and body definitions.
- [ ] Support alternative physiological needs.
- [ ] Support race-specific rendering.
- [ ] Support race-specific equipment restrictions.
- [ ] Support mechanical and biological pawn distinctions.
- [ ] Establish conditional module content loading.
- [ ] Establish reusable genetic and racial APIs.
- [ ] Establish optional Combat Extended integration.
- [ ] Implement the minimum functionality required by Undying Legions.
- [ ] Complete initial framework testing.

The initial Genetics Framework will focus on foundational functionality rather than a complete overhaul of every GrimWorld faction.

### Advanced Biological Systems

These systems may be introduced in later development milestones:

- [ ] Genetic progression.
- [ ] Genetic material harvesting.
- [ ] Organ implantation.
- [ ] Organ maturation.
- [ ] Gene-seed harvesting and storage.
- [ ] Genetic lineage support.
- [ ] Genetic mutations.
- [ ] Species-specific reproduction.
- [ ] Biological equipment restrictions.
- [ ] Integration with the future Psychic Framework.

Actual faction-specific genes, xenotypes and biological mechanics will remain inside their respective content modules.

## Phase 06 - Undying Legions

**Status: Post-release restoration project**

Investigate and restore the original GrimWorld Necron module.

The original development repository contains source code, assemblies, definitions, textures and evidence of substantial custom gameplay functionality.

The first objective is to restore what already exists, rather than immediately introduce new Necron content.

The original module's official release history and applicable redistribution permissions require further investigation.

### Source and Development Audit

- [ ] Inventory original source projects.
- [ ] Inventory original compiled assemblies.
- [ ] Inventory existing textures and assets.
- [ ] Inventory existing XML definitions.
- [ ] Investigate original development history.
- [ ] Identify unfinished or disabled functionality.
- [ ] Verify original contributor attribution.
- [ ] Verify redistribution permissions.
- [ ] Identify original module dependencies.

Original repository:

https://github.com/GrimWorld-40-000/Undying-Legions

### RimWorld 1.7 Restoration

- [ ] Migrate available original source projects to .NET 10.
- [ ] Update RimWorld and Harmony references.
- [ ] Review original Harmony patches.
- [ ] Restore existing rendering functionality.
- [ ] Integrate required base Genetics Framework functionality.
- [ ] Preserve existing Necron-specific mechanics where practical.
- [ ] Restore existing faction and pawn definitions.
- [ ] Restore existing weapons, apparel and structures.
- [ ] Restore existing Canoptek units.
- [ ] Complete unfinished functionality where required for existing content to operate.

### Existing Gameplay Systems to Investigate

Development-build evidence indicates that the original module contains functionality related to:

- Necrodermis.
- Reanimation and reconstruction.
- Alternative Necron physiology.
- Environmental resistance and EMP interactions.
- Stasis crypts.
- Gauss weapon energy mechanics.
- Deathmarks.
- Flayed Ones.
- Canoptek Scarabs.
- Canoptek Spyders.
- Necron command hierarchy.
- Custom faction and raid behavior.
- Mindshackle artifacts.
- Transdimensional mechanics.

The implementation and completeness of these systems must be verified through source inspection and runtime testing.

### Compatibility and Release

- [ ] Verify Genetics Framework integration.
- [ ] Verify save and load functionality.
- [ ] Verify existing combat and equipment systems.
- [ ] Investigate Combat Extended compatibility.
- [ ] Complete regression testing.
- [ ] Document known limitations.
- [ ] Prepare an initial public release where permissions allow.

New Necron units, dynasties, Blackstone structures and other major gameplay expansions are outside the initial restoration scope.

## Phase 07 - Optional Psychic Framework

**Status: Concept**

Develop a separate optional GrimWorld Psychic Framework focused on psychic abilities, Warp-related mechanics and psychic suppression.

Existing frameworks such as Vanilla Psycasts Expanded may be utilized where technically appropriate.

### Foundation

- [ ] Audit existing GrimWorld psychic functionality.
- [ ] Investigate the original psychic damage utilities.
- [ ] Investigate vanilla Royalty psycast integration.
- [ ] Investigate Vanilla Psycasts Expanded integration.
- [ ] Determine required external dependencies.
- [ ] Establish a separate Psychic Framework repository.
- [ ] Establish reusable psychic ability systems.
- [ ] Establish conditional module content loading.
- [ ] Establish optional Genetics Framework integration.

### Potential Psychic Mechanics

- [ ] Psychic awakening and progression.
- [ ] Psychic sensitivity and power scaling.
- [ ] Psychic disciplines.
- [ ] Psychic ability restrictions.
- [ ] Warp-related mechanics.
- [ ] Perils of the Warp.
- [ ] Psychic corruption.
- [ ] Psychic equipment interactions.
- [ ] Faction-specific psychic abilities.

### Psychic Nullification and Blanks

- [ ] Implement configurable psychic resistance.
- [ ] Implement reusable psychic null fields.
- [ ] Implement suppression of nearby psychic abilities.
- [ ] Investigate configurable null field strength and radius.
- [ ] Implement psychic ability restrictions within null fields.
- [ ] Investigate social and psychological effects of Blanks.
- [ ] Investigate equipment-based psychic suppression.
- [ ] Integrate innate Blank traits with the Genetics Framework.
- [ ] Investigate Sisters of Silence integration.
- [ ] Investigate Culexus Assassin mechanics.
- [ ] Investigate future Necron Blackstone null fields.

Psychic suppression should be designed as a reusable system that can support pawns, equipment and structures.

### Potential Faction Integration

- Imperial sanctioned psykers.
- Space Marine Librarians.
- Astropaths.
- Sisters of Silence.
- Imperial Assassins.
- Chaos sorcerers.
- Aeldari psychic abilities.
- Necron psychic suppression technology.

These are proposed development directions rather than guaranteed features.

## Phase 08 - Advanced Genetics and Biological Overhauls

**Status: Concept**

Expand the Genetics Framework beyond its initial racial foundation and introduce deeper faction-specific biological gameplay.

Genetic content will be maintained within the respective content modules and automatically activated when the Genetics Framework is detected.

### Angels of Death

Potential development objectives:

- [ ] Audit existing Astartes genetics.
- [ ] Expand Firstborn Space Marine physiology.
- [ ] Expand Primaris Space Marine physiology.
- [ ] Introduce individual Astartes organs.
- [ ] Introduce organ implantation procedures.
- [ ] Introduce aspirant development stages.
- [ ] Introduce gene-seed harvesting.
- [ ] Introduce gene-seed storage and maturation.
- [ ] Introduce chapter-specific genetic lineages.
- [ ] Investigate chapter-specific genetic defects.
- [ ] Introduce Rubicon Primaris progression.
- [ ] Expand Apothecary gameplay.
- [ ] Integrate genetic equipment restrictions where appropriate.
- [ ] Verify Combat Extended compatibility.

### Talons of the Emperor

Potential development objectives:

- [ ] Audit existing Custodes functionality.
- [ ] Expand Custodes physiology.
- [ ] Investigate unique Custodes biological development.
- [ ] Introduce faction-specific biological mechanics.
- [ ] Investigate Sisters of Silence genetics.
- [ ] Integrate with the Psychic Framework where applicable.

### Imperial Abhumans

Potential development objectives:

- [ ] Investigate existing abhuman implementation.
- [ ] Expand Ogryn physiology.
- [ ] Expand Ratling physiology.
- [ ] Investigate custom anatomy and racial appearances.
- [ ] Investigate other Imperial abhuman lineages.
- [ ] Integrate biological characteristics with existing Imperial content.

### Future Chaos and Xenos Genetics

Potential development objectives:

- [ ] Corrupted Astartes gene-seed.
- [ ] Chaos mutations.
- [ ] Legion-specific genetic defects.
- [ ] Custom alien races.
- [ ] Species-specific anatomy.
- [ ] Species-specific reproduction.
- [ ] Unique biological progression.
- [ ] Additional faction-specific mechanics.

The objective is to achieve deeper biological gameplay without forcing the advanced genetics overhaul on every player.

## Phase 09 - Legacy Quest System Restoration

**Status: Future development and investigation**

The original GrimWorld Framework includes a partially implemented legacy quest system originally developed by Eridanus22.

The component was distributed with RimWorld 1.5 and provided functionality for parent-faction affiliations and Deathwatch deployment quests.

The associated parent-faction scenario definition was disabled in RimWorld 1.6.

The original source code has been migrated to .NET 10 and preserved, but the assembly is intentionally excluded from the active RimWorld 1.7 distribution.

The initial objective is to investigate whether the original implementation can be safely restored and completed before introducing additional quest systems.

### Source Preservation

- [x] Identify the original legacy quest project.
- [x] Preserve original development history.
- [x] Preserve original source code.
- [x] Migrate the original project to .NET 10.
- [x] Successfully compile the migrated project independently.
- [x] Identify unfinished functionality.
- [x] Identify potential logic and serialization issues.
- [x] Remove the inactive assembly from the active distribution.
- [x] Redirect future builds outside the active distribution.
- [ ] Complete historical assembly cleanup and preservation verification.
- [ ] Complete original contributor attribution review.

### Parent-Faction System

- [ ] Audit the original parent-faction implementation.
- [ ] Investigate restoring parent-faction affiliations.
- [ ] Restore scenario-based parent-faction selection.
- [ ] Correct faction-based quest eligibility checks.
- [ ] Improve game component initialization.
- [ ] Prevent duplicate game components.
- [ ] Improve faction affiliation persistence.
- [ ] Verify scenario generation.
- [ ] Verify save and load compatibility.
- [ ] Investigate faction-specific quest availability.
- [ ] Investigate broader integration with GrimWorld factions.

The system should allow a player colony to maintain an affiliation with a parent faction without unnecessarily replacing the player's actual faction.

### Deathwatch Deployment Quests

- [ ] Audit the original Angels of Death 1.5 quest definitions.
- [ ] Investigate restoring the original Deathwatch deployment quest.
- [ ] Restore temporary Astartes deployments.
- [ ] Implement proper Astartes eligibility validation.
- [ ] Correct survival probability calculations.
- [ ] Review skill and trait-based survival weighting.
- [ ] Improve deployment and casualty tracking.
- [ ] Correct serialization of deployment state.
- [ ] Verify colonist deaths during deployment.
- [ ] Verify returning surviving colonists.
- [ ] Verify returning casualties.
- [ ] Review combat experience rewards.
- [ ] Review trait acquisition.
- [ ] Investigate veteran progression.
- [ ] Implement appropriate faction relationship rewards.
- [ ] Perform gameplay balance testing.

### Deathwatch Equipment and Customization

The original source contains plans for equipment upgrades and Deathwatch-specific armor conversion that were not implemented in the inspected code.

Potential restoration objectives:

- [ ] Investigate the originally planned equipment upgrades.
- [ ] Implement Deathwatch shoulder pad conversion.
- [ ] Preserve original chapter colors and palettes.
- [ ] Preserve relevant apparel customization data.
- [ ] Investigate weapon sanctification.
- [ ] Investigate appropriate equipment rewards.
- [ ] Integrate with the existing apparel painting systems.
- [ ] Verify Combat Extended compatibility.

### Future Integration

- [ ] Investigate integration with the Genetics Framework.
- [ ] Investigate genetic lineage-based quest eligibility.
- [ ] Investigate chapter-specific deployment opportunities.
- [ ] Investigate additional faction-specific missions.
- [ ] Determine whether the quest system belongs in the Framework or its respective content modules.
- [ ] Complete compatibility and regression testing before reactivation.

Original contributor: **Eridanus22**

This project is not a requirement for the initial Steam Workshop release.

## Phase 10 - Further Faction and Gameplay Expansions

**Status: Long-term development**

Following restoration of the existing collection and establishment of the additional frameworks, further expansions may be considered.

### Potential Content Expansions

- Additional Space Marine chapters.
- Additional Imperial Guard regiments.
- Expanded Death Korps of Krieg content.
- Additional Custodes content.
- Expanded Chaos content.
- Expanded Necron content.
- New Xenos factions.
- Additional weapons and equipment.
- New apparel and armor.
- Additional faction structures.
- Faction-specific research.
- Additional faction-specific abilities.

### Potential Gameplay Expansions

- Advanced faction progression.
- Expanded veteran progression.
- Faction-specific recruitment systems.
- Additional deployment quests.
- Expanded psychic gameplay.
- Expanded biological gameplay.
- Additional equipment customization.
- Expanded faction interactions.
- Further integration between GrimWorld content modules.

All major content expansions remain subject to technical feasibility, available development time, artwork requirements and applicable permissions.

## Framework Architecture

The continuation aims to maintain a modular architecture.

### Main Framework

The existing GrimWorld Framework provides:

- Shared equipment functionality.
- Shared gameplay systems.
- Rendering and shader functionality.
- Apparel painting.
- Material management.
- Reusable technical utilities.

The main Framework will remain the core dependency for the GrimWorld collection.

### Genetics Framework

A separate framework providing:

- Shared racial utilities.
- HAR integration.
- Biotech integration.
- Custom anatomy and physiology.
- Genetic progression.
- Organ implantation and maturation.
- Genetic material harvesting.
- Other reusable biological functionality.

Individual content modules will provide their own race-specific and faction-specific definitions.

Genetic content will be conditionally loaded when the Genetics Framework is active.

Certain modules, including the planned Undying Legions continuation, may require foundational Genetics Framework functionality from their initial release.

### Psychic Framework

A separate optional framework providing:

- Shared psychic functionality.
- Psychic disciplines.
- Psychic progression.
- Warp-related mechanics.
- Psychic suppression.
- Null field functionality.
- Optional integration with established psycast frameworks.

Individual content modules will provide their own faction-specific psychic content.

### Planned Dependency Model

| Module | Main Framework | Genetics Framework | Psychic Framework |
| --- | --- | --- | --- |
| Core Imperialis | Required | Optional integration | Optional integration |
| Hammer of the Imperium | Required | As applicable | Optional integration |
| Regiments of Renown | Required | As applicable | As applicable |
| Angels of Death | Required | Optional integration | Optional integration |
| Aspectus Imperialis | Required | To be evaluated | To be evaluated |
| Masters of Mankind | Required | To be evaluated | To be evaluated |
| Scattered Sons | Required | To be evaluated | To be evaluated |
| Talons of the Emperor | Required | Optional integration | As applicable |
| Dead Men | Required | As applicable | As applicable |
| Undying Legions | Required | Planned requirement | Optional integration |

This represents the intended future architecture, not the current implemented dependency configuration.

Combat Extended will remain optional throughout the collection.

## Continuous Development

The following objectives will be worked on throughout development and are not restricted to a single milestone.

### Apparel Customization

- [ ] Expand existing chapter color palettes.
- [ ] Add additional loyalist chapter palettes.
- [ ] Add successor chapter palettes.
- [ ] Investigate additional Chaos legion and warband palettes.
- [ ] Expand apparel patterns where suitable assets are available.
- [ ] Improve palette organization.
- [ ] Introduce additional usability improvements.
- [ ] Address community palette suggestions.

Additional palettes will not unnecessarily delay module migrations or public releases.

### Combat Extended Compatibility

- [ ] Audit existing upstream Combat Extended patches.
- [ ] Restore existing compatibility where necessary.
- [ ] Maintain original package IDs where practical.
- [ ] Preserve existing definition names where practical.
- [ ] Avoid duplicate compatibility patches.
- [ ] Address missing or outdated compatibility patches.
- [ ] Introduce module-specific optional patches where appropriate.
- [ ] Review ammunition compatibility.
- [ ] Review weapon balancing.
- [ ] Review armor balancing.
- [ ] Review future racial and genetic compatibility.
- [ ] Test with and without Combat Extended.

Restoring existing CE compatibility is part of module restoration.

More extensive compatibility improvements and balancing may continue after the initial release.

### Third-Party Mod Compatibility

- [x] Establish the centralized [compatibility list](COMPATIBILITY.md).
- [ ] Document explicitly confirmed compatibility assessments.
- [ ] Document known third-party conflicts.
- [ ] Investigate practical compatibility improvements.

Compatibility is assessed per module and functionality.

### Maintenance and Modernization

- Bug fixes.
- Performance improvements.
- Rendering improvements.
- Resource management improvements.
- Code documentation.
- Technical documentation.
- Localization improvements.
- Legacy assembly investigation.
- Compatibility improvements.
- Community suggestions.
- Future RimWorld version support.

Legacy assemblies will not be reconstructed solely for the sake of modernization unless there is a practical reason and the necessary permissions are available.

## Development Workflow

Each maintained repository should eventually follow a consistent branching strategy.

```text
feature/* or fix/*
        |
        v
     staging
        |
        v
       main
        |
        v
     release
```

| Branch | Purpose |
| --- | --- |
| `main` | Stable and tested versions |
| `staging` | Integration and pre-release testing |
| `feature/*` | New functionality |
| `fix/*` | Regular bug fixes |
| `hotfix/*` | Urgent stable-release fixes |
| `experiment/*` | Experimental functionality |

New features should be developed independently and integrated into staging before becoming part of a stable release.

Urgent production fixes may originate from main and should subsequently be integrated back into staging.

### Future Development Infrastructure

- [ ] Establish consistent branching across repositories.
- [ ] Establish release versioning conventions.
- [ ] Establish GitHub issue reporting templates.
- [ ] Establish contributor documentation.
- [ ] Investigate automated build validation.
- [ ] Investigate automated XML validation.
- [ ] Investigate automated release packaging.
- [ ] Establish consistent module changelogs.
- [ ] Establish development and release testing procedures.

## Core Development Principles

### Preserve Existing Work

Retain the original GrimWorld identity, development history and contributor attribution.

Restore existing functionality before introducing unnecessary replacements or major expansions.

### Maintain Modularity

Existing content modules should retain their individual identities wherever practical.

Shared functionality may be consolidated without unnecessarily merging content modules.

### Keep Optional Dependencies Optional

Players should not be required to install Combat Extended or advanced gameplay frameworks unless a particular module genuinely depends on that functionality.

Use conditional loading wherever technically appropriate.

### Utilize Established Technologies

Make use of established frameworks and existing systems instead of unnecessarily recreating functionality that is already available.

### Maintain Compatibility

Preserve existing package IDs and definition names where practical.

Consider save compatibility, module dependencies and compatibility with other RimWorld mods when making architectural changes.

### Source Transparency

Publish source code for newly developed and reconstructed components where redistribution permissions allow.

Clearly distinguish available source projects from retained historical assemblies.

### Prioritize Stability

Compilation success does not automatically establish runtime compatibility.

New functionality should be reviewed and tested before being included in stable releases.

### Maintain Attribution

Preserve original individual contributor credits and third-party attribution notices.

Verify applicable licensing and redistribution permissions before public distribution.

## Community Contributions

Community contributions may include:

- Bug reports.
- Compatibility testing.
- Code contributions.
- Technical documentation.
- Localization.
- Gameplay suggestions.
- Chapter palette suggestions.
- Textures and artwork.
- Other visual assets.

The project welcomes constructive feedback and collaboration.

## AI-Assisted Development

For transparency, AI-assisted tools, including ChatGPT, are used throughout development.

Their use includes debugging, code analysis, API investigation, implementation assistance, documentation, testing procedures, development planning and assistance with preview artwork.

AI-assisted changes remain subject to developer review, compilation and testing where applicable.

The maintainer remains responsible for development decisions and published releases.

AI assistance does not alter the ownership or attribution of original GrimWorld contributions.

## Development Capacity and Artwork

This project is maintained as a personal passion project alongside regular work, streaming and other commitments.

The maintainer is a developer, not an artist.

Development requiring original textures, models, artwork or other visual assets may therefore take significantly longer than programming-related improvements.

Artists interested in contributing to the continuation are welcome to reach out.

Major content expansions will not be rushed solely to meet an artificial release schedule.

## Licensing and Attribution

The continuation aims to respect the original developers' work and all applicable licensing and attribution requirements.

The original Framework's published license is CC BY-NC-SA 4.0.

Individual components, modules, third-party libraries and assets may have separate licensing requirements.

The original Framework's published license is not automatically assumed to cover unreleased modules or separately licensed third-party components.

See:

- [LICENSE](LICENSE)
- [NOTICE.md](NOTICE.md)
- [README.md](README.md)

Public release of restored or reconstructed content remains subject to applicable redistribution permissions.

## Roadmap Disclaimer

This document represents the current development direction and ambitions of the GrimWorld unofficial continuation.

Features, priorities and implementation details may change depending on:

- Technical feasibility.
- Existing source code quality.
- RimWorld API changes.
- External framework compatibility.
- Licensing and redistribution permissions.
- Community feedback.
- Artwork availability.
- Available development time.

There are currently no guaranteed release dates.

This is an independently maintained, unofficial continuation and is not affiliated with or endorsed by the original GrimWorld development team, Ludeon Studios or Games Workshop.

## Project Links

- [Original GrimWorld Framework](https://github.com/GrimWorld-40-000/GrimWorld-Framework)
- [Unofficial GrimWorld Framework Continuation](https://github.com/HarrowKrodarius/GrimWorld-Framework)
- [Issue Tracker](https://github.com/HarrowKrodarius/GrimWorld-Framework/issues)
- [Maintainer Profile](https://github.com/HarrowKrodarius)

---

**Preserve. Restore. Modernize. Expand.**

*Unofficially continued by Harrow Krodarius.*
