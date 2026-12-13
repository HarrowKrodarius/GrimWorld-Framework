
# GrimWorld 40,000 - Framework [Unofficial Continuation]

![GrimWorld Framework - Unofficial Continuation](About/Preview.png)

![RimWorld](https://img.shields.io/badge/RimWorld-1.7-orange)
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
| 1.7 | Current development target; regression testing in progress |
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

- Migrated all 11 original available C# projects to SDK-style projects targeting .NET 10.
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

All 11 original available C# projects have been migrated to .NET 10, alongside one reconstructed component.

The active RimWorld 1.7 distribution currently contains 24 assemblies.

| Assembly Category | Count |
| --- | ---: |
| Compiled original source projects | 10 |
| Reconstructed source projects | 1 |
| Retained original legacy assemblies | 13 |
| **Total active assemblies** | **24** |
| Inactive migrated source projects | 1 |

No modified binaries from another unofficial continuation were incorporated into this migration.

The remaining original legacy assemblies are retained rather than rewritten unnecessarily. Their runtime compatibility and component-specific redistribution rights remain subject to review.

Source availability is not claimed for every historical assembly.

#### ExplosiveJump

`ExplosiveJump` was reconstructed as a maintainable C# project because its original source project was not available in the upstream repository.

The reconstruction preserves the intended explosive landing functionality and introduces defensive handling of landing context.

The project has successfully compiled against RimWorld 1.7 and .NET 10.

Runtime behavior, including saving and loading during an explosive jump, remains subject to verification.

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

The latest implementation compiles successfully and is undergoing final in-game acceptance testing.

### Documentation and Repository Maintenance

- Added XML documentation and explanatory comments across migrated source code.
- Improved code organization and documented compatibility-related implementation decisions.
- Updated mod metadata and supported version declarations.
- Updated dependency declarations and preview artwork.
- Established an independent continuation repository while retaining original development history.
- Added licensing and attribution documentation.
- Identified inactive and unfinished legacy functionality for potential future restoration.
- Prepared a collection-wide [development roadmap](ROADMAP.md).

## Requirements and Installation

### Required

- RimWorld 1.7.
- [Harmony (Steam Workshop)](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077).
- [Harmony source repository](https://github.com/pardeike/HarmonyRimWorld).

Combat Extended and Vanilla Expanded Framework are not mandatory Framework dependencies.

Individual content modules may have their own requirements.

Future Genetics and Psychic Frameworks will be developed as separate components and will not be mandatory dependencies of the main GrimWorld Framework.

### Manual Installation

1. Obtain a compatible repository revision or release containing the required compiled assemblies and resources.
2. Place the Framework folder inside the RimWorld `Mods` directory.
3. Install Harmony separately and load it before the Framework.
4. Disable the original GrimWorld Framework and any other replacement using the same package ID.
5. Enable this continuation and the compatible content modules you wish to use.

### Steam Workshop

A public Steam Workshop release is planned after the Framework and existing content modules have been restored, tested and reviewed for redistribution permissions.

The continuation is currently under development.

This README does not announce an available Steam Workshop release of the continuation.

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
| Multi-apparel painter | Implemented; final acceptance testing pending |
| ExplosiveJump | Reconstructed and compiled; runtime testing pending |
| Legacy gameplay assemblies | Retained; runtime verification pending |
| Legacy quest system | Migrated but intentionally inactive |
| Existing GrimWorld content modules | Individual migration and testing required |
| Combat Extended | Optional; compatibility audit required |
| Vanilla Expanded Framework | Optional; compatibility testing required |
| Genetics Framework | Planned separate framework |
| Psychic Framework | Planned separate framework |

Existing saves and mod combinations cannot be guaranteed to work.

Back up saves before replacing the Framework, removing components or updating game versions.

Updating the Framework alone does not automatically migrate all dependent modules.

## GrimWorld Collection Repositories

The unofficial continuation encompasses the existing GrimWorld collection, with each content module maintained in its own repository.

Individual modules will retain their original identities, package IDs and existing dependency relationships wherever technically possible.

The following repositories form the current scope of the continuation project.

### Main Framework

| Repository | Original Repository | Development Status |
| --- | --- | --- |
| [GrimWorld Framework](https://github.com/HarrowKrodarius/GrimWorld-Framework) | [Upstream](https://github.com/GrimWorld-40-000/GrimWorld-Framework) | Migrated; regression testing in progress |

The main Framework provides the shared technical foundation and reusable functionality required by the GrimWorld collection.

### Existing Content Modules

The following modules are included in the initial restoration plan.

| Repository | Original Repository | Development Status |
| --- | --- | --- |
| [Core Imperialis](https://github.com/HarrowKrodarius/Core-Imperialis) | [Upstream](https://github.com/GrimWorld-40-000/Core-Imperialis) | Pending migration |
| [Hammer of the Imperium](https://github.com/HarrowKrodarius/Hammer-of-the-Imperium) | [Upstream](https://github.com/GrimWorld-40-000/Hammer-of-the-Imperium) | Pending migration |
| [Regiments of Renown](https://github.com/HarrowKrodarius/Regiments-of-Renown) | [Upstream](https://github.com/GrimWorld-40-000/Regiments-of-Renown) | Pending migration |
| [Angels of Death](https://github.com/HarrowKrodarius/Angels-of-Death) | [Upstream](https://github.com/GrimWorld-40-000/Angels-of-Death) | Pending migration |
| [Aspectus Imperialis](https://github.com/HarrowKrodarius/Aspectus-Imperialis) | [Upstream](https://github.com/GrimWorld-40-000/Aspectus-Imperialis) | Pending migration |
| [Masters of Mankind](https://github.com/HarrowKrodarius/Masters-of-Mankind) | [Upstream](https://github.com/GrimWorld-40-000/Masters-of-Mankind) | Pending migration |
| [Scattered Sons](https://github.com/HarrowKrodarius/Scattered-Sons) | [Upstream](https://github.com/GrimWorld-40-000/Scattered-Sons) | Pending migration |
| [Talons of the Emperor](https://github.com/HarrowKrodarius/Talons-of-the-Emperor) | [Upstream](https://github.com/GrimWorld-40-000/Talons-of-the-Emperor) | Pending migration |
| [Dead Men](https://github.com/HarrowKrodarius/Dead-Men) | [Upstream](https://github.com/GrimWorld-40-000/Dead-Men) | Pending migration |

Each module will undergo an independent source and dependency audit, compatibility migration and regression testing.

Existing content and gameplay functionality will be prioritized over major expansions.

Existing Combat Extended compatibility will be reviewed and restored where necessary.

Dead Men will remain an independent module, preserving its original identity and package ID rather than being merged into another content module.

The exact migration order will be determined by technical requirements and existing dependencies.

### Post-Release Restoration Projects

The following repository is included in the continuation's long-term development plans but is not part of the initial Workshop release milestone.

| Repository | Original Repository | Development Status |
| --- | --- | --- |
| [Undying Legions](https://github.com/HarrowKrodarius/Undying-Legions) | [Upstream](https://github.com/GrimWorld-40-000/Undying-Legions) | Awaiting foundational Genetics Framework and permissions review |

The initial objective for Undying Legions is to restore existing functionality before introducing additional Necron content.

The original repository contains evidence of substantial custom Necron gameplay systems. Their completeness, compatibility, original release history and applicable redistribution permissions require further investigation.

Undying Legions is planned to require the foundational Genetics Framework because of its custom racial and physiological requirements.

### Planned Additional Frameworks

The following frameworks are planned as separate repositories and independently installable mods.

| Framework | Purpose | Development Status |
| --- | --- | --- |
| GrimWorld Genetics Framework | Shared racial, genetic, anatomical and biological gameplay systems | Planned |
| GrimWorld Psychic Framework | Shared psychic abilities, Warp mechanics, psychic suppression and null fields | Planned |

Repository links will be added once these projects have been established.

Neither framework will be a mandatory dependency of the main GrimWorld Framework.

Individual content modules may require or optionally integrate with these frameworks depending on their gameplay requirements.

Faction-specific genetic and psychic content will remain within the respective content modules and will be conditionally loaded where technically appropriate.

### Repository Summary

| Category | Count |
| --- | ---: |
| Main Framework | 1 |
| Existing content modules | 9 |
| Post-release restoration modules | 1 |
| **Current collection repositories** | **11** |
| Planned additional framework repositories | 2 |
| **Planned total repositories** | **13** |

The presence of a repository does not indicate that its RimWorld 1.7 migration is complete, that it is publicly accessible or that its content is ready for public distribution.

Each repository will maintain its own development history, documentation, issue tracking and release information.

Original upstream repository links will be retained for attribution, development history and source comparison.

For the collection-wide development priorities and planned features, see [ROADMAP.md](ROADMAP.md).

### GitHub Profiles

- [Harrow Krodarius - Unofficial Continuation](https://github.com/HarrowKrodarius)
- [GrimWorld 40,000 - Original Development Organization](https://github.com/GrimWorld-40-000)

## Development Status and Roadmap

The initial source migration and build are complete, and apparel rendering and live customization have been demonstrated in-game.

The latest apparel painter build succeeded with zero errors and six pre-existing ColorPicker warnings relating to unused fields and an event.

The inactive legacy quest project has also been successfully compiled independently with zero errors and zero warnings.

### Initial Development Priorities

1. Complete multi-apparel painter acceptance testing.
2. Verify removal of the inactive legacy quest assembly.
3. Establish the permanent development branching workflow.
4. Perform Framework-wide regression testing.
5. Restore the existing released GrimWorld content modules.
6. Finalize licensing, contributor attribution and release preparation.
7. Publish the restored collection on Steam Workshop.

### Post-Release Development

After the initial release, planned projects include:

- A separate Genetics Framework, investigating established systems such as Humanoid Alien Races and Biotech.
- Restoration and continuation of Undying Legions, subject to redistribution permission.
- A separate optional Psychic Framework.
- Advanced Astartes, Custodes and Imperial abhuman biological systems.
- Restoration of the original parent-faction and Deathwatch quest systems.
- Further faction-specific gameplay and content expansions.

### Continuous Development

The following objectives will be worked on throughout development:

- Bug fixes.
- Performance improvements.
- Additional chapter color palettes.
- Additional apparel patterns where suitable assets are available.
- Combat Extended compatibility improvements.
- General mod compatibility improvements.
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

Adjust the reference paths for your installation if necessary.

Game assemblies are not intended to be redistributed with the mod.

### Building Active Components

From the repository root, an example build command is:

```bash
dotnet build ./Source/ItemPainter/GW4KArmor/GW4KArmor.csproj -c Release
```

This builds the apparel painter and its ColorPicker project dependency into `1.7/Assemblies/`.

Other active source projects can be built through their respective project files.

### Building the Inactive Legacy Quest Project

The original quest project can be compiled independently:

```bash
dotnet build ./Source/Quests/eridanus_quests/eridanus_quests/eridanus_quests.csproj -c Release
```

Its output is directed to its project-local `bin/Release/` directory.

Do not copy this assembly into the active Framework distribution until the associated functionality has been restored, reviewed and tested.

### Repository Structure

| Path | Purpose |
| --- | --- |
| `Source/` | Available C# projects and historical shader source |
| `Source/Quests/` | Preserved legacy quest source and historical resources |
| `1.7/Assemblies/` | Active compiled assemblies for RimWorld 1.7 |
| `1.7/Defs/` | Version-specific XML definitions |
| `1.7/Shaders/` | Native Waylith shader source |
| `1.4/`, `1.5/`, `1.6/` | Historical version directories |
| `About/` | Metadata and preview artwork |
| `Textures/` | Shared textures |
| `Languages/` | Localization resources |
| `LICENSE` | Project licensing information |
| `NOTICE.md` | Attribution and licensing notices |
| `ROADMAP.md` | Collection-wide development plan |

### Development Workflow

The planned permanent branching convention is:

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

The current migration and painter feature branches will be integrated before establishing this permanent workflow.

Urgent fixes can be developed from `main` and merged back into `staging` after release.

This branching strategy is intended to be adopted across the maintained GrimWorld repositories.

### Development Guidelines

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

The main GrimWorld Framework should remain focused on reusable technical and gameplay functionality.

### Keep Optional Dependencies Optional

Players should not be required to install Combat Extended or advanced gameplay frameworks unless a particular module genuinely depends on that functionality.

Use conditional content loading wherever technically appropriate.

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

## Bug Reports and Contributions

Bug reports, suggestions, compatibility testing, documentation, localization and code contributions are welcome.

Artists interested in helping with textures, graphics or other visual assets are also welcome to reach out.

When reporting an issue, please include:

- RimWorld version.
- Framework revision or release version.
- Active GrimWorld modules.
- Relevant mod list.
- Steps to reproduce the issue.
- Expected and actual behavior.
- Relevant `Player.log` output.
- Screenshots where appropriate.

Use the [continuation issue tracker](https://github.com/HarrowKrodarius/GrimWorld-Framework/issues) when enabled, rather than reporting continuation-specific problems to the original development team.

Module-specific issues should preferably be reported in their respective continuation repositories once those repositories are actively maintained.

Contributions must respect applicable licenses and retain attribution notices.

## Development Capacity and Artwork

This is a personal passion project maintained alongside work, streaming and other commitments.

The maintainer is a developer, not an artist.

Features requiring original textures, models or other artwork may therefore take significantly longer to develop than programming-related improvements.

This is particularly relevant to future faction expansions, additional equipment, new racial appearances and other content requiring original visual assets.

Artists interested in contributing to the continuation are welcome to reach out.

Major content expansions will not be rushed solely to meet an artificial release schedule.

## AI-Assisted Development

For transparency, AI tools, including ChatGPT, are used throughout development.

Their use includes:

- Debugging and troubleshooting.
- Game log and error analysis.
- API and compatibility investigation.
- Code analysis and implementation assistance.
- Refactoring assistance.
- XML documentation and source code comments.
- Technical documentation.
- Development planning and testing procedures.
- Assistance with project preview artwork.

AI assistance is not a substitute for developer review.

Changes are compiled, inspected and tested as applicable, and the maintainer remains responsible for development decisions and published releases.

Source availability allows users and other developers to independently review changes.

AI assistance does not alter attribution or ownership of original contributions.

## Credits and Source Links

### Original GrimWorld Team

Credit for the original architecture, gameplay systems, source code, assets, textures and artwork remains with the original GrimWorld Team and its respective contributors.

This continuation exists because of their work and does not claim ownership of their contributions.

Existing individual and third-party credits remain applicable. Detailed component-level attribution review is ongoing.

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

Individual content repositories will undergo their own licensing and attribution review.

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
