# GrimWorld 40,000 - Unofficial Continuation Roadmap

For the most up-to-date information regarding migration progress, planned features, compatibility fixes, known issues and upcoming development, please consult the [GrimWorld Development Board](https://github.com/users/HarrowKrodarius/projects/2). The development board is the primary source for current development status across the GrimWorld collection.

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
| 01 | Restore and standardize Framework, Core Imperialis and all existing content modules except Undying Legions | Complete; one known defect (GW-056) deferred to after release |
| 02 | Initial Steam Workshop release of the restored collection | Version 1.0.0 released 2026-12-22 |
| 03 | Remaining legacy code modernization and technical debt | Post-release |
| 04 | Genetics and Constructs Framework: foundational racial, biological and construct-control systems | Planned; first version built with Phase 05 |
| 05 | Undying Legions restoration, Core-Necrodermis faction core and Necron expansions ([NECRONS.md](NECRONS.md)) | Planned after Phase 02 |
| 06 | Advanced genetic and biological updates for existing modules | Planned |
| 07 | Optional Psychic Framework | Planned after genetic updates |
| 08 | Legacy quest system restoration | Future |
| 09 | Further faction and gameplay expansions | Long-term |
| Ongoing | Compatibility, palettes, maintenance and future versions | Continuous |

Framework and Core are the current foundation milestone, not a separate public release phase. Phase 02 follows restoration of the entire initial collection. The exact order of the remaining module migrations is determined by dependencies and complexity. Critical defects may be fixed whenever encountered; general legacy modernization waits until Phase 03.

## Central Development Infrastructure

The public [GrimWorld Development Project](https://github.com/users/HarrowKrodarius/projects/2) tracks collection restoration, compatibility, infrastructure, release preparation and future expansions.

### Accepted GitHub Infrastructure

- [x] Establish shared account-wide issue reporting templates.
- [x] Implement seven issue forms and eight standardized reporting labels.
- [x] Verify template inheritance and repository label availability.
- [x] Establish the central development project.
- [x] Configure development stages, custom fields and nine project views.
- [x] Populate the initial collection development backlog.
- [x] Configure maintainer-controlled project acceptance workflows.
- [x] Implement centralized community report intake across all 13 participating repositories.
- [x] Verify hosted dry runs, live intake, automatic triage assignment and duplicate protection.
- [x] Integrate the SHA-pinned Node.js 24 checkout dependency.
- [x] Link all participating repositories to the central project.
- [x] Complete automated and manual publication review.
- [x] Publish the central development project.

The accepted community infrastructure repository baseline is `6da1613199ba40742762be97d8558281b6e7ca78`.

The original acceptance inventory contains 45 development items, 23 fields and nine views. The inventory is expected to evolve as new tasks and community reports are accepted.

Issue template rendering and label availability have been verified. Actual issue-form submission and automatic label assignment through the form itself were not separately tested.

The centralized workflow passed controlled live intake testing. Its temporary public test issue was closed and removed from the project. Scheduled execution itself was not independently exercised during acceptance.

### Development Tooling Follow-up

- [x] GW-047: Implement and validate incremental recovery backups.
- [x] Complete separately authorized historical backup storage reclamation.
- [ ] GW-032: Implement safe artifact cleanup after remaining Phase 01 module migrations.
- [ ] GW-048: Local Test Results Database and Reporting (post-Phase 02).
- [ ] Investigate Git-aware integrity checks and reusable isolated gameplay sessions.
- [ ] Improve XML validation and release packaging where justified.

Preserve acceptance evidence, required recovery content and protected runtime distributions during tooling maintenance.

Accepted RuntimeTestRunner staging: `53b8b954d33190a2678026edd2a58bcdab260323`.

GW-047 incremental recovery backups are technically accepted and published to RuntimeTestRunner staging. Validation includes 338 unique synthetic assertions (330 backup and eight retirement compatibility assertions), 12 legacy integrity checks, 40 production runtime assertions, 12 native isolated reconstruction requirements, and repeated native/historical CLI regressions of 8/8 and 10/10. All eleven historical backups were imported and independently reconstructed. The accepted store retains 13 runtime references (10 passed, three failed), two snapshots and 186 unique objects.

A separately authorized one-time maintenance operation retired 44 redundant historical full-backup and reconstruction payload directories, reclaiming 38,374,658,048 observed free bytes (approximately 35.74 GiB). Original outcomes, logs, manifests, incremental objects, snapshots, references and recovery metadata remain preserved. Live data and protected distributions remained unchanged. This is not automatic cleanup or a general deletion authorization. Original migration evidence remains immutable; a separate retirement audit records the current inventory.

### Future Organization Migration

Migration to a dedicated GitHub organization may be considered as contributor participation grows.

Repository transfers and project migration are separate operations. Verify project fields, item metadata, views, credentials, workflow permissions, community template inheritance, repository links and automation after any ownership change.

Organization migration is not a prerequisite for the current restoration or initial release.

## Phase 01 - Existing Collection Restoration and Standardization

### Standard module migration process

1. Inventory source, assemblies, definitions, assets, dependencies and historical load folders.
2. Reorganize and standardize repository structure, build configuration, metadata and shared resource ownership as applicable.
3. Migrate available source and restore existing functionality; retain functioning legacy binaries until Phase 03.
4. Validate startup, rendering, gameplay and essential save/load behavior in the supported dependency configurations.
5. Update documentation, original credits, license review and known limitations.
6. Commit source and distribution separately where applicable, integrate accepted work into staging, publish where authorized, and synchronize Framework central documentation.

Apply the [repository and file structure standard](#repository-and-file-structure-standard) to each module. No unnecessary empty directories, destructive historical reorganizations or premature code modernization.

### Framework Restoration and Modernization

**Status: Maintained Framework migration and targeted testing accepted; collection release validation pending.**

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
- [x] Verify the final rebuilt distribution within accepted smoke-test scope.
- [ ] Complete detailed module-specific regression testing during Phase 01.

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
- [ ] Perform detailed module-specific rendering regression testing during Phase 01.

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
- [x] Verify the active distribution inventory (currently 23 DLLs).
- [x] Verify basic runtime behavior after excluding the legacy quest assembly; historical-save compatibility is not established.
- [ ] Review historical assembly preservation; defer nonessential cleanup to Phase 03.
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
- [x] Establish the [Necron roadmap](NECRONS.md) for Undying Legions, Core-Necrodermis and the Necron expansions.
- [x] Publish and verify updated previews for nine existing content modules and the Framework on their development or current branches.
- [ ] Complete individual contributor attribution review.
- [ ] Merge completed migration and painter branches into main.
- [x] Establish the permanent staging branch.
- [x] Establish release versioning conventions ([RELEASING.md](RELEASING.md)).
- [ ] Prepare final release documentation.

### Build Infrastructure and Smoke Testing

- [x] Replace internal DLL references with project references.
- [x] Centralize shared properties in `Source/Directory.Build.props`.
- [x] Create and test `Source/build.sh`.
- [x] Compile all original migrated projects and reconstructed maintained projects with zero errors; isolated quest compiled independently.
- [x] Verify reproducibility of the current 50-file distribution in the current environment.
- [x] Generate XML documentation for all 14 maintained assemblies.
- [x] Verify original legacy binary integrity.
- [x] Test shield parry, equipped aura mechanics and settings persistence.
- [x] Verify Autoforge placement.
- [x] Verify final rebuilt distribution within accepted smoke-test scope.
- [ ] Review remaining licensing and attribution requirements.

Seven unused-member compiler warnings remain documented in [BUILDING.md](BUILDING.md). Detailed assembly findings are in [ASSEMBLIES.md](ASSEMBLIES.md).

### Active Assembly Inventory

| Category | Count |
| --- | ---: |
| Maintained original source assemblies | 10 |
| Reconstructed components | 4 |
| Retained legacy DLLs | 9 |
| Total active DLLs | 23 |
| XML documentation | 14 |
| Dependency manifests | 13 |
| Total distribution files | 50 |

Eleven top-level maintained build targets produce 14 assemblies. The isolated quest project remains inactive.

### Framework compatibility milestones

- [x] Consolidate garage doors, shared XML ownership and conditional mod detection.
- [x] Restore Indoctrination Chamber gameplay within accepted test scope.
- [x] Reconstruct WeaponSwitch without a direct CE dependency; targeted CE/no-CE testing passed.
- [x] Correct maintained equipment restrictions and parry behavior; 19 checks passed, two deferred.
- [x] Reconstruct ShieldApparelFix; 22/22 manual regression checks passed, including save/reload and painter compatibility.
- [x] Integrate the accepted 50-file reproducible distribution into staging.
- [x] Establish independent isolated RuntimeTestRunner tooling.
- [ ] Finish essential Core lifecycle and serialization coverage; classify release blockers separately from optional edge cases.
- [ ] Investigate native allocation warnings as warranted; causation remains unestablished.

No mandatory reconstruction of functioning legacy assemblies or painter changes before release.

### Multi-Apparel Painter (completed Phase 01 milestone)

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

### Existing Content Module Restoration (Phase 01)

**Status: Framework, Core Imperialis, Angels of Death, Aspectus Imperialis, Hammer of the Imperium, Regiments of Renown, Dead Men, Scattered Sons, Talons of the Emperor and Masters of Mankind technically accepted within Phase 01 scope (10/10); all ten remotely staged.**

The Framework foundation is in place. Development now focuses on restoring and standardizing the existing content modules.

Each module will retain its independent identity wherever practical.

The exact migration order will be determined by the original dependencies and technical requirements of each module.

### Module Overview

| Module | Development Status |
| --- | --- |
| Core Imperialis | Phase 01 accepted; deferred lifecycle tests documented |
| Hammer of the Imperium | Phase 01 technically accepted with documented limitations; remote staging integration complete |
| Regiments of Renown | Phase 01 technically accepted with documented limitations; remote staging integration complete |
| Angels of Death | Phase 01 accepted; staging integrated and published |
| Aspectus Imperialis | Phase 01 technically accepted; remote staging integration complete |
| Masters of Mankind | Phase 01 technically accepted with documented limitations; remote staging integration complete |
| Scattered Sons | Phase 01 technically accepted with documented limitations; remote staging integration complete |
| Talons of the Emperor | Phase 01 technically accepted with documented limitations; remote staging integration complete |
| Dead Men | Phase 01 technically accepted with documented limitations; remote staging integration complete |
| Undying Legions | Separate post-release restoration project |

### Core Imperialis

- [x] Audit available source and dependencies; migrate Core and Mine-Extensions assemblies.
- [x] Correct Cogitator ingredient aggregation, exact consumption, progress and serialization handling; conditional patch and research checks passed within scope.
- [x] Consolidate garage door implementations and duplicate jobs/designations; six variants tested, advanced 28/29 and save/load 20/20.
- [x] Correct shared definition and sound ownership; resolve duplicate chamber localization.
- [x] Review third-party wall inheritance conflict; Vault-Tec owns the conflicting wall base. No external files changed.
- [x] Restore Chamber functionality in Framework and Core; targeted runtime regression passed.
- [x] Audit CE integration ownership and known gaps; CE conversion patches remain owned by the CE project.
- [x] Inventory textures and conditional vehicle assets; remove redundant identical cabinet textures.
- [ ] Finish essential Cogitator, Chamber, garage, equipment and parry lifecycle/save-load tests; retain untested optional paths explicitly.
- [x] Complete Core repository, build configuration, metadata and dependency standardization.
- [x] Verify minimal Framework + Core startup and targeted gameplay without CE; optional integration coverage remains separate.
- [ ] Complete original contributor and redistribution review.
- [x] Integrate the accepted Core migration into staging; collection release validation remains pending.

Core Imperialis Phase 01 acceptance is complete.

- Accepted staging baseline: `ecf6ac7`.
- Automated runtime checks: 39/39.
- In-game assertions: 20/20.
- Zero detected runtime error markers.
- Repository standardization and accepted assembly distribution integrated.

Outstanding lifecycle, optional integration and release requirements
remain documented. Functioning legacy Framework assemblies remain
unchanged unless a blocking defect is demonstrated.

### Hammer of the Imperium

**Status: Phase 01 technically accepted with documented limitations; remote staging integrated.**

- [x] Audit original source code, assemblies, content and dependencies.
- [x] Restore active trench behavior with optional Vanilla Expanded Security integration.
- [x] Retain unsupported Abhumans integration and the historical trench map generator as dormant content; defer the generator port until after release.
- [x] Standardize metadata, dependencies, native module version, folder organization and shared conditional vehicle assets.
- [x] Remove tracked IDE and build output from Source; establish text and ignore rules.
- [x] Pass migrated startup (30/30 checks, zero error markers) and a 24-item gameplay and save/reload checklist in a full mod list with Combat Extended and Vehicle Framework.
- [x] Commit technical migration and module documentation separately; integrate and publish staging.
- [ ] Update Combat Extended's GrimWorld vehicle patches for renamed turrets (GW-053).
- [ ] Resolve duplicate lascannon shot and backpack layer definitions shared with Core Imperialis.
- [ ] Validate gameplay without Combat Extended and without Vanilla Expanded Security.

Accepted technical migration: `a96bf83`; accepted technical tree: `74c9b1f`; published staging: `1b84f2a`. See [COMPATIBILITY.md](COMPATIBILITY.md) for limitations.

### Regiments of Renown

**Status: Phase 01 technically accepted with documented limitations; remote staging integrated.**

- [x] Audit original content, dependencies and shared definitions.
- [x] Restore existing regiment content, equipment and apparel functionality for RimWorld 1.7.
- [x] Give Regiments its own heavy stubber round so Core Imperialis' round is no longer overridden.
- [x] Standardize metadata (including the Vanilla Expanded Framework dependency), native module version, Common textures and text and ignore rules.
- [x] Pass migrated startup (34/34 checks, zero error markers) and a 10-item gameplay and save/reload checklist in a full mod list with Combat Extended.
- [x] Commit technical migration and module documentation separately; integrate and publish staging.
- [ ] Verify apparel painting and palette compatibility.
- [ ] Add Combat Extended spare-ammunition loadouts for Regiments and Hammer pawn kinds (later compatibility task after GW-053).
- [ ] Validate gameplay without Combat Extended and inspect every regiment kit in game.

Accepted technical migration: `81c9df7`; accepted technical tree: `93828a5`; published staging: `48f3dac`. See [COMPATIBILITY.md](COMPATIBILITY.md) for limitations.

### Angels of Death

**Status: Phase 01 technical acceptance and staging publication complete.**

- [x] Audit original content, source, dependencies and shared ownership.
- [x] Retire obsolete local ShieldApparel source and generated artifacts.
- [x] Standardize repository configuration and continuation metadata.
- [x] Consolidate duplicate Volkite SoundDefs into Core Imperialis.
- [x] Correct six legacy audio folder fields.
- [x] Preserve historical content and shared assets.
- [x] Validate 76 XML documents and 501 concrete definitions.
- [x] Verify representative armor, equipment and chapter palettes.
- [x] Verify shared painter, shield and Grav Damage behavior.
- [x] Complete targeted runtime and gameplay acceptance.
- [x] Integrate accepted migration into local staging.
- [x] Integrate reusable Angels diagnostics into RuntimeTestRunner.
- [x] Publish accepted staging branch; stable main remains unchanged.
- [ ] Validate enabled Combat Extended and Vehicle Framework integrations.
- [ ] Validate existing colony saves and historical runtime versions.

Accepted migration baseline: `a56ff4f`.

| Acceptance evidence | Result |
| --- | --- |
| Original runtime checks | 44/44 |
| Standardized runtime checks | 119/119 |
| In-game assertions | 93/93 |
| Tester-reported gameplay checks | 23/23 |
| Original environment integrity | 187/187 files unchanged |
| Detected automated runtime error markers | 0 |

Runtime acceptance run:
`10ba5dc491404116acce2bb3947610e0`

Reusable RuntimeTestRunner diagnostics: `e30c227`.

Manual gameplay logs were unavailable and no dedicated gameplay
save was retained. These evidence limitations remain documented.

Framework and Core runtime distributions remained unchanged.

The advanced Astartes genetics overhaul and Deathwatch deployment quest restoration are separate post-release projects.

### Aspectus Imperialis

**Status: Phase 01 technically accepted; remote staging integrated; GW-004 completed with documented limitations.**

- [x] Audit original source, assemblies, content, dependencies and shared ownership.
- [x] Retire obsolete active fireplace code and assemblies in favor of existing native hearth functionality; preserve historical versions and original history.
- [x] Standardize metadata, dependencies, native module version and active folder organization.
- [x] Validate final organized startup with and without Royalty and representative native furniture gameplay and save reload within the accepted scope.
- [x] Commit technical migration and module documentation separately; integrate into local staging.
- [x] Complete redistribution evidence review and maintainer-authorized remote staging publication; full legal clearance is not asserted.
- [ ] Complete collection-wide release compatibility validation, including deferred lifecycle and DLC cases.

Accepted technical migration: `1a3ea29`; accepted technical tree: `a44a0f8`; local acceptance staging: `1b3b212`.

Final startup: 91/91 automated checks and 66/66 in-game assertions in each Royalty configuration. Tester-reported gameplay and save checks: 22/22 native furniture, 8/8 retired-fireplace reload and 5/5 post-organization reload. See [COMPATIBILITY.md](COMPATIBILITY.md) for limitations.

### Masters of Mankind

**Status: Phase 01 technically accepted with documented limitations; remote staging integrated.**

- [x] Audit original source code and dependencies (content-only; no C# source projects to migrate).
- [x] Restore existing relic armour, set bonuses, relic weapons, research and Legion of the Damned content for RimWorld 1.7.
- [x] Verify Framework compatibility (WeaponSwitch, aura and summon components).
- [x] Add own Combat Extended compatibility patches (Combat Extended ships none) and test them with Combat Extended.
- [x] Preserve the module's package ID and definition names; fix the Starjack xenotype condition.
- [x] Standardize metadata (including the Vanilla Expanded Framework dependency), native module version, definition layout, Common textures and text and ignore rules.
- [x] Pass migrated startup (45/45 checks, zero error markers) and gameplay, Combat Extended and save/reload checklists in a full mod list.
- [x] Commit technical migration and module documentation separately; integrate and publish staging.
- [ ] Restore Rally the Legion (no pawn receives the ability since the original team's crash fix) and test its activation, effects and expiration.
- [ ] Test Vulkan's Autoforge full crafting cycle (placement, research and bills verified).
- [ ] Validate gameplay without Combat Extended.

Accepted technical migration: `6e1ce7a`; accepted technical tree: `982193c`. See [COMPATIBILITY.md](COMPATIBILITY.md) for limitations.

### Scattered Sons

**Status: Phase 01 technically accepted with documented limitations; remote staging integrated.**

- [x] Audit original source code and dependencies.
- [x] Restore existing Primarch armour, shields, swords, workbenches and research for RimWorld 1.7.
- [x] Verify rendering and equipment functionality (research, crafting, four armour sets on several body types, recolouring, set bonuses).
- [x] Verify existing Combat Extended compatibility (armour and shield values).
- [x] Preserve the module's package ID and definition names.
- [x] Move C# source out of the version folder, remove IDE and build output and sort the 1.7 definitions by type.
- [x] Preserve Primarch Assault as dormant content, including the unmerged `testing_bosses` rework, with its project prepared for the 1.7 build layout.
- [x] Standardize metadata (including the Framework and Vanilla Expanded Framework dependencies), native module version, Common textures and text and ignore rules.
- [x] Pass migrated startup (39/39 checks, zero error markers) and a 13-item gameplay and save/reload checklist in a full mod list with Combat Extended.
- [x] Commit technical migration and module documentation separately; integrate and publish staging.
- [ ] Verify the shield parry and sword combat in play.
- [ ] Validate gameplay without Combat Extended.
- [ ] Port and reactivate Primarch Assault for RimWorld 1.7 (after the initial release).

Accepted technical migration: `63be8f7`; accepted technical tree: `2c1d1a1`. See [COMPATIBILITY.md](COMPATIBILITY.md) for limitations.

### Talons of the Emperor

- [x] Establish module staging branch.
- [x] Identify missing body-independent Shield Host armor masks.
- [x] Restore missing Custodian Shield Host armor masks.
- [x] Verify restored Shield Host armor masks in-game.
- [x] Integrate the isolated texture fix into module staging.

The Shield Host painting issue has been resolved and verified in-game.

**Status: Phase 01 technically accepted with documented limitations; remote staging integrated.**

- [x] Audit original content and dependencies (content-only; no C# source).
- [x] Restore existing Custodes and Sisters of Silence content for RimWorld 1.7.
- [x] Verify armor and equipment functionality (research, workbenches, armour rendering and recolouring, Venatari jump pack).
- [x] Move the vehicles to the collection layout, loaded only with Vehicle Framework, with own sound definitions.
- [x] Add own Combat Extended vehicle patches (ammunition, las turret aiming, twin-barrel fix).
- [x] Make the Caladius armament lore-accurate and add its upgrades (placeholder art).
- [x] Standardize metadata (including the Vanilla Expanded Framework dependency), native module version, definition layout, Common textures and text and ignore rules.
- [x] Pass final migrated startup (42/42 checks, zero error markers) and gameplay and save/reload checklists in a full mod list with Combat Extended and Vehicle Framework.
- [x] Commit technical migration and module documentation separately; integrate and publish staging.
- [ ] Add Combat Extended melee values for the Executioner Greatblade.
- [ ] Validate gameplay without Combat Extended.
- [ ] Own art for the Caladius upgrade turrets.

Accepted technical migration: `dd48e92`; accepted technical tree: `2ad0665`. See [COMPATIBILITY.md](COMPATIBILITY.md) for limitations.

Advanced Custodes biological mechanics will be considered as part of the future Genetics and Constructs Framework.

### Dead Men

**Status: Phase 01 technically accepted with documented limitations; remote staging integrated.**

- [x] Audit original content and dependencies.
- [x] Restore existing Death Korps of Krieg content for RimWorld 1.7.
- [x] Verify armor, weapons and faction functionality (research, crafting, faction, raids, kits, The Last Line scenario).
- [x] Preserve the module's original package ID and definition names.
- [x] Remove the discontinued Abhumans references from the 1.7 faction.
- [x] Standardize metadata (including the Framework and Vanilla Expanded Framework dependencies), native module version, Common textures and text and ignore rules.
- [x] Pass migrated startup (37/37 checks, zero error markers) and an 11-item gameplay and save/reload checklist in a full mod list with Combat Extended.
- [x] Commit technical migration and module documentation separately; integrate and publish staging.
- [ ] Fix Combat Extended starting ammunition for The Last Line (later compatibility task after GW-053).
- [ ] Add Combat Extended spare-ammunition loadouts for Dead Men pawn kinds other than the engineer (same task).
- [ ] Validate gameplay without Combat Extended.

Accepted technical migration: `b38017c`; accepted technical tree: `db9a20a`; published staging: `d55ad18`. See [COMPATIBILITY.md](COMPATIBILITY.md) for limitations.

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

## Phase 02 - Steam Workshop Release

**Status: Version 1.0.0 released 2026-12-22**

All ten modules are in the [GrimWorld Unofficial collection](https://steamcommunity.com/sharedfiles/filedetails/?id=3860700249).

Versions, tags, package contents and the release procedure follow [RELEASING.md](RELEASING.md).

The first major public release follows Phase 01 restoration and standardization of Framework, Core Imperialis and all eight other existing content modules. Undying Legions is excluded. Publish Framework first, Core second, and dependent modules afterward, subject to individual permission and acceptance checks.

Major genetics, psychic and quest expansions will not be required for this milestone.

### Release Preparation

- [x] Complete Framework acceptance testing.
- [x] Complete content module acceptance testing.
- [ ] Resolve critical compatibility issues.
- [ ] Verify applicable redistribution permissions.
- [ ] Confirm individual module license coverage using original published licensing evidence.
- [x] Investigate outstanding Hammer of the Imperium module-specific license coverage (CC BY-NC-SA 4.0 confirmed by the maintainer; NOTICE and LICENSE added).
- [ ] Add appropriate repository-level license documentation where coverage is established.
- [ ] Complete individual contributor attribution.
- [ ] Review third-party components, retained assemblies, assets and intellectual property requirements.
- [x] Establish the dedicated GrimWorld Discord community before Workshop publication.
- [ ] Configure Discord rules, permissions, moderation, announcements, support and contributor/tester channels.
- [ ] Verify the Discord invitation and link community documentation, GitHub and Workshop pages.
- [x] Finalize README files.
- [ ] Finalize NOTICE files.
- [x] Prepare module-specific changelogs.
- [x] Prepare Workshop descriptions.
- [x] Prepare consistent Workshop preview artwork (all below the 1 MB Steam limit).
- [x] Establish version numbers (1.0.0 for every module).
- [x] Prepare release packages.
- [x] Verify clean installation procedures.
- [x] Document known limitations.

### Optional Documentation and Wiki Generation

Investigate automated player-facing documentation during Phase 02. This is an optional milestone, not a mandatory prerequisite for the initial Workshop release.

- [ ] Evaluate GitHub Pages with MkDocs and GitHub Wiki publication.
- [ ] Design a shared documentation generator for the GrimWorld collection.
- [ ] Generate module, item, equipment, research, recipe and faction reference pages from supported definitions.
- [ ] Resolve XML inheritance, conditional content loading, patches and localization where practical.
- [ ] Distinguish static definition data from behavior requiring runtime or source-code investigation.
- [ ] Maintain manually authored installation and gameplay guides separately from generated pages.
- [ ] Support version-aware documentation and source revision references.
- [ ] Validate generated links, definition references and applicable asset attribution.
- [ ] Establish automated publication following maintainer acceptance.

Existing repository Markdown remains the authoritative development documentation until an alternative has been implemented and accepted.

### Public Release

- [x] Publish the GrimWorld Framework continuation.
- [x] Publish restored content modules where permissions allow.
- [x] Create a GrimWorld Unofficial Continuation Workshop collection.
- [x] Provide GitHub source and issue tracker links.
- [ ] Verify the dedicated Discord community support channels are operational before publication.
- [ ] Establish bug reporting guidelines.
- [ ] Collect community feedback.
- [ ] Address post-release issues.

Public distribution remains subject to applicable licensing and redistribution permissions.

## Phase 03 - Remaining Legacy Code Modernization

**Status: Post-release**

After the restored collection has been released, review remaining binary-only components, their actual consumers and overlapping maintained functionality. Reconstruct or consolidate where justified and permitted, preserve original identities and gameplay, and validate migration and save compatibility. The nine current Framework legacy assemblies (including GW_ApparelRestriction) are not automatic release blockers. Prioritize actual defects during Phase 01; defer nonessential refactoring, technical debt and broad modernization until this phase.

## Phase 04 - Genetics and Constructs Framework

**Status: Post-release development**

Develop a separate GrimWorld Genetics and Constructs Framework providing reusable racial, biological, genetic and construct-control functionality. Genetics and construct control are one framework because both build on Biotech mechanics (decided 2026-12-19).

The first version is built during the Undying Legions restoration (Phase 05, shared extraction), from the generic parts of the original Necron code. See [NECRONS.md](NECRONS.md#shared-extraction-and-genetics-and-constructs).

The framework will make use of established technologies such as Biotech and, where appropriate, Humanoid Alien Races.

The objective is to avoid unnecessarily reinventing existing modding frameworks while providing the functionality required by GrimWorld-specific races and gameplay systems.

### Architectural Principles

- The Genetics and Constructs Framework will be a separate mod that requires only the main Framework and Biotech.
- The collection keeps at most three frameworks: the main Framework, Genetics and Constructs, and the Psychic Framework (decided 2026-12-19).
- The main GrimWorld Framework will not require the Genetics and Constructs Framework.
- Existing Imperial content modules should remain usable without the advanced genetics overhaul.
- Individual modules will contain their own genetic definitions and faction-specific mechanics.
- Optional genetic content will automatically load when the Genetics and Constructs Framework is active.
- Certain future modules may require the Genetics and Constructs Framework when their fundamental gameplay depends on custom racial functionality.
- External dependencies will be evaluated before implementation.
- Combat Extended compatibility will remain optional.

### Base Racial Foundation

- [ ] Investigate Humanoid Alien Races integration.
- [ ] Investigate Biotech integration.
- [ ] Determine required external dependencies.
- [ ] Establish the Genetics and Constructs Framework repository.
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
- [ ] Replace hard-wired immunity patches with 1.7 GeneDef fields where vanilla covers them.
- [ ] Provide a generic resource need configured in XML (Necron necrodermis becomes one configuration).
- [ ] Merge the gene-driven apparel allowlist with Framework's `GW_ApparelRestriction`.
- [ ] Complete initial framework testing.

The initial Genetics and Constructs Framework will focus on foundational functionality rather than a complete overhaul of every GrimWorld faction.

### Shared Construct Control

The generic part of the original Necron "Nech" system (about 60% of it) becomes shared construct control, renamed from its Necron names. Necron-only parts (Canoptek policies, Scarab and Spyder, gauss recharge, Monolith summoning) stay in Core-Necrodermis.

- [ ] Construct controller and command bandwidth.
- [ ] Losing control of constructs.
- [ ] Control groups and work modes.
- [ ] Construct command panel.
- [ ] Shared "turn a prisoner into a construct" conversion, for Necron Vekh thralls and future Adeptus Mechanicus servitors.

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

## Phase 05 - Undying Legions

**Status: Post-release restoration project; plan accepted 2026-12-19**

Restore the original GrimWorld Necron module, establish its own Necron faction core and extend it through separate optional expansions. The detailed plan, diagrams and decisions are in [NECRONS.md](NECRONS.md).

The first objective is to restore what already exists. New Necron content follows only after the restored module is complete.

Necron content follows the faction-core rule: it requires Framework, the Genetics and Constructs Framework and the new **Core-Necrodermis** faction core, and never Core Imperialis. All Necron modules support RimWorld 1.7 only; Undying Legions was never released and gets no 1.6 version.

Original repository:

https://github.com/GrimWorld-40-000/Undying-Legions

### Source and Development Audit

- [x] Inventory original source projects.
- [x] Inventory original compiled assemblies.
- [x] Inventory existing textures and assets.
- [x] Inventory existing XML definitions.
- [x] Investigate original development history.
- [x] Identify unfinished or disabled functionality.
- [x] Identify original module dependencies.
- [x] Trial-compile the original source for .NET 10 against RimWorld 1.7 (0 errors; all 128 Harmony targets exist).
- [ ] Verify original contributor attribution.
- [ ] Verify redistribution permissions.

The audit was a read-only source inspection and trial build; nothing has been run in RimWorld 1.7 yet.

### Restoration Phases

- [ ] A: Port Undying Legions to RimWorld 1.7 and .NET 10 as-is, in the standard 1.7 layout, and record today's behaviour as a gameplay checklist.
- [ ] B: Rebuild the nine binary-only Framework legacy assemblies on .NET 10 (alongside A).
- [ ] C: Move generic code into Framework and the Genetics and Constructs Framework.
- [ ] D: Establish Core-Necrodermis and split Undying Legions into a content module on top of it.
- [ ] E: Complete content: research tree, Monolith recipes, missing icons, Cryptek Arcana specialisations, kidnap conversion, the mech-to-humanlike end state per unit, and removal of the cut Destroyer and Praetorian leftovers.
- [ ] F: Freeze class and def names, add Combat Extended patches and prepare the Workshop release.

### Existing Gameplay Systems

The audit confirmed functionality related to:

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
- Necron command hierarchy (Nech construct control).
- Custom faction and raid behavior.
- Mindshackle artifacts.
- Transdimensional mechanics.

Their runtime behaviour must still be verified in RimWorld 1.7 during Phase A.

### Compatibility and Release

- [ ] Verify Genetics and Constructs Framework and Core-Necrodermis integration.
- [ ] Verify save and load functionality.
- [ ] Verify existing combat and equipment systems.
- [ ] Add Combat Extended compatibility inside the module, behind a CE check.
- [ ] Complete regression testing.
- [ ] Document known limitations.
- [ ] Prepare an initial public release where permissions allow.

### Necron Expansions

After the Undying Legions release, Necron content grows through separate optional modules, each shipping as its art becomes available. See [NECRONS.md](NECRONS.md) for units, waves and designs.

- [ ] Necron vehicles inside Undying Legions and Core-Necrodermis (optional Vehicle Framework folders); can start once Core-Necrodermis exists.
- [ ] Aspectus Necrontyr: Necron construction and decor set on Framework only; can start at any time.
- [ ] Destroyer Cult: Destroyer units and the Destroyer madness mechanic.
- [ ] Canoptek Court: new Canoptek constructs under Cryptek command.
- [ ] Tomb questline: optional endgame where an awakened tomb spawns a new dynasty that the colony must survive or, under a Necron noble, take over (module name open).

Art production is deferred until artists are available. Vanilla placeholders are used only in test builds.

## Phase 06 - Advanced Genetics and Biological Overhauls

**Status: Concept**

Expand the Genetics and Constructs Framework beyond its initial racial foundation and introduce deeper faction-specific biological gameplay.

Genetic content will be maintained within the respective content modules and automatically activated when the Genetics and Constructs Framework is detected.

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
- [ ] Establish optional Genetics and Constructs Framework integration.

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
- [ ] Integrate innate Blank traits with the Genetics and Constructs Framework.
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

## Phase 08 - Legacy Quest System Restoration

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

- [ ] Investigate integration with the Genetics and Constructs Framework.
- [ ] Investigate genetic lineage-based quest eligibility.
- [ ] Investigate chapter-specific deployment opportunities.
- [ ] Investigate additional faction-specific missions.
- [ ] Determine whether the quest system belongs in the Framework or its respective content modules.
- [ ] Complete compatibility and regression testing before reactivation.

Original contributor: **Eridanus22**

This project is not a requirement for the initial Steam Workshop release.

## Phase 09 - Further Faction and Gameplay Expansions

**Status: Long-term development**

Following restoration of the existing collection and establishment of the additional frameworks, further expansions may be considered.

### Potential Content Expansions

- Additional Space Marine chapters.
- Additional Imperial Guard regiments.
- Expanded Death Korps of Krieg content.
- Additional Custodes content.
- Expanded Chaos content.
- Further Necron content beyond the expansions planned in Phase 05 ([NECRONS.md](NECRONS.md)).
- New Xenos factions.
- Additional weapons and equipment.
- New apparel and armor.
- Additional faction structures.
- Faction-specific research.
- Additional faction-specific abilities.

### Conditional future module: Adeptus Mechanicus

Adeptus Mechanicus is a conditional future faction module, to be considered after Undying Legions (Necrons). Development depends on recruiting volunteer artists and applicable permissions. No repository, implementation scope or release date is committed. Framework and Core Imperialis would be required; other dependencies remain to be evaluated. It is not part of Phase 01 restoration or Phase 02 release.

Servitors would use the shared construct control of the Genetics and Constructs Framework, including a research-gated prisoner option to turn a prisoner into a servitor (idea recorded 2026-12-19), the same shared conversion that Undying Legions uses for Vekh thralls.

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

The main Framework will remain the technical foundation for the GrimWorld collection.

Framework remains independently loadable with Harmony. Core Imperialis requires Framework and Vanilla Expanded Framework. Every other Imperial GrimWorld content module must explicitly declare both Framework and Core Imperialis as dependencies; additional dependencies are declared only where required. Framework owns reusable technical infrastructure and generic gameplay systems; Core owns shared Imperial content and definitions; faction modules own faction-specific content. Optional integrations must be conditionally loaded. This is the target architecture; existing module metadata is standardized during its migration.

### Faction Cores

Core Imperialis is Imperium-only. Each non-Imperial race gets its own faction core instead of a shared xenos core (decided 2026-12-18), and its content modules require Framework and that faction core rather than Core Imperialis. The first is **Core-Necrodermis** for the Necrons (Phase 05), which holds Necron-wide code, base definitions, shared textures and Necron vehicle infrastructure. A future Core-Chaos is planned for Chaos modules; Sabbat's Blight and the future Chaos Space Marines module keep Core Imperialis as an exception because they build on Imperial definitions.

### Genetics and Constructs Framework

A separate framework providing:

- Shared racial utilities.
- Biotech integration.
- HAR integration where appropriate.
- Shared construct control: controller and bandwidth, control groups, work modes and the command panel.
- Prisoner-to-construct conversion.
- Custom anatomy and physiology.
- Genetic progression.
- Organ implantation and maturation.
- Genetic material harvesting.
- Other reusable biological functionality.

Individual content modules will provide their own race-specific and faction-specific definitions.

Genetic content will be conditionally loaded when the Genetics and Constructs Framework is active.

Certain modules, including the planned Undying Legions continuation, may require foundational Genetics and Constructs Framework functionality from their initial release.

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

| Module | Main Framework | Core Imperialis | Genetics and Constructs Framework | Psychic Framework |
| --- | --- | --- | --- | --- |
| Core Imperialis | Required | — | Optional integration | Optional integration |
| Hammer of the Imperium | Required | Required | As applicable | Optional integration |
| Regiments of Renown | Required | Required | As applicable | As applicable |
| Angels of Death | Required | Required | Optional integration | Optional integration |
| Aspectus Imperialis | Required | Required | To be evaluated | To be evaluated |
| Masters of Mankind | Required | Required | To be evaluated | To be evaluated |
| Scattered Sons | Required | Required | To be evaluated | To be evaluated |
| Talons of the Emperor | Required | Required | Optional integration | As applicable |
| Dead Men | Required | Required | As applicable | As applicable |
| Undying Legions | Required | — (Core-Necrodermis instead) | Required | Optional integration |
| Core-Necrodermis (planned) | Required | — | Required | To be evaluated |
| Necron expansions (planned) | Required | — (Core-Necrodermis instead) | Required | To be evaluated |
| Aspectus Necrontyr (planned) | Required | — | — | — |
| Adeptus Mechanicus (conditional) | Required | Required | To be evaluated | To be evaluated |

Framework and Core Imperialis are mandatory for all other Imperial content modules; Necron modules use Core-Necrodermis instead (see [NECRONS.md](NECRONS.md#module-architecture)). The future Genetics and Psychic columns describe intended integration, not current implemented dependencies.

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

Review existing CE compatibility during module restoration. CE conversion patch ownership remains upstream; do not duplicate or take over those patches. Test the supported non-CE baseline and document observed CE limitations. Combat Extended supports RimWorld 1.7; outstanding compatibility issues are specific to individual GrimWorld modules.

More extensive compatibility improvements and balancing may continue after the initial release.

For most existing modules, compatibility patches are currently maintained by the Combat Extended team. Native GrimWorld-maintained Combat Extended support may be introduced in the future through optional, conditional integrations. Such integrations must avoid duplicating or conflicting with upstream patches. Native support is not a prerequisite for the Phase 02 Steam Workshop release.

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

## Repository and File Structure Standard

Apply this standard during Phase 01, adapting it to each module's actual content. Do not create empty directories or relocate historical files merely for consistency.

```text
Module/
├── About/                  # Metadata, preview and mod icon references
├── Common/                 # Version-independent content, where applicable
│   ├── Defs/
│   ├── Patches/
│   ├── Textures/
│   ├── Sounds/
│   └── Languages/
├── 1.5/                    # Historical distribution, if present
├── 1.6/                    # Historical distribution, if present
├── 1.7/
│   ├── Assemblies/
│   ├── Defs/
│   ├── Patches/
│   └── Mods/               # Conditional integrations, where applicable
├── Source/                 # Available C# projects and build configuration
├── LoadFolders.xml
├── .gitignore
├── .gitattributes
├── README.md
├── ROADMAP.md
├── BUILDING.md             # Where source projects exist
├── LICENSE                 # Applicable verified license text
└── NOTICE.md               # Attribution and component notices
```

- Inventory actual load folders before moving files. Existing root-level shared assets may remain when appropriate.
- Share version-independent resources only when all intended versions resolve the same content correctly. Preserve historical distributions and load behavior.
- Group definitions, textures, sounds and translations by responsibility; remove duplicates only after verifying ownership, references and inherited behavior.
- Keep version-specific assemblies, definitions and conditional integrations isolated. Update LoadFolders.xml and validate actual loading and asset resolution after moves.
- Preserve package IDs, defNames, XML references, serialized keys, balance and original attribution. Do not combine reorganizations with unnecessary gameplay changes.
- Standardize SDK-style projects, build entry points, generated output, Git ignore rules and line endings where applicable. Do not bundle game or Harmony assemblies or commit bin/obj/IDE outputs.
- Preserve existing licenses and notices; do not assume identical licensing across repositories.
- Use a dedicated branch for implementation, validate changed functionality, commit source and distribution separately, and integrate into staging. Keep main for tested releases.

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

New features should be developed independently and integrated into staging before becoming part of a stable release. Use one combined commit/publish/integrate operation after testing where practical, keeping source and distribution commits separate. Avoid repetitive acceptance procedures; investigate specific failures.

Urgent production fixes may originate from main and should subsequently be integrated back into staging.

### Task Workflow and Documentation

Each distinct development task follows four stages:

1. Investigation.
2. Implementation.
3. Build and validation.
4. Commit and integration.

Use the task naming convention:

`Module - Type: Task - Step 01: Action`

Reset the step counter for each distinct task. Historical
migration checkpoint numbering remains preserved.

The Development Board Status is updated at task start and development-stage transitions (Investigation, Implementation, Validation, Integration, Blocked or completion), including returns to an earlier stage. The Current Step field is updated at development-stage transitions and when stopping development for the day with an unfinished task, to record the exact resume checkpoint. Individual executable steps are tracked locally in execution evidence and handovers; they do not trigger routine Project updates. Acceptance and release readiness remain independent. Repository commits and publication are scoped to validated changes, not individual numbered steps.

Independent documentation work uses `docs/*` branches and isolated Git worktrees where needed to preserve the primary staging checkout. Public main documentation may be updated without promoting runtime changes. Preview integration of main documentation ancestry into staging and preserve both histories; never merge staging runtime into main merely to synchronize documentation. Establish repository-scoped UTF-8/LF rules before maintained edits, preserve historical bytes and binaries, and normalize only explicitly affected paths. After integration, the primary local checkout uses staging where it exists, otherwise main, to expose the most up-to-date development code. Do not start runtime testing from an incomplete documentation checkout.

Before editing maintained text, inspect repository-scoped Git configuration, committed blobs and effective attributes. Maintain UTF-8/LF for C#, project files, XML, JSON, Markdown, licenses, scripts and Git configuration as appropriate; explicitly use CRLF only for Windows scripts that require it. Scope new rules to maintained paths, accept legitimate CRLF checkout equivalents, preserve existing historical and binary bytes and do not renormalize unrelated runtime or generated content. Verify affected paths with `git check-attr` and `git ls-files --eol`. Establish or extend rules for existing runtime files only within the relevant maintenance scope and targeted integrity validation; never use blanket renormalization.

Review and synchronize Framework central documentation after
every completed module update. Record accepted baselines,
shared ownership, validation scope and deferred limitations.

Use verified Bash-based documentation edits and preserve
backups. Documentation-only changes do not require rebuilding
or retesting unchanged runtime distributions.

### Targeted Validation

Targeted validation is the default across the GrimWorld development workflow. Validate changed functionality, affected dependencies and consumers, relevant regression risks, and applicable integrity requirements.

Reuse previously accepted evidence unless subsequent changes affect its scope. Avoid repeatedly validating unrelated modules, historical artifacts, project items or already accepted functionality.

- Source changes: validate affected projects and relevant gameplay.
- XML changes: validate modified definitions, references and consumers.
- Asset changes: validate affected resources and rendering behavior.
- Documentation changes: validate accuracy and the relevant Git diff.
- GitHub administration: validate affected task identities, modified fields and issue states.
- Build and integration changes: validate affected targets, accepted revisions and relevant distribution integrity.
- Recovery changes: validate affected recovery guarantees, objects, snapshots and references.

Comprehensive validation is reserved for new baselines, broad architectural changes, demonstrated regressions or integrity failures, and final release acceptance.

Targeted validation does not waive applicable safety requirements, recovery guarantees, protected distribution integrity or acceptance criteria. Expand the validation scope when investigation identifies additional affected functionality.

### Future Development Infrastructure

- [ ] Establish consistent branching across repositories.
- [x] Establish release versioning conventions ([RELEASING.md](RELEASING.md)).
- [ ] Establish GitHub issue reporting templates.
- [ ] Establish contributor documentation.
- [x] Establish Framework build verification and isolated runtime diagnostics; extend as needed.
- [ ] Investigate automated XML validation.
- [ ] Investigate automated release packaging.
- [ ] Establish consistent module changelogs.
- [ ] Establish development and release testing procedures.

### Development Tooling Backlog

GW-004 is complete. GW-051 reconciles documentation and branch history before GW-005. Six Phase 01 modules remain awaiting technical migration; consult the Development Board for current task status.

- [x] RuntimeTestRunner - Feature: Incremental Recovery Backups (GW-047).
- [x] RuntimeTestRunner - Maintenance: Historical Backup Storage Reclamation.
- [ ] RuntimeTestRunner - Feature: Automatic Artifact Cleanup (GW-032; deferred).

GW-032 automatic artifact cleanup remains deferred until the remaining Phase 01 module migrations are completed. Its approved retention policy requires both expiration conditions: keep at least the latest three successful recovery references and a minimum age of seven days before expiration. Keep the latest three previous verified build recovery distributions. Cleanup of successful-run caches and verified temporary compilation outputs must follow successful operations and verified ownership. Failed/interrupted runs, explicit pins, acceptance evidence, protected distributions, historical versions and unknown artifacts remain protected. Require dependency-aware preview, explicit review for manual retirement, and safe retirement of obsolete synthetic fixtures without losing authoritative evidence. No automatic expiration or object garbage collection is implemented. The one-time historical reclamation is an explicit exception for the approved redundant payloads only, including failed-run payload copies; it does not change this policy.

- [ ] RuntimeTestRunner - Feature: Local Test Results Database and Reporting (GW-048).

GW-048 Local Test Results Database and Reporting is deferred until after Phase 02 (Phase 03 or later). Design a mod-independent, local, rebuildable SQLite index with tracked schema/migrations/importers, configurable storage and evidence locations, portable relative references, and optional reporting. Support independent collections, modules, game versions, profiles, assertions, logs, Harmony expectations, Git revisions and distribution digests. Preserve authoritative acceptance evidence independently of the index and disposable synthetic fixtures. Support dependency-aware manual retirement, distinguish intentional retirement from missing/corrupt evidence, and rebuild the index from retained records. Permanent tests must not depend on old synthetic directories.

Additional proposed tooling improvements:

- [ ] Development Tools - Feature: Temporary Build Artifact Retention.
- [ ] Development Tools - Feature: Git-aware Content Integrity Verification.
- [ ] RuntimeTestRunner - Feature: Reusable Isolated Gameplay Sessions.

Preserve acceptance reports, failed-run evidence, required
recovery backups, historical content and accepted distributions.

Distinguish raw filesystem checksums from Git blob and tree
identity when validating branch integration.

Improve isolated manual gameplay log collection before relying
on manual runtime error classification.

The remaining unchecked tooling improvements are not yet implemented.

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

AI-assisted tools are used during development, including code analysis, troubleshooting, implementation assistance, documentation and testing.

All changes remain subject to maintainer review and appropriate validation. The maintainer remains responsible for development decisions and published releases.

AI assistance does not alter the ownership or attribution of original contributions.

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
