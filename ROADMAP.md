# GrimWorld 40,000 — Unofficial Continuation Roadmap

## Project Vision

The goal of this project is to restore, maintain, modernize and gradually expand the original GrimWorld 40,000 collection for RimWorld 1.7 and future game versions where technically feasible.

The initial priority is restoring existing functionality and releasing a stable collection before undertaking major gameplay and content expansions.

**Preserve. Restore. Modernize. Expand.**

> This roadmap represents the current development direction, not a guarantee of features or release dates. Priorities may change based on technical feasibility, testing, licensing, community feedback and available development time.

## Roadmap Overview

| Phase | Objective | Status |
| --- | --- | --- |
| 01 | Framework migration and modernization | In progress |
| 02 | Multi-apparel painter | Implementation complete; testing pending |
| 03 | Existing content module restoration | Planned |
| 04 | Initial Steam Workshop release | Planned |
| 05 | Base Genetics Framework | Planned — post-release |
| 06 | Undying Legions restoration | Planned — post-release |
| 07 | Optional Psychic Framework | Concept |
| 08 | Advanced genetics and biological overhauls | Concept |
| 09 | Further faction and content expansions | Long-term |
| Ongoing | Palettes, compatibility, fixes and maintenance | Continuous |

## Phase 01 — Framework Migration and Modernization

- [x] Migrate existing source projects to .NET 10.
- [x] Implement native Waylith shaders for RimWorld 1.7.
- [x] Restore apparel rendering and individual apparel painting.
- [x] Reconstruct and compile the ExplosiveJump component.
- [x] Establish an independent GitHub repository.
- [ ] Regression-test existing Framework systems and legacy assemblies.
- [ ] Verify save/load behavior and compatibility with content modules.
- [ ] Complete repository cleanup and dependency review.
- [ ] Establish the permanent `main` and `staging` branching workflow.

Compilation and initial rendering tests have succeeded. Full runtime verification remains outstanding, and some Framework systems will be tested alongside their respective content modules.

## Phase 02 — Multi-Apparel Painter

- [x] Implement a full-pawn live preview.
- [x] Add dynamically generated individual apparel tabs.
- [x] Support shared and individual three-channel color customization.
- [x] Support individual apparel pattern selection.
- [x] Preserve the original individual apparel painter.
- [x] Implement Save All and Revert All.
- [x] Integrate chapter presets and shared custom palettes.
- [x] Implement individual apparel palette thumbnails.
- [x] Implement custom palette deletion with confirmation.
- [x] Improve rotation controls and material resource cleanup.
- [x] Compile the updated painter successfully.
- [ ] Complete final in-game acceptance and regression testing.
- [ ] Review runtime logs and resolve remaining issues.
- [ ] Commit and merge the completed feature.

Additional chapter color palettes will be introduced continuously and are not a blocker for the initial release.

## Phase 03 — Existing Content Module Restoration

Restore the original released modules while preserving their individual identities and existing gameplay wherever practical.

| Module | Status |
| --- | --- |
| Core Imperialis | Planned |
| Hammer of the Imperium | Planned |
| Regiments of Renown | Planned |
| Dead Men | Planned |
| Angels of Death | Planned |
| Aspectus Imperialis | Planned |
| Masters of Mankind | Planned |
| Scattered Sons | Planned |
| Talons of the Emperor | Planned |

The precise migration order will be determined by the actual dependencies and technical requirements of each module.

For each module:

- [ ] Audit source code, assemblies, XML definitions and assets.
- [ ] Migrate incompatible components to RimWorld 1.7.
- [ ] Restore textures, apparel rendering and existing gameplay mechanics.
- [ ] Preserve package IDs and definition names wherever practical.
- [ ] Verify existing Combat Extended compatibility where applicable.
- [ ] Test standalone functionality and inter-module compatibility.
- [ ] Verify licensing and preserve original contributor attribution.

