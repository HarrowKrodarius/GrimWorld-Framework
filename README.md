# GrimWorld 40,000 - Framework [Unofficial Continuation]

For the most up-to-date information regarding migration progress, planned features, compatibility fixes, known issues and upcoming development, please consult the [GrimWorld Development Board](https://github.com/users/HarrowKrodarius/projects/2). The development board is the primary source for current development status across the GrimWorld collection.

![GrimWorld Framework - Unofficial Continuation](About/Preview.png)

![RimWorld](https://img.shields.io/badge/RimWorld-1.7-orange)
![Version](https://img.shields.io/badge/Version-1.0.0-blue)
![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)
![Status](https://img.shields.io/badge/Status-Active_Development-green)
![Continuation](https://img.shields.io/badge/Continuation-Unofficial-yellow)
![License](https://img.shields.io/badge/License-CC_BY--NC--SA_4.0-lightgrey)

## About

GrimWorld Framework provides the shared technical foundation for the GrimWorld 40,000 collection of RimWorld mods. It contains reusable gameplay systems, equipment functionality, rendering utilities and other components used by the individual content modules.

This is an independently maintained, unofficial continuation by **Harrow Krodarius**, based on the original publicly available GrimWorld Framework source code.

What began as an effort to restore armor rendering in RimWorld 1.7 has grown into a broader project to restore, maintain and eventually expand the GrimWorld collection.

The continuation focuses on preserving existing functionality, resolving compatibility issues, improving maintainability and supporting future RimWorld versions where technically feasible.

New features are introduced without unnecessarily replacing working original systems or forcing additional dependencies on players.

The initial development priority is restoring the existing GrimWorld collection before introducing major new gameplay systems or faction expansions.

## Supported Versions

| RimWorld Version | Status |
| --- | --- |
| 1.7 | Current development target; released as version 1.0.0 |
| 1.6 and earlier | Historical files retained; not actively maintained |
| Future versions | Planned on a best-effort basis |

## Framework Systems

The Framework includes the original shared systems used by GrimWorld content modules.

| System | Purpose |
| --- | --- |
| Equipment and apparel | Shared equipment mechanics, set bonuses, weapon stances and customization |
| Combat | Projectile chaining, shield parrying, explosive jumps and psychic damage utilities |
| Health and abilities | Hediff auras and supporting gameplay components |
| Production | Auto-fabrication benches, chamber mechanics and crafting/item limits |
| Rulers and utilities | Shared ruler systems and miscellaneous gameplay functionality |
| Rendering | Three-color apparel masking, pattern selection and material management |

These systems are retained as part of the migration. Inclusion in this table does not mean that every system has completed RimWorld 1.7 runtime testing.

The original legacy quest system is preserved separately and is currently inactive.

## Changes in This Continuation

### RimWorld 1.7 and .NET 10 Migration

- Migrated all 11 original available C# projects to SDK-style projects targeting .NET 10, including the isolated quest project.
- Updated game, rendering and Harmony assembly references for RimWorld 1.7.
- Standardized active assembly build output to `1.7/Assemblies/`.
- Prevented referenced game libraries from being copied into the distribution.
- Removed the bundled Harmony assembly from the 1.7 distribution in favor of the official Harmony dependency.
- Preserved historical version directories.
- Preserved the original package ID to minimize disruption to dependent modules.
- Improved project organization and maintainability.
- Separated inactive legacy functionality from the active distribution.

### Rendering and Compatibility

- Replaced the apparel painter's legacy Unity AssetBundle shader path with a native Waylith implementation.
- Ported the original three-channel color masking behavior to GLSL.
- Registered the shader through native `ShaderDef` and `ShaderTypeDef` XML definitions.
- Restored apparel rendering and color customization in RimWorld 1.7.
- Removed the migrated painter's dependency on the legacy Unity shader AssetBundle.
- Corrected pattern thumbnail texture selection to use the reference body type used by mask discovery.
- Improved rendering resource management.

The native shader implementation is stored under `1.7/Shaders/Map/`, with its definitions under `1.7/Defs/`.

Shader source can be inspected, modified and maintained independently of the C# assemblies.

### Legacy Components and Source Transparency

The active RimWorld 1.7 distribution contains 23 DLLs and 50 total assembly-directory files.

| Assembly category | Count |
| --- | ---: |
| Maintained original source projects | 10 |
| Reconstructed components (ExplosiveJump, GarageDoors, WeaponSwitch, ShieldApparelFix) | 4 |
| Retained original legacy assemblies | 9 |
| **Total active DLLs** | **23** |
| Isolated migrated quest project | 1 |

Working legacy assemblies remain unchanged during the existing module migrations unless they cause a release-blocking defect. General modernization is planned for Phase 03, after the initial collection release. Source availability and redistribution clearance are not claimed for every historical assembly.

### Shared Gameplay Compatibility

- Reconstructed and consolidated garage door functionality, preserving original namespaces, jobs and serialized state. Core owns garage buildings; Framework owns reusable jobs and designations. Six variants and 20 save/load checks passed; actual vehicle passage and additional lifecycle paths remain untested.
- Corrected conditional mod detection and shared XML ownership. Existing `Logic="All"` behavior has not been implemented; current matching remains OR-based.
- Restored Indoctrination Chamber processing, eligibility, transport and release safeguards, shared definitions and localization. Natural completion, canceled transport and occupied destruction remain follow-up tests.
- Reconstructed WeaponSwitch without a direct Combat Extended assembly reference. Targeted startup and gameplay tests passed with and without CE in the tested setup; exceptional and optional paths remain unverified.
- Corrected maintained equipment restriction and shield parry handling; 19 gameplay checks passed, two deferred. Dedicated persistence and cooldown serialization remain to be verified.
- Reconstructed ShieldApparelFix, replacing periodic apparel refresh with draft-state graphics invalidation while preserving original shield visibility. All 22 manual regression checks passed, including painter compatibility, combat and dedicated save/reload.

The ShieldApparel change is integrated into staging. All 50 distribution files reproduced byte-for-byte in the current development environment. The existing painter remains unchanged by this reconstruction.

The independent RuntimeTestRunner supports isolated startup and registration checks. It is development tooling, not a player dependency or part of the production distribution.

#### ExplosiveJump

`ExplosiveJump` was reconstructed as a maintainable C# project because its original source project was not available in the upstream repository.

The reconstruction preserves the intended explosive landing functionality and introduces defensive handling of landing context.

The project has successfully compiled against RimWorld 1.7 and .NET 10.

Normal explosive jump gameplay and midflight save/load have both passed in-game testing.

Original component attribution and applicable redistribution permissions will be reviewed before public release.

#### Inactive Legacy Quest System

The original `eridanus_quests` project has also been migrated to .NET 10, but is intentionally excluded from the active RimWorld 1.7 distribution.

Originally developed by Eridanus22 and distributed with RimWorld 1.5, this component provided functionality for:

- Player parent-faction affiliations.
- Scenario-based parent-faction selection.
- Faction-specific quest eligibility.
- Temporary Deathwatch deployments.
- Deployment survival and casualty calculations.
- Combat experience rewards.
- Returning deployed colonists and casualties.

The associated parent-faction scenario definition was disabled in RimWorld 1.6. The inspected module definitions only contain active references to the original Deathwatch quest in Angels of Death 1.5.

Source inspection also identified unfinished functionality and several potential logic, initialization and serialization issues.

The migrated source code and original development history are preserved for potential future restoration.

The project remains independently compilable, with build output directed to its project-local `bin/` directory rather than the active Framework assembly directory.

The original quest source project is located under:

`Source/Quests/eridanus_quests/`

Restoration of the parent-faction system and Deathwatch deployment quests is included in the long-term development roadmap.

This functionality is not required for the initial public release.

### Apparel Painter Improvements

The original individual item painter has been retained, with an additional multi-apparel interface for equipped paintable apparel.

- Live full-pawn preview with four-direction rotation.
- General and individual apparel color customization.
- Individual apparel pattern selection.
- Chapter presets and shared custom palettes.
- Apparel palette preview thumbnails.
- Custom palette deletion with confirmation.
- Independent pending customization with Save All and Revert All.
- Reusable thumbnail materials and preview resource cleanup.

Left-click the **Color Apparel** gizmo to open the multi-apparel painter, or right-click it to access the original individual item menu.

Supported unequipped apparel can still be painted through the original interface.

The multi-apparel painter has successfully passed in-game acceptance testing and has been integrated into the 1.7 migration branch.

### Apparel Mask Resolution Fixes

Several inherited defects in the original apparel painter were
identified during compatibility testing.

- Centralized body-type and rotation resolution.
- Corrected mask discovery caching to respect lookup parameters.
- Corrected clipboard mask resolution for apparel.
- Prevented invalid mask selection when no variants are available.
- Prevented destruction of shared game-managed texture assets.
- Preserved the original texture resolution rules.

Basic apparel painting regression testing has passed.
The investigation also identified missing Custodian Shield Host
armor mask textures in Talons of the Emperor.

The missing textures have been restored in Talons of the Emperor and successfully verified in-game.

### Documentation and Repository Maintenance

- Added XML documentation and explanatory comments across migrated source code.
- Improved code organization and documented compatibility-related implementation decisions.
- Updated mod metadata and supported version declarations.
- Updated dependency declarations and preview artwork.
- Established an independent continuation repository while retaining original development history.
- Added licensing and attribution documentation.
- Identified inactive and unfinished legacy functionality for potential future restoration.
- Prepared a collection-wide [development roadmap](ROADMAP.md).
- Established a centralized [module directory](MODULES.md) containing repository links and migration statuses.
- Established a centralized [mod compatibility list](COMPATIBILITY.md) covering confirmed third-party compatibility and known conflicts across the GrimWorld collection.
- Centralized MSBuild properties and replaced internal DLL references with project references.
- Added a unified build script and verified repeatable active DLL output.
- Documented legacy assembly dependencies and inherited garage door duplication in [ASSEMBLIES.md](ASSEMBLIES.md).

## Requirements and Installation

### Required

- RimWorld 1.7.
- [Harmony (Steam Workshop)](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077).
- [Harmony source repository](https://github.com/pardeike/HarmonyRimWorld).

Combat Extended and Vanilla Expanded Framework are not mandatory Framework dependencies.

Combat Extended supports RimWorld 1.7. GrimWorld content is covered by the Combat Extended team's own patches and by GrimWorld patches inside each module. See [COMPATIBILITY.md](COMPATIBILITY.md) for supported modules and current limitations.

Individual content modules may have their own requirements.

Framework remains independently loadable with Harmony. Core Imperialis requires Framework and Vanilla Expanded Framework. Every other GrimWorld content module must explicitly declare both Framework and Core Imperialis as dependencies; additional dependencies are declared only where required. Framework owns reusable technical infrastructure and generic gameplay systems; Core owns shared Imperial content and definitions; faction modules own faction-specific content. Optional integrations must be conditionally loaded. This is the target architecture; existing module metadata is standardized during its migration.

Future Genetics and Psychic Frameworks will be developed as separate components and will not be mandatory dependencies of the main GrimWorld Framework.

### Manual Installation

1. Obtain a compatible repository revision or release containing the required compiled assemblies and resources.
2. Place the Framework folder inside the RimWorld `Mods` directory.
3. Install Harmony separately and load it before the Framework.
4. Disable the original GrimWorld Framework and any other replacement using the same package ID.
5. Enable this continuation and the compatible content modules you wish to use.

### Steam Workshop

Subscribe to [GrimWorld Framework on the Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3860692860) and its required items, or get all modules from the [GrimWorld Unofficial collection](https://steamcommunity.com/sharedfiles/filedetails/?id=3860700249). Questions and feedback are welcome on our [Discord server](https://discord.gg/us55kPb4YE).

The original Undying Legions module is not part of the collection; new Necrons are planned and built from scratch (see the [Necron roadmap](NECRONS.md)). See [CHANGELOG.md](CHANGELOG.md) for what is in version 1.0.0 and [RELEASING.md](RELEASING.md) for how releases are made.

#### Known limitations of version 1.0.0

- Saves made with the original 1.6 versions should load. Keep a backup before you switch.
- With Hammer of the Imperium active, lascannons do less damage than intended (GW-056). Planned for an update after the release.
- The original parent-faction and Deathwatch quests are not active.

## Compatibility

The original package ID is retained:

`Grimworld.Framework`

**Do not enable multiple Framework distributions with the same package ID simultaneously.**

Maintaining this package ID allows dependent modules to recognize the continuation without requiring unnecessary dependency changes.

| Component | Current Status |
| --- | --- |
| Harmony | Required external dependency |
| Core Framework projects | Migrated and compiled |
| Native apparel rendering | Demonstrated working in-game |
| Original apparel painter | Retained |
| Multi-apparel painter | Implemented; acceptance testing passed |
| ExplosiveJump | Reconstructed; normal gameplay and midflight save/load passed |
| Legacy gameplay assemblies | Nine retained; targeted consumer testing during migration, general modernization after release |
| Garage doors | Consolidated; six variants and save/load tested within accepted scope |
| Indoctrination Chamber | Reconstructed and tested within accepted scope; lifecycle follow-up pending |
| WeaponSwitch | Reconstructed; targeted CE/no-CE tests passed |
| ShieldApparelFix | Reconstructed; 22/22 gameplay regression tests passed |
| Shield parry, equipped auras and settings persistence | Basic in-game tests passed |
| Vulkan's Autoforge | Placement verified; research and bills verified with Masters of Mankind; full crafting cycle not yet tested |
| Legacy quest system | Migrated but intentionally inactive |
| Existing GrimWorld content modules | Individual migration and testing required |
| Combat Extended | Optional; compatible with most modules through CE-maintained patches, with module-specific limitations |
| Vanilla Expanded Framework | Optional; compatibility testing required |
| Genetics and Constructs Framework | Planned separate framework |
| Psychic Framework | Planned separate framework |

Existing saves and mod combinations cannot be guaranteed to work.

Back up saves before replacing the Framework, removing components or updating game versions.

Updating the Framework alone does not automatically migrate all dependent modules.

### Third-Party Mod Compatibility

A centralized compatibility list is maintained for the entire GrimWorld collection:

**[View the GrimWorld Mod Compatibility List](COMPATIBILITY.md)**

The list documents confirmed compatibility, known conflicts, affected modules and functionality, and any additional compatibility patch requirements.

Compatibility is assessed within the specified scope. A mod being compatible with one GrimWorld module does not automatically establish compatibility with the entire collection.

Mods not included in the list are considered untested, not necessarily incompatible.

## GrimWorld Collection Repositories

The unofficial continuation encompasses the existing GrimWorld
collection, with each module maintained in its own repository.

The collection currently consists of 11 repositories, with two
additional frameworks planned for future development. A conditional future
Adeptus Mechanicus module is listed separately and is not an existing repository.

**[View the complete GrimWorld Module List](MODULES.md)**

The module list contains:

- All existing GrimWorld modules.
- Original and continuation repository links.
- Individual module descriptions.
- Current migration and development statuses.
- Planned additional frameworks and conditional future modules.

Individual modules retain their original identities, package IDs
and dependency relationships wherever technically possible.

For development priorities, see [ROADMAP.md](ROADMAP.md).

For confirmed third-party compatibility, see
[COMPATIBILITY.md](COMPATIBILITY.md).

## Central Development Project

The public [GrimWorld Development Project](https://github.com/users/HarrowKrodarius/projects/2) is the central development tracker for the entire unofficial continuation.

It covers all 11 existing GrimWorld module repositories, the independent RuntimeTestRunner and the shared GitHub community infrastructure repository.

Development stages, task types, priorities, acceptance and release readiness are tracked independently.

Community reports enter Needs Triage. Maintainer-approved work proceeds through investigation, implementation, validation and integration. Closing an issue or merging a pull request does not automatically establish technical acceptance.

The project includes nine dedicated development, roadmap, compatibility, community reporting and release readiness views.

The project tracks development progress. Released versions are listed in the `CHANGELOG.md` of each module.

## Development Status and Roadmap

Framework staging incorporates the maintained equipment, parry, garage, chamber, WeaponSwitch and ShieldApparel corrections. Framework, Core Imperialis, Angels of Death, Aspectus Imperialis, Hammer of the Imperium, Regiments of Renown, Dead Men, Scattered Sons, Talons of the Emperor and Masters of Mankind have completed technical acceptance within their documented Phase 01 scopes. All ten primary modules are technically accepted and remotely staged. The December 15, 2026 accepted Framework baseline is `5b5aad5349ef36645f0400eeaaac29e8d051106d`. The unified build produces 14 maintained DLLs through 11 top-level projects and preserves nine legacy DLLs. All 50 distribution files reproduced exactly with SDK 10.0.400 on the current machine. Seven existing unused-member warnings remain; there were no build errors.

The isolated legacy quest project compiles independently and is not distributed in the active assembly directory.

Targeted standalone and Framework + Core startup, rendering, equipment and gameplay testing has passed within the documented scopes. This does not establish full module, historical-save or CE compatibility. Native allocation warnings observed during full-mod shutdown remain unattributed; not all startup errors have an independently matched pre-change baseline.

### Accepted Collection Baselines

| Module | Accepted baseline | Status |
| --- | --- | --- |
| Framework | `4aaeb29` | Phase 01 foundation accepted |
| Core Imperialis | `ecf6ac7` | Migration and standardization accepted |
| Angels of Death | `a56ff4f` | Technical acceptance and remote staging integration complete |
| Aspectus Imperialis | `1a3ea29` | Phase 01 technically accepted; remote staging integration complete |
| Hammer of the Imperium | `a96bf83` | Phase 01 technically accepted with documented limitations; remote staging integration complete |
| Regiments of Renown | `81c9df7` | Phase 01 technically accepted with documented limitations; remote staging integration complete |
| Dead Men | `b38017c` | Phase 01 technically accepted with documented limitations; remote staging integration complete |
| Scattered Sons | `63be8f7` | Phase 01 technically accepted with documented limitations; remote staging integration complete |
| Talons of the Emperor | `dd48e92` | Phase 01 technically accepted with documented limitations; remote staging integration complete |
| Masters of Mankind | `6e1ce7a` | Phase 01 technically accepted with documented limitations; remote staging integration complete |
| RuntimeTestRunner | `53b8b95` | Incremental recovery backups accepted; staging published |

Angels of Death passed 119/119 automated runtime checks,
93/93 in-game assertions and 23/23 tester-reported gameplay
checks. All 187 original environment files remained unchanged.

Framework and Core runtime distributions remained unchanged
throughout Angels acceptance.

Manual gameplay logs were unavailable and no dedicated gameplay
save was retained. Combat Extended, Vehicle Framework and
historical save compatibility remain outside the accepted scope.

The accepted Angels migration is published on GitHub staging. Stable main and Steam Workshop release status remain unchanged.


### Aspectus Imperialis acceptance (GW-004)

Aspectus Imperialis is a content-only RimWorld 1.7 module requiring Framework and Core Imperialis. Obsolete local fireplace code and assemblies were retired after native hearth overlays and the absence of active consumers were verified. Historical versions and original history remain preserved. The organized active content uses Common textures, typed definition folders and conditional Royalty loading; 189 textures and 13 relocated XML files retained their original bytes.

- Technical migration: `1a3ea299891c566f496a5c4c4e62e908cc6e05c9`.
- Accepted technical tree: `a44a0f8d341345f2b15c9ca88af204c0f232c310`.
- Local documentation/staging baseline at acceptance: `1b3b2129e4b9b4fa3caeadf2d8dfe9258eccde20`.
- Final organized startup: 91/91 automated checks and 66/66 in-game assertions in each of the Royalty-enabled and Royalty-disabled configurations.
- Representative native furniture gameplay: 22/22 tester-reported checks; final retired-fireplace save reload: 8/8; post-organization existing save load/resave/reload: 5/5.

Framework and Core accepted runtime distributions, original configuration and saves, protected directories and recovery evidence were preserved. Broader compatibility and licensing remain separate release requirements. Aspectus staging was published at `8d70b1f8a6952368b9a2418f58674aabdbc5e0dd` before this documentation follow-up; stable main and Workshop release remain unchanged. See [COMPATIBILITY.md](COMPATIBILITY.md).

### Hammer of the Imperium acceptance (GW-005)

Hammer of the Imperium is a content-only RimWorld 1.7 module requiring Vanilla Expanded Framework, Framework and Core Imperialis, with optional Vehicle Framework and Vanilla Expanded Security integration. The obsolete Security trench component was replaced with Security's current building extension, and the native trench slow aura ticks again. Unsupported Abhumans integration and the historical eridanus_trenches map generator are retained unchanged in 1.7/Dormant. Active content uses typed definition folders, Common textures and a shared conditional Common/Mods/Vehicles folder; 37 definition files, 384 textures and 188 vehicle assets were relocated byte-identically. Tracked IDE and build output was removed from Source.

- Technical migration: `a96bf8349ce93600fe5cc2cca1232c832ee57086`.
- Accepted technical tree: `74c9b1f54c5c97f4e44650df3a36c575aa4ceef0`.
- Original baseline: run `401c642fc6fa48efa3926c09f5ef3518`, 25 passed and 1 failed (obsolete Security trench component); failed acceptance retained.
- Migrated startup: run `f7986def9f364bfa82324c376438cc18`, 30/30 automated checks, zero error markers.
- Gameplay and save/reload: 24-item tester-reported checklist in a 365-mod list with Combat Extended, Vehicle Framework and Vanilla Expanded Security; 23 passed and one not applicable under Combat Extended. Two Hammer defects found during the test were corrected and retested.

Framework and Core accepted runtime distributions, original configuration and saves, protected directories and recovery evidence were preserved. Hammer staging was published at `1b84f2a1219538725018965b3e102499d88e4774`; stable main and Workshop release remain unchanged. See [COMPATIBILITY.md](COMPATIBILITY.md).

### Regiments of Renown acceptance (GW-006)

Regiments of Renown is a content-only RimWorld 1.7 module requiring Vanilla Expanded Framework, Framework, Core Imperialis and Hammer of the Imperium. Its metadata now declares the Vanilla Expanded Framework dependency its definitions already used and drops the stale CVN framework load-after entry. Its own heavy stubber round, which shared Core Imperialis' `GW_Bullet_HeavyStubber` name and silently overrode it, is now `GW_ROR_Bullet_HeavyStubber` with unchanged statistics, so Core's round keeps its own values. The per-regiment definition folders are kept; 368 textures were relocated byte-identically to Common/Textures, loaded through a new loadFolders.xml.

- Technical migration: `81c9df72014d4a2287a537aaa71c8de97a8285af`.
- Accepted technical tree: `93828a53328062119f3cb40080bb10c52993008f`.
- Original baseline: run `9079a6070b614149981d838fc0bcf65a`, 30 passed and 0 failed, zero error markers (the heavy stubber override is silent).
- Migrated startup: run `d07140f30a5442a4badc26285642a189`, 34/34 automated checks, zero error markers.
- Gameplay and save/reload: 10-item tester-reported checklist in a 365-mod list with Combat Extended; 10 passed. The session's native Player.log contained no errors naming Regiments definitions.

Framework, Core and Hammer accepted runtime distributions, original configuration and saves, protected directories and recovery evidence were preserved. Regiments staging was published at `48f3dac9b0244c4f7b1987ed53e9e8ce37603090`; stable main and Workshop release remain unchanged. See [COMPATIBILITY.md](COMPATIBILITY.md).

### Dead Men acceptance (GW-007)

Dead Men is a content-only RimWorld 1.7 module requiring Vanilla Expanded Framework, Framework, Core Imperialis and Hammer of the Imperium. Its metadata now declares the Framework and Vanilla Expanded Framework dependencies it already relied on and drops the stale CVN framework load-after entry; the package ID `Grimworld.DeadMen` is unchanged. Eleven references to the discontinued Abhumans mod (Ratling and Ogryn xenotype weights and pawn options) were removed from the 1.7 Death Korps faction; the 1.6 files keep them. 207 textures were relocated byte-identically to Common/Textures, loaded through a new loadFolders.xml.

- Technical migration: `b38017c40332bdda6bcb911b4afa48631face652`.
- Accepted technical tree: `db9a20a021e35279967e414f018672bbcd053526`.
- Original baseline: run `180aa76d14b4464c8b89adfbee5c04f8`, 33 passed and 0 failed, zero error markers.
- Migrated startup: run `f4785719bc36429ba8dffdbaa6f0a42f`, 37/37 automated checks, zero error markers.
- Gameplay and save/reload: 11-item tester-reported checklist in a 365-mod list with Combat Extended; 10 passed and 1 failed as expected (missing Combat Extended starting ammunition in The Last Line, a pre-existing Combat Extended patch defect). The session's native Player.log contained no errors naming Dead Men definitions.

Framework, Core and Hammer accepted runtime distributions, original configuration and saves, protected directories and recovery evidence were preserved. Dead Men staging was published at `d55ad1826c27cf172c1116f5f93cb6e81e683b1a`; stable main and Workshop release remain unchanged. See [COMPATIBILITY.md](COMPATIBILITY.md).

### Scattered Sons acceptance (GW-008)

Scattered Sons is a content-only RimWorld 1.7 module requiring Vanilla Expanded Framework, Framework and Core Imperialis, with optional research links to Angels of Death and Talons of the Emperor. Its metadata now declares the Framework and Vanilla Expanded Framework dependencies it already relied on; the package ID `grimworld.scatteredsons`, which Combat Extended uses to load its Scattered Sons patches, is unchanged. The C# source left the 1.7 version folder for `Source/PrimarchAssault`, tracked IDE and build output was removed, the 1.7 definitions were sorted by definition type and 414 textures were relocated byte-identically to Common/Textures, loaded through a new loadFolders.xml. The Primarch Assault boss feature stays dormant in `1.7/Dormant/PrimarchAssault`, now holding the Original GrimWorld Team's unmerged `testing_bosses` rework with its project prepared for the RimWorld 1.7 build layout; its port follows the initial release.

- Technical migration: `63be8f77b5965afa862756e0c0dd68902e77923f`.
- Accepted technical tree: `2c1d1a1ad847ada0b93c06c6f4a25b9642a4eb39`.
- Original baseline: run `0026a471dc1641a888ce176aa57c23cd`, 35 passed and 0 failed, zero error markers.
- Migrated startup: run `526253ef0d4841fa9484b2bc56c2dab6`, 39/39 automated checks, zero error markers.
- Gameplay and save/reload: 13-item tester-reported checklist in a 365-mod list with Combat Extended, Save Our Ship 2, Angels of Death and Talons of the Emperor; 11 passed and 2 not exercised (shield parry and sword combat). The session's native Player.log contained no errors from Scattered Sons definitions.

Framework and Core accepted runtime distributions, original configuration and saves, protected directories and recovery evidence were preserved. Scattered Sons staging was published from `b751bcbaaec7f4bf9403f8eb970be44608b664e5`; stable main and Workshop release remain unchanged. See [COMPATIBILITY.md](COMPATIBILITY.md).

### Talons of the Emperor acceptance (GW-009)

Talons of the Emperor is a content-only RimWorld 1.7 module requiring Vanilla Expanded Framework, Framework and Core Imperialis, with an optional research link to Angels of Death and optional Vehicle Framework, Combat Extended and Save Our Ship 2 content. Its metadata now declares the Vanilla Expanded Framework dependency it already relied on; the package ID `grimworld.talonOfTheEmperor` is unchanged. The 1.7 definitions were sorted by definition type, shared textures moved byte-identically to Common/Textures and the Caladius, Dawn Eagle and Orion vehicles moved to 1.7/Mods/Vehicles with their textures in Common/Mods/Vehicles, loaded only with Vehicle Framework. The vehicles got their own sound definitions instead of Angels of Death and Hammer of the Imperium ones. Combat Extended has no Talons vehicle patch and removes the GrimWorld non-CE vehicle ammunition, so the module now ships its own Combat Extended vehicle patches, one per vehicle, which also fix las turrets missing and every second twin-barrel shot hitting the ground. The Caladius main gun is now the lore-accurate twin iliastus accelerator cannon, with arachnus heavy blaze cannon and neutronium cascade upgrades (placeholder art), and the vehicle descriptions list crew, armament, ammunition and fuel with ammunition links.

- Technical migration: `dd48e9247c546e7842d0dfeeecde5844afac179b`.
- Accepted technical tree: `2ad066548693ca1c04f4d1c6495e69ca213cfe93`.
- Original baseline: run `97885fc90f2f4dfa8074f9a0a1b9a0ad`, 38 passed and 0 failed, zero error markers.
- Final migrated startup: run `47319d894dac453e95f84e7976989f23`, 42/42 automated checks, zero error markers.
- Gameplay and save/reload: tester-reported checklists in a 365-mod list with Combat Extended, Vehicle Framework, Save Our Ship 2 and Angels of Death, all passed, including the vehicles under Combat Extended. The last session's native Player.log contained no new errors from Talons of the Emperor definitions.

Framework and Core accepted runtime distributions, original configuration and saves, protected directories and recovery evidence were preserved. Talons of the Emperor staging was published from `56d2404590c6fc108e63d67bc8271e7dff3d2f4b`; stable main and Workshop release remain unchanged. See [COMPATIBILITY.md](COMPATIBILITY.md).

### Masters of Mankind acceptance (GW-010)

Masters of Mankind is a content-only RimWorld 1.7 module requiring Vanilla Expanded Framework, Framework and Core Imperialis, with an optional research link to Angels of Death and optional Combat Extended, Save Our Ship 2 and DLC content. Its metadata now declares the Vanilla Expanded Framework dependency it already relied on; the package ID `grimworld.HighestRulers`, which Core Imperialis patches rely on, is unchanged. The 1.7 definitions were sorted by definition type, shared textures moved byte-identically to Common/Textures, an inactive backup definition file was removed and the Legion of the Damned Starjack xenotype condition, which named a non-existent mod, was fixed. Combat Extended ships no Masters of Mankind patch, so the module now carries its own Combat Extended patches in `1.7/Mods/CombatExtended`, loaded only with Combat Extended: armour, relic weapons in both modes, Legion of the Damned weapons, spare magazines and armour carry capacity, with values from Combat Extended's own Angels of Death and Talons of the Emperor patches; following the lore, the Emperor's armour is the strongest armour in the collection.

- Technical migration: `6e1ce7a0aa00191113dac6bc50222be9d97e6ecb`.
- Accepted technical tree: `982193c34c9c22b00866cbe120da29b4d93e727a`.
- Original baseline: run `9adca3959ee74a4bbe00830c4b8f13f2`, 41 passed and 0 failed, zero error markers.
- Migrated startup: run `e3bd119ef44e4e458c81f3f0e1c8ccb7`, 45/45 automated checks, zero error markers.
- Gameplay and save/reload: an 11-item gameplay checklist and a 9-item Combat Extended checklist, tester-reported in a 365-mod list with Combat Extended, Save Our Ship 2, Angels of Death and Talons of the Emperor, all passed. The last session's native Player.log contained no errors naming Masters of Mankind content.

Framework and Core accepted runtime distributions, original configuration and saves, protected directories and recovery evidence were preserved. Masters of Mankind staging was published from `a7e64d76dc881d4295171e2cce73e81a80f82afd`; stable main and Workshop release remain unchanged. See [COMPATIBILITY.md](COMPATIBILITY.md).

### Framework, Core and Angels folder organization (GW-052)

GrimWorld Framework, Core Imperialis and Angels of Death were organized after the ten Phase 01 migrations, to the layout the migrated modules use. Only `1.7/`, `Common/` and the load folders changed; historical version folders keep their bytes. Definitions moved into folders by definition type and purpose, version-independent textures, sounds and languages into `Common`, vehicle textures and sounds into `Common/Mods/Vehicles` (loaded only with Vehicle Framework), and unloaded content into `Dormant` folders. Framework gained a `LoadFolders.xml` (`/`, `Common`, `1.7`). Every move was a byte-identical `git mv`; a load simulation of all modules with and without Combat Extended and Vehicle Framework gave identical definitions and patch results.

- Decided changes: Angels of Death uses the newer turret emplacement art (the earlier art is kept unloaded in `Common/Dormant/OldEmplacementArt`) and the standard load order `/`, `Common`, `1.7`; the Core Layered Wall Destruction patch loads again when that mod is active; the Angels Save Our Ship 2 patch is kept in `1.7/Dormant/SaveOurShip` for a later review.
- Standardization: native module version 1.0.0 in all three, the collection About.xml layout, `LICENSE` and `NOTICE.md` for Core and Angels, the shorter collection `.gitignore`. Aspectus Imperialis got the same About.xml layout and `.gitignore`, and its preview image the standard name `About/Preview.png`. Framework's `About/PublishedFileId.txt`, which still held the original team's Workshop ID, was removed, as in the other modules. Angels of Death now lists RimWorld 1.7 only; its 1.6 folder stays as history.
- Gameplay: a 13-item checklist (startup, mod icons, settings, garage door, weapon switch, Indoctrination Chamber, Core buildings and vehicle parts, emplacements, Angels vehicles, drop pod, Astartes pawns) passed in a 365-mod list with Combat Extended and Vehicle Framework; Layered Wall Destruction was not installed.

### Development tooling acceptance

GW-047 incremental recovery backups are technically accepted and published to RuntimeTestRunner staging. Validation includes 338 unique synthetic assertions (330 backup and eight retirement compatibility assertions), 12 legacy integrity checks, 40 production runtime assertions, 12 native isolated reconstruction requirements, and repeated native/historical CLI regressions of 8/8 and 10/10. All eleven historical backups were imported and independently reconstructed. The accepted store retains 13 runtime references (10 passed, three failed), two snapshots and 186 unique objects.

A separately authorized one-time maintenance operation retired 44 redundant historical full-backup and reconstruction payload directories, reclaiming 38,374,658,048 observed free bytes (approximately 35.74 GiB). Original outcomes, logs, manifests, incremental objects, snapshots, references and recovery metadata remain preserved. Live data and protected distributions remained unchanged. This is not automatic cleanup or a general deletion authorization. Original migration evidence remains immutable; a separate retirement audit records the current inventory.

GW-032 automatic artifact cleanup remains deferred until the remaining Phase 01 module migrations are completed. Its approved retention policy requires both expiration conditions: keep at least the latest three successful recovery references and a minimum age of seven days before expiration. Keep the latest three previous verified build recovery distributions. Cleanup of successful-run caches and verified temporary compilation outputs must follow successful operations and verified ownership. Failed/interrupted runs, explicit pins, acceptance evidence, protected distributions, historical versions and unknown artifacts remain protected. Require dependency-aware preview, explicit review for manual retirement, and safe retirement of obsolete synthetic fixtures without losing authoritative evidence. No automatic expiration or object garbage collection is implemented. The one-time historical reclamation is an explicit exception for the approved redundant payloads only, including failed-run payload copies; it does not change this policy.

GW-048 Local Test Results Database and Reporting is deferred until after Phase 02 (Phase 03 or later). Design a mod-independent, local, rebuildable SQLite index with tracked schema/migrations/importers, configurable storage and evidence locations, portable relative references, and optional reporting. Support independent collections, modules, game versions, profiles, assertions, logs, Harmony expectations, Git revisions and distribution digests. Preserve authoritative acceptance evidence independently of the index and disposable synthetic fixtures. Support dependency-aware manual retirement, distinguish intentional retirement from missing/corrupt evidence, and rebuild the index from retained records. Permanent tests must not depend on old synthetic directories.

### Development Order

1. Restore and standardize Framework, Core Imperialis and all existing content modules except Undying Legions. Complete essential regression tests, preserve functioning legacy code, and resolve release-blocking defects.
2. Initial Steam Workshop release of the restored collection (version 1.0.0, 2026-12-22).
3. Modernize remaining legacy code and address technical debt.
4. Develop the Genetics and Constructs Framework and foundational racial and construct-control systems.
5. Build the Necrons from scratch on their own Core-Necrodermis faction core, then their expansions (see the [Necron roadmap](NECRONS.md)).
6. Introduce advanced genetic and biological updates to existing modules.
7. Develop the optional Psychic Framework.
8. Restore legacy quest and Deathwatch systems.
9. Pursue further faction and gameplay expansions.

Adeptus Mechanicus is a conditional future faction module, to be considered after the Necrons. Development depends on recruiting volunteer artists and applicable permissions. No repository, implementation scope or release date is committed. Framework and Core Imperialis would be required; other dependencies remain to be evaluated. It is not part of Phase 01 restoration or Phase 02 release.

See the [collection roadmap](ROADMAP.md) for milestones and [module directory](MODULES.md) for status. Repository and file structure standardization belongs in Phase 01, not Phase 03.

### Continuous Development

The following objectives will be worked on throughout development:

- Bug fixes.
- Performance improvements.
- Additional chapter color palettes.
- Additional apparel patterns where suitable assets are available.
- Combat Extended compatibility improvements.
- General mod compatibility improvements.
- Maintenance of the centralized mod compatibility list.
- Code and documentation improvements.
- Localization improvements.
- Community suggestions.
- Future RimWorld version support.

These objectives will not unnecessarily delay module migrations or public releases, except where fixes are required to restore existing functionality.

See [ROADMAP.md](ROADMAP.md) for the full collection-wide development plan.

Features and priorities may change. There are no guaranteed release dates.

## Development and Building

### Requirements

- .NET 10 SDK.
- Local RimWorld 1.7 installation.
- Compatible Harmony assembly.
- Git.
- A C# development environment, such as Visual Studio Code, Visual Studio or JetBrains Rider.

The project files reference local RimWorld and Harmony assemblies.

Override `RimWorldPath` and `HarmonyPath` for nonstandard installations; shared defaults are defined in `Source/Directory.Build.props`. See [BUILDING.md](BUILDING.md) for details.

Game assemblies are not intended to be redistributed with the mod.

### Building Active Components

From the repository root in Git Bash:

```bash
bash Source/build.sh
bash Source/build.sh --rebuild
bash Source/build.sh --verify
```

The unified build compiles 14 maintained assemblies through 11 top-level targets, resolves internal project dependencies, and verifies all 23 active DLLs. The nine retained original binary-only components are preserved unchanged. See [BUILDING.md](BUILDING.md) and [ASSEMBLIES.md](ASSEMBLIES.md).

### Building the Inactive Legacy Quest Project

The original quest project can be compiled independently:

```bash
dotnet build ./Source/Quests/eridanus_quests/eridanus_quests/eridanus_quests.csproj -c Release
# Alternatively, build all active projects and the isolated quest project:
bash Source/build.sh --include-legacy
```

Its output is directed to its project-local `bin/Release/` directory.

Do not copy this assembly into the active Framework distribution until the associated functionality has been restored, reviewed and tested.

### Repository Structure

| Path | Purpose |
| --- | --- |
| `Source/` | Available C# projects and historical shader source |
| `Source/Directory.Build.props` | Shared MSBuild configuration |
| `Source/build.sh` | Unified build and assembly verification |
| `BUILDING.md` | Developer build instructions |
| `ASSEMBLIES.md` | Assembly inventory and technical debt |
| `Source/Quests/` | Preserved legacy quest source and historical resources |
| `1.7/Assemblies/` | Active compiled assemblies for RimWorld 1.7 |
| `1.7/Defs/` | Version-specific XML definitions, in folders by definition type |
| `1.7/Shaders/` | Native Waylith shader source |
| `1.4/`, `1.5/`, `1.6/` | Historical version directories |
| `About/` | Metadata and preview artwork |
| `Common/Textures/` | Shared textures |
| `Common/Languages/` | Localization resources |
| `LoadFolders.xml` | RimWorld 1.7 load folders: `/`, `Common`, `1.7` |
| `LICENSE` | Project licensing information |
| `NOTICE.md` | Attribution and licensing notices |
| `README.md` | Project overview and development information |
| `ROADMAP.md` | Collection-wide development plan |
| `CHANGELOG.md` | Player-facing changes per version |
| `RELEASING.md` | Versioning, packaging and release standard |
| `MODULES.md` | Collection-wide module directory and development status |
| `COMPATIBILITY.md` | Collection-wide third-party mod compatibility list |

### Development Workflow

The permanent branching convention is:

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
| `main` | Stable, tested versions |
| `staging` | Integration and pre-release testing |
| `feature/*` | Individual feature development |
| `fix/*` | Regular bug fixes |
| `hotfix/*` | Urgent stable-release fixes |
| `experiment/*` | Experimental functionality |

The completed migration, painter and build refactoring changes have been integrated into the permanent staging branch. Historical development branches remain preserved.

Urgent fixes can be developed from `main` and merged back into `staging` after release.

This branching strategy is intended to be adopted across the maintained GrimWorld repositories.

### Project-first Development

The Development Board Status is updated at task start and development-stage transitions (Investigation, Implementation, Validation, Integration, Blocked or completion), including returns to an earlier stage. The Current Step field is updated at development-stage transitions and when stopping development for the day with an unfinished task, to record the exact resume checkpoint. Individual executable steps are tracked locally in execution evidence and handovers; they do not trigger routine Project updates. Acceptance and release readiness remain independent. Repository commits and publication are scoped to validated changes, not individual numbered steps.

Independent documentation work uses `docs/*` branches and isolated Git worktrees where needed to preserve the primary staging checkout. Public main documentation may be updated without promoting runtime changes. Preview integration of main documentation ancestry into staging and preserve both histories; never merge staging runtime into main merely to synchronize documentation. Establish repository-scoped UTF-8/LF rules before maintained edits, preserve historical bytes and binaries, and normalize only explicitly affected paths. After integration, the primary local checkout uses staging where it exists, otherwise main, to expose the most up-to-date development code. Do not start runtime testing from an incomplete documentation checkout.

Before editing maintained text, inspect repository-scoped Git configuration, committed blobs and effective attributes. Maintain UTF-8/LF for C#, project files, XML, JSON, Markdown, licenses, scripts and Git configuration as appropriate; explicitly use CRLF only for Windows scripts that require it. Scope new rules to maintained paths, accept legitimate CRLF checkout equivalents, preserve existing historical and binary bytes and do not renormalize unrelated runtime or generated content. Verify affected paths with `git check-attr` and `git ls-files --eol`. Establish or extend rules for existing runtime files only within the relevant maintenance scope and targeted integrity validation; never use blanket renormalization.

### Task Organization

Each distinct development task resets its step numbering and uses the following convention:

`Module - Type: Task - Step 01: Action`

Task types include Feature, Fix, Refactor, Migration, Compatibility, Documentation, Test and Release.

The four primary development stages are investigation, implementation, validation, and commit and integration.

Technical acceptance and release readiness remain separate decisions.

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

### Collection Documentation Synchronization

Framework is the central documentation hub for the collection.

Every completed module update requires a review of relevant
Framework documentation, including accepted baselines,
module status, shared ownership and deferred limitations.

Apply targeted, verified documentation updates and preserve
original attribution. Documentation-only changes do not require
rebuilding or retesting unchanged runtime distributions.


### Development Guidelines

Use the [repository and file structure standard](ROADMAP.md#repository-and-file-structure-standard) during module migration. Preserve historical content and avoid unnecessary reorganizations of already compliant files.

New or modified C# code should follow these conventions:

- American English naming.
- XML documentation for classes and members.
- Meaningful inline comments.
- Organized regions where appropriate.
- Clear separation of responsibilities.
- Appropriate rendering resource management.
- Preservation of existing definition names where practical.
- Minimal unnecessary dependencies.
- Proper compatibility and regression testing.

Existing source code should be preserved where practical rather than rewritten solely for modernization.

## Development Principles

### Preserve Existing Work

Retain the original GrimWorld identity, development history and contributor attribution.

Restore existing functionality before introducing unnecessary replacements or major expansions.

### Maintain Modularity

Existing content modules should retain their individual identities wherever practical.

Shared functionality may be consolidated without unnecessarily merging content modules.

The main GrimWorld Framework should remain focused on reusable technical and gameplay functionality. See the repository standard in [ROADMAP.md](ROADMAP.md).

### Keep Optional Dependencies Optional

Players should not be required to install Combat Extended or advanced gameplay frameworks unless a particular module genuinely depends on that functionality.

Use conditional content loading wherever technically appropriate.

### Utilize Established Technologies

Make use of established frameworks and existing systems instead of unnecessarily recreating functionality that is already available.

### Maintain Compatibility

Preserve existing package IDs and definition names where practical.

Consider save compatibility, module dependencies and compatibility with other RimWorld mods when making architectural changes.

Confirmed third-party compatibility and known conflicts are documented centrally in [COMPATIBILITY.md](COMPATIBILITY.md).

### Source Transparency

Publish source code for newly developed and reconstructed components where redistribution permissions allow.

Clearly distinguish available source projects from retained historical assemblies.

### Prioritize Stability

Compilation success does not automatically establish runtime compatibility.

New functionality should be reviewed and tested before being included in stable releases.

### Maintain Attribution

Preserve original individual contributor credits and third-party attribution notices.

Verify applicable licensing and redistribution permissions before public distribution.

## Bug Reports and Contributions

Shared [community reporting infrastructure](https://github.com/HarrowKrodarius/.github) provides seven inherited issue forms covering bugs, compatibility, feature requests, rendering, gameplay balance, documentation and crash/performance reports.

Eight standardized reporting labels are available across all 13 participating repositories. Existing unrelated labels are preserved.

Submit reports to the repository responsible for the affected functionality. Community reports carrying the `needs-triage` label are collected by the central development project.

The centralized GitHub Actions workflow scans participating repositories hourly and supports manual synchronization and dry runs. It adds eligible open issues without duplicating existing items or replacing development metadata.

Scheduled execution may be delayed or disabled by GitHub inactivity policies. Credential expiration and access permissions require maintainer oversight.

The [GrimWorld Unofficial Discord server](https://discord.gg/us55kPb4YE) is the place for questions, support and contributors. GitHub remains the authoritative development and issue tracker.

Bug reports, suggestions, compatibility testing, documentation, localization and code contributions are welcome.

Artists interested in helping with textures, graphics or other visual assets are also welcome to reach out.

Before reporting a third-party mod conflict, please consult the [mod compatibility list](COMPATIBILITY.md) for known issues.

When reporting an issue, please include:

- RimWorld version.
- Framework revision or release version.
- Active GrimWorld modules.
- Relevant mod list.
- Steps to reproduce the issue.
- Expected and actual behavior.
- Relevant `Player.log` output.
- Screenshots where appropriate.

Use the [continuation issue tracker](https://github.com/HarrowKrodarius/GrimWorld-Framework/issues), rather than reporting continuation-specific problems to the original development team.

Module-specific issues should preferably be reported in their respective continuation repositories.

Contributions must respect applicable licenses and retain attribution notices.

## Development Capacity and Artwork

This is a personal passion project maintained alongside work, streaming and other commitments.

The maintainer is a developer, not an artist.

Features requiring original textures, models or other artwork may therefore take significantly longer to develop than programming-related improvements.

This is particularly relevant to future faction expansions, additional equipment, new racial appearances and other content requiring original visual assets.

Artists interested in contributing to the continuation are welcome to reach out.

Major content expansions will not be rushed solely to meet an artificial release schedule.

## AI-Assisted Development

AI-assisted tools are used during development, including code analysis, troubleshooting, implementation assistance, documentation and testing.

All changes remain subject to maintainer review and appropriate validation. The maintainer remains responsible for development decisions and published releases.

AI assistance does not alter the ownership or attribution of original contributions.

## Credits and Source Links

### Original GrimWorld Team

Credit for the original architecture, gameplay systems, source code, assets, textures and artwork remains with the original GrimWorld Team and its respective contributors.

This continuation exists because of their work and does not claim ownership of their contributions.

Existing individual and third-party credits remain applicable. Detailed component-level attribution review is ongoing. See [NOTICE.md](NOTICE.md) for the documented original contributors, including Clashgore, Maxim, Alite, Epicguru, Telefonmast, BlackMarket420, Taranchuk, Sandwish and Eridanus22.

The preserved legacy quest system includes original development contributions from Eridanus22.

Additional individual contributor credits will be documented as part of the collection-wide attribution and licensing review.

### Unofficial Continuation

**Harrow Krodarius**

Responsible for the RimWorld 1.7 migration, technical modernization, new functionality and ongoing maintenance of this continuation.

### Project Links

- [Original GrimWorld Framework repository](https://github.com/GrimWorld-40-000/GrimWorld-Framework)
- [Original GrimWorld GitHub organization](https://github.com/GrimWorld-40-000)
- [Unofficial Framework continuation repository](https://github.com/HarrowKrodarius/GrimWorld-Framework)
- [Maintainer GitHub profile](https://github.com/HarrowKrodarius)
- [Development roadmap](ROADMAP.md)
- [Central development project](https://github.com/users/HarrowKrodarius/projects/2)
- [Community reporting infrastructure](https://github.com/HarrowKrodarius/.github)
- [RuntimeTestRunner](https://github.com/HarrowKrodarius/RimWorld-RuntimeTestRunner)
- [Module list](MODULES.md)
- [Mod compatibility list](COMPATIBILITY.md)
- [Build instructions](BUILDING.md)
- [Assembly inventory](ASSEMBLIES.md)
- [Framework issue tracker](https://github.com/HarrowKrodarius/GrimWorld-Framework/issues)

The full list of current and planned collection repositories is available in the [GrimWorld Collection Repositories](#grimworld-collection-repositories) section of this README.

## Licensing

The original Framework's published license is [Creative Commons Attribution-NonCommercial-ShareAlike 4.0 International (CC BY-NC-SA 4.0)](https://creativecommons.org/licenses/by-nc-sa/4.0/).

Adaptations of material covered by that license are intended to follow its attribution, non-commercial and ShareAlike requirements.

Modifications are licensed on the same terms to the extent that the maintainer holds the necessary rights.

See:

- [LICENSE](LICENSE)
- [NOTICE.md](NOTICE.md)

Third-party components, code and assets may be subject to separate terms.

Applicable redistribution permissions, including those for reconstructed and retained legacy components, must be verified before public release.

The original Framework's published license is not automatically assumed to cover every content module, unreleased development project or separately licensed third-party component.

The [original published GrimWorld collection](https://steamcommunity.com/sharedfiles/filedetails?id=3017381349) declares CC BY-NC-SA 4.0 licensing. Collection-level evidence supports the licensing review but does not independently establish the coverage of every individual asset, assembly or module.

Individual content repositories will undergo their own licensing and attribution review. Confirm applicable license coverage before adding repository-level LICENSE files, preserve original contributor credits and retain separately applicable third-party notices.

Hammer of the Imperium, Regiments of Renown, Dead Men, Scattered Sons, Talons of the Emperor and Masters of Mankind follow the Original GrimWorld Team's CC BY-NC-SA 4.0 publication, as confirmed by the maintainer; their repositories now include NOTICE and LICENSE files. Undying Legions is not continued, and none of its content is used.

These outstanding requirements are tracked in the central development project.

The project's license does not grant rights to material beyond those held by its respective rights holders.

## Disclaimer

This non-commercial community continuation is unofficial and is not affiliated with, sponsored by or endorsed by:

- The original GrimWorld development team.
- Ludeon Studios.
- Games Workshop.

Warhammer 40,000 and associated intellectual property belong to their respective rights holders.

The continuation aims to preserve and build upon the original GrimWorld project while respecting its contributors and applicable intellectual property rights.

Future development and game version support are provided on a best-effort basis.

All planned features, content expansions and public releases remain subject to technical feasibility, available development time, artwork availability and applicable redistribution permissions.

---

*Preserving the original framework. Maintaining compatibility. Expanding its possibilities.*

**Preserve. Restore. Modernize. Expand.**

**Unofficially continued by Harrow Krodarius.**
