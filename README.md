
# GrimWorld 40,000 - Framework [Unofficial Continuation]

![GrimWorld Framework - Unofficial Continuation](About/Preview.png)

![RimWorld](https://img.shields.io/badge/RimWorld-1.7-orange)
![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)
![Status](https://img.shields.io/badge/Status-Active_Development-green)
![Continuation](https://img.shields.io/badge/Continuation-Unofficial-yellow)
![License](https://img.shields.io/badge/License-CC_BY--NC--SA_4.0-lightgrey)

## About

GrimWorld Framework provides the shared technical foundation for the GrimWorld 40,000 collection of RimWorld mods. It contains reusable gameplay systems, equipment functionality, rendering utilities and other components used by the individual content modules.

This is an independently maintained, unofficial continuation by **Harrow Krodarius**, based on the original publicly available GrimWorld Framework source code. What began as an effort to restore armor rendering in RimWorld 1.7 has grown into a broader project to restore and maintain the GrimWorld collection.

The continuation focuses on preserving existing functionality, resolving compatibility issues, improving maintainability and supporting future RimWorld versions where feasible. New features are introduced without unnecessarily replacing working original systems or forcing additional dependencies on players.

## Supported Versions

| RimWorld version | Status |
| --- | --- |
| 1.7 | Current development target; regression testing in progress |
| 1.6 and earlier | Legacy files retained; not actively maintained by this continuation |
| Future versions | Planned on a best-effort basis |

## Framework Systems

The Framework includes the original shared systems used by GrimWorld content modules, including:

| System | Purpose |
| --- | --- |
| Equipment and apparel | Shared equipment mechanics, set bonuses, weapon stances and customization |
| Combat | Projectile chaining, shield parrying, explosive jumps and psychic damage utilities |
| Health and abilities | Hediff auras and supporting gameplay components |
| Production | Auto-fabrication benches, chamber mechanics and crafting/item limits |
| Quests and other utilities | Shared quest, ruler and miscellaneous framework functionality |
| Rendering | Three-color apparel masking, pattern selection and material management |

These systems are retained as part of the migration. Inclusion in this table does not mean that every system has completed RimWorld 1.7 runtime testing.

## Changes in This Continuation

### RimWorld 1.7 and .NET 10 Migration

- Migrated all 11 original available C# projects to SDK-style projects targeting .NET 10.
- Updated game, rendering and Harmony assembly references for RimWorld 1.7.
- Standardized build output to `1.7/Assemblies/` and prevented referenced game libraries from being copied into the distribution.
- Removed the bundled Harmony assembly from the 1.7 distribution in favor of the official Harmony dependency.
- Retained legacy version directories and preserved the original package ID to minimize disruption to dependent modules.

### Rendering and Compatibility

- Replaced the apparel painter's legacy Unity AssetBundle shader path with a native Waylith implementation.
- Ported the original three-channel color masking behavior to GLSL.
- Registered the shader through native `ShaderDef` and `ShaderTypeDef` XML definitions rather than embedding shader source in compiled code.
- Restored apparel rendering and color customization in RimWorld 1.7.
- Corrected pattern thumbnail texture selection to use the reference body type used by mask discovery, avoiding missing body-specific mask textures.

The native shader implementation is stored under `1.7/Shaders/Map/`, with its definitions under `1.7/Defs/`. Shader source can be inspected and maintained independently of the C# assemblies.

### Legacy Components and Source Transparency

The migration includes 12 locally compiled assemblies (11 original source projects and one reconstructed component), alongside 13 retained original legacy assemblies. No modified binaries from another unofficial continuation were incorporated into this migration.

`ExplosiveJump` was reconstructed as a maintainable C# project because its original source project was not available in the upstream repository. The reconstruction preserves the intended explosive landing functionality and introduces defensive handling of landing context. Compilation has succeeded; runtime behavior, including saving and loading during a jump, remains to be verified.

The remaining original legacy assemblies are retained rather than rewritten unnecessarily. Their runtime compatibility and component-specific redistribution rights are still subject to review. Source availability is not claimed for every historical assembly.

### Apparel Painter Improvements

The original individual item painter has been retained, with an additional multi-apparel interface for equipped paintable apparel.

- Live full-pawn preview with four-direction rotation.
- General and individual apparel tabs for three-channel color editing and pattern selection.
- Item-specific chapter presets, custom palettes shared with the original painter, palette thumbnails and confirmed custom palette deletion.
- Independent pending customization with **Save All**, **Revert All** and discard-on-close behavior.
- Reusable thumbnail materials and dedicated preview resource cleanup.

Left-click the **Color Apparel** gizmo to open the multi-apparel painter, or right-click it to access the original individual item menu. Supported unequipped apparel can still be painted through the original interface. General chapter presets preserve item-specific color schemes; weapons and non-paintable apparel are not modified.

The latest painter changes compile successfully and are undergoing final in-game acceptance testing.

### Documentation and Repository Maintenance

- Added XML documentation and explanatory comments throughout the migrated source projects.
- Improved code organization and documented compatibility-related implementation decisions.
- Updated mod metadata, supported version declarations, dependencies and preview artwork.
- Established an independent continuation repository, retaining original development history.
- Added licensing and attribution documentation, with detailed component-level review still pending.
- Prepared a collection-wide [development roadmap](ROADMAP.md).

## Requirements and Installation

### Required

- RimWorld 1.7.
- [Harmony (Steam Workshop)](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077) — [source repository](https://github.com/pardeike/HarmonyRimWorld).

Combat Extended and Vanilla Expanded Framework are not mandatory Framework dependencies. Individual content modules may have their own requirements.

### Manual Installation

1. Obtain a compatible repository revision or release containing the required compiled assemblies and resources.
2. Place the Framework folder inside the RimWorld `Mods` directory.
3. Install Harmony separately and load it before the Framework.
4. Disable the original GrimWorld Framework and any other replacement using the same package ID.
5. Enable this continuation and the compatible content modules you wish to use.

### Steam Workshop

A public Workshop release is planned after the Framework and existing content modules have been restored, tested and reviewed for redistribution permissions. This README does not announce an available Workshop release of the continuation.

## Compatibility

The original package ID is retained: `Grimworld.Framework`.

**Do not enable multiple Framework distributions with the same package ID simultaneously.** Maintaining this ID allows dependent modules to recognize the continuation without requiring unnecessary dependency changes.

| Component | Current status |
| --- | --- |
| Harmony | Required; external dependency |
| Core Framework projects | Migrated and compiled |
| Native apparel rendering | Demonstrated working in-game |
| Original and multi-apparel painters | Implemented; final regression testing pending |
| Legacy gameplay assemblies | Retained or reconstructed; runtime verification pending |
| Existing GrimWorld content modules | Individual migration and testing required |
| Combat Extended | Optional; compatibility audit and testing required |
| Vanilla Expanded Framework | Optional; compatibility testing required |

Existing saves and mod combinations cannot be guaranteed to work. Back up saves before replacing the Framework or updating game versions. Updating the Framework alone does not automatically migrate all dependent modules.

## Development Status and Roadmap

The initial source migration and build are complete, and apparel rendering and live customization have been demonstrated in-game. The latest painter build succeeded with zero errors and six pre-existing ColorPicker warnings relating to unused fields and an event.

Current priorities are to complete painter acceptance testing, conduct Framework-wide regression testing, establish the stable development workflow and restore the existing released content modules before publishing the collection on Steam Workshop.

After the initial release, planned projects include a separate Genetics Framework, restoration of Undying Legions (subject to permission), a separate Psychic Framework and further module-specific biological and gameplay expansions. Additional color palettes, compatibility improvements, bug fixes and future game version support are ongoing objectives rather than initial release blockers, except where fixes are required for existing functionality.

See [ROADMAP.md](ROADMAP.md) for the full collection-wide plan. Features and priorities may change; there are no guaranteed release dates.

## Development and Building

### Requirements

- .NET 10 SDK.
- Local RimWorld 1.7 installation and compatible Harmony assembly.
- Git and a C# development environment, such as Visual Studio Code, Visual Studio or JetBrains Rider.

The project files reference local RimWorld and Harmony assemblies. Adjust the reference paths for your installation if necessary. Game assemblies are not intended to be redistributed with the mod.

From the repository root, an example build command is:

```bash
dotnet build ./Source/ItemPainter/GW4KArmor/GW4KArmor.csproj -c Release
```

This builds the apparel painter and its ColorPicker project dependency into `1.7/Assemblies/`. Other source projects can be built through their respective project files.

### Repository Structure

| Path | Purpose |
| --- | --- |
| `Source/` | Available C# projects and historical shader source |
| `1.7/Assemblies/` | Compiled assemblies for RimWorld 1.7 |
| `1.7/Defs/` | Version-specific XML definitions |
| `1.7/Shaders/` | Native Waylith shader source |
| `1.4/`, `1.5/`, `1.6/` | Historical version directories |
| `About/` | Metadata and preview artwork |
| `Textures/` | Shared textures |
| `Languages/` | Localization resources |
| `LICENSE`, `NOTICE.md` | Licensing and attribution information |
| `ROADMAP.md` | Collection-wide development plan |

### Development Workflow

The planned permanent branching convention is:

```text
feature/* or fix/* -> staging -> main -> release
```

`main` is intended for stable, tested versions. `staging` will be used to integrate and test upcoming changes before release. Feature and fix branches isolate individual changes. Urgent fixes can be developed from `main` and merged back into staging after release.

The current migration and painter feature branches will be integrated before establishing this permanent workflow.

New or modified C# code should use American English naming, XML documentation for classes and members, meaningful inline comments, and organized regions where appropriate. Preserve compatibility, avoid unnecessary changes to existing definitions and review resource lifetimes when modifying rendering code.

## Bug Reports and Contributions

Bug reports, suggestions, compatibility testing, documentation, localization and code contributions are welcome. Artists interested in helping with textures, graphics or other visual assets are also welcome to reach out.

Please include the RimWorld version, Framework revision, active modules, relevant mod list, reproduction steps, expected and actual behavior, and relevant `Player.log` output. Screenshots are useful for rendering and interface issues.

Use the [continuation issue tracker](https://github.com/HarrowKrodarius/GrimWorld-Framework/issues) when enabled, rather than reporting continuation-specific problems to the original team. Contributions must respect the applicable licenses and retain attribution notices.

This is a personal passion project maintained alongside work, streaming and other commitments. The maintainer is a developer, not an artist; features requiring original textures, models or other artwork may take significantly longer to develop.

## AI-Assisted Development

AI tools, including ChatGPT, are used for debugging, log analysis, API investigation, code analysis, implementation and refactoring assistance, documentation, development planning, testing procedures and project preview artwork.

AI assistance is not a substitute for developer review. Changes are compiled, inspected and tested as applicable, and the maintainer remains responsible for development decisions and published releases. Source availability allows users to independently review the changes. AI assistance does not alter attribution or ownership of original contributions.

## Credits and Source Links

**Original GrimWorld Team and contributors:** credit for the original architecture, gameplay systems, code, assets, textures and artwork remains with their respective creators. This continuation exists because of their work and does not claim ownership of it. Existing individual and third-party credits remain applicable; detailed attribution review is ongoing.

**Harrow Krodarius:** unofficial continuation developer and maintainer, responsible for the 1.7 migration, technical modernization, new functionality and ongoing maintenance.

- [Original GrimWorld Framework repository](https://github.com/GrimWorld-40-000/GrimWorld-Framework)
- [Unofficial continuation repository](https://github.com/HarrowKrodarius/GrimWorld-Framework)
- [Maintainer profile](https://github.com/HarrowKrodarius)
- [Development roadmap](ROADMAP.md)

## Licensing

The original Framework's published license is [Creative Commons Attribution-NonCommercial-ShareAlike 4.0 International (CC BY-NC-SA 4.0)](https://creativecommons.org/licenses/by-nc-sa/4.0/).

Adaptations of material covered by that license are intended to follow its attribution, non-commercial and ShareAlike requirements. Modifications are licensed on the same terms to the extent that the maintainer holds the necessary rights. See [LICENSE](LICENSE) and [NOTICE.md](NOTICE.md).

Third-party components, code and assets may be subject to separate terms. The applicable redistribution permissions, including those for reconstructed and retained legacy components, must be verified before public release. The project's license does not grant rights to material beyond those held by its respective rights holders.

## Disclaimer

This non-commercial community continuation is unofficial and is not affiliated with, sponsored by or endorsed by the original GrimWorld development team, Ludeon Studios or Games Workshop. Warhammer 40,000 and associated intellectual property belong to their respective rights holders. Future development and game version support are provided on a best-effort basis.

---

*Preserving the original framework. Maintaining compatibility. Expanding its possibilities.*

**Unofficially continued by Harrow Krodarius.**