Dead Men will remain an independent Death Korps of Krieg module rather than being merged into Regiments of Renown.

## Phase 04 — Initial Steam Workshop Release

- [ ] Complete collection-wide compatibility and regression testing.
- [ ] Review redistribution permissions, licenses and third-party components.
- [ ] Complete original contributor attribution for each module.
- [ ] Finalize documentation, dependency declarations and installation instructions.
- [ ] Prepare Workshop thumbnails, descriptions and release packages.
- [ ] Publish eligible, tested modules to the Steam Workshop.
- [ ] Create a GrimWorld Unofficial Continuation Workshop collection.
- [ ] Establish community feedback, issue reporting and development announcements.

Publication is subject to the necessary redistribution permissions. Major new genetics and psychic systems are not prerequisites for this release.

## Phase 05 — Base Genetics Framework

Develop a separate GrimWorld Genetics Framework using established modding systems such as Humanoid Alien Races (HAR) and Biotech where appropriate.

Initial scope:

- Custom anatomy, physiology and racial functionality.
- Shared biological and mechanical racial utilities.
- Race-specific rendering and equipment restrictions where necessary.
- Integration with the existing GrimWorld Framework and apparel painter.
- Minimum functionality required to support Undying Legions.
- Extensible, data-driven systems for future content modules.

The Genetics Framework will be optional for the overall GrimWorld collection, but may be a required dependency for modules that cannot function properly without custom racial mechanics.

Faction-specific genes, xenotypes, races and gameplay definitions will remain inside their respective content modules. Where genetics is optional, the relevant content will load automatically when the Genetics Framework is active, without requiring separate genetics add-ons for each faction.

The exact HAR and DLC dependency requirements will be determined during development.

## Phase 06 — Undying Legions

Restore the original Necron module using the original development repository as the foundation.

- [ ] Audit the original source code, assets and development history.
- [ ] Establish the original release history and verify redistribution permissions.
- [ ] Migrate existing assemblies and definitions to RimWorld 1.7.
- [ ] Provide the minimum required Genetics Framework support.
- [ ] Restore existing Necron physiology and reanimation mechanics.
- [ ] Restore existing weapons, structures, units and faction systems.
- [ ] Resolve incomplete functionality where necessary to make existing content playable.
- [ ] Investigate and test Combat Extended compatibility.
- [ ] Prepare a public release, subject to permissions and testing.

The initial goal is to make the original team's existing work functional, not to introduce an extensive Necron content overhaul. New units, dynasties and gameplay mechanics will be considered after restoration.

Original repository: https://github.com/GrimWorld-40-000/Undying-Legions

## Phase 07 — Optional Psychic Framework

Investigate a separate, optional framework for Warhammer-inspired psychic gameplay, potentially utilizing Vanilla Psycasts Expanded and Royalty where appropriate.

Potential functionality:

- Psychic disciplines and progression.
- Sanctioned psykers and Space Marine Librarians.
- Warp mechanics and Perils of the Warp.
- Psychic damage, resistance and suppression.
- Psychic Blanks and null auras.
- Sisters of Silence and other faction-specific null mechanics.
- Technology-based psychic suppression, including potential future Necron integrations.
- Compatibility with the Genetics Framework where relevant.

As with genetics, faction-specific psychic content should reside within the respective content modules and load conditionally when the Psychic Framework is active.

## Phase 08 — Advanced Genetics and Biological Overhauls

Expand the Genetics Framework and introduce more advanced faction-specific biological gameplay.

### Adeptus Astartes

- Firstborn and Primaris development.
- Aspirant progression and individual organ implantation.
- Gene-seed harvesting, storage and maturation.
- Chapter-specific genetic lineages and defects.
- Rubicon Primaris progression.
- Expanded Apothecary gameplay.

### Adeptus Custodes

- Specialized genetic enhancement and development.
- Distinct physiology and equipment integration.
- Lore-inspired creation and progression mechanics.

### Imperial Abhumans

- Expanded Ogryn and Ratling physiology.
- Custom anatomy and racial characteristics where appropriate.
- Integration with Imperial content modules.

### Chaos and Xenos

- Corrupted gene-seed and mutations.
- Species-specific anatomy and physiology.
- Unique reproduction and progression systems where appropriate.

Existing Space Marine and Custodes gameplay should remain available without requiring the advanced Genetics Framework.

All features in this phase are concepts and remain subject to technical investigation and balancing.

## Phase 09 — Further Faction and Content Expansions

Potential long-term developments include:

- Additional Space Marine chapters and successor chapters.
- Additional Imperial Guard regiments.
- Expanded Necron, Chaos and Xenos content.
- New weapons, apparel, structures and equipment.
- Faction-specific gameplay systems.
- Additional customization and heraldry options.

New visual assets are a significant development constraint. These expansions will be prioritized according to available resources, technical feasibility and community interest.

## Continuous Development

The following activities may take place throughout all development phases:

- Additional chapter and legion color palettes.
- Apparel patterns and customization improvements.
- Combat Extended compatibility and balancing.
- Bug fixes, performance improvements and quality-of-life changes.
- Community suggestions and feature requests.
- Documentation and source code improvements.
- Modernization of legacy components where necessary and permitted.
- Compatibility with future RimWorld versions.

Combat Extended will remain optional. Existing upstream CE patches should be preserved where functional, with additional module-specific compatibility introduced where necessary and without duplicating patches.

## Framework Architecture

| Framework | Purpose | Dependency policy |
| --- | --- | --- |
| GrimWorld Framework | Shared gameplay systems, shaders, equipment and apparel painting | Core dependency |
| GrimWorld Genetics Framework | Custom racial, biological and genetic systems | Optional collection-wide; required by selected modules such as Undying Legions |
| GrimWorld Psychic Framework | Psychic abilities, Warp mechanics and nullification | Optional, subject to module requirements |
| Combat Extended | Advanced combat mechanics | Optional external integration |

Content modules should remain independently installable according to their declared dependencies. Shared functionality should be consolidated where beneficial, without unnecessarily merging content modules or introducing mandatory dependencies.

## Development Workflow

The intended workflow across maintained repositories is:

`feature/*` or `fix/*` → `staging` → `main` → Release

| Branch | Purpose |
| --- | --- |
| `main` | Stable, tested release baseline |
| `staging` | Integration and pre-release testing |
| `feature/*` | Individual feature development |
| `fix/*` | Regular bug fixes |
| `hotfix/*` | Urgent stable-release fixes |
| `experiment/*` | Experimental systems and integrations |

Newly developed source code will be published, with original copyright notices and applicable licenses preserved. AI-assisted development tools may be used for debugging, code analysis, implementation assistance and documentation, with changes reviewed and tested by the maintainer.

## Development Disclaimer

This is an independently maintained passion project developed alongside my regular job, streaming and other commitments.

I am a developer, not an artist. Features that require new textures, artwork, models or other visual assets may take considerably longer to develop. Contributions from interested artists and developers are welcome, subject to the project's licensing and development requirements.

There are no guaranteed release dates. Restoring and stabilizing existing functionality takes priority over introducing new content.

Full credit goes to the original GrimWorld developers and contributors. This project is an unofficial continuation and is not affiliated with or endorsed by the original GrimWorld development team, Games Workshop or Ludeon Studios.

## Project Links

- Continuation Framework: https://github.com/HarrowKrodarius/GrimWorld-Framework
- Original GrimWorld Framework: https://github.com/GrimWorld-40-000/GrimWorld-Framework
- Original Undying Legions: https://github.com/GrimWorld-40-000/Undying-Legions

---

**Preserve. Restore. Modernize. Expand.**

Unofficially continued by Harrow Krodarius.
