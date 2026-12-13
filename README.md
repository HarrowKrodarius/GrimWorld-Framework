
# GrimWorld 40,000 - Framework [Unofficial Continuation]

![GrimWorld Framework - Unofficial Continuation](About/Preview.png)

![RimWorld](https://img.shields.io/badge/RimWorld-1.7-orange)
![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)
![Status](https://img.shields.io/badge/Status-Active_Development-green)
![Continuation](https://img.shields.io/badge/Continuation-Unofficial-yellow)
![License](https://img.shields.io/badge/License-CC_BY--NC--SA_4.0-lightgrey)

## About

GrimWorld Framework provides the core shared functionality used by the GrimWorld 40,000 collection of mods for RimWorld.

This repository is an independently maintained, unofficial continuation of the original GrimWorld Framework, maintained by **Harrow Krodarius**.

The project was initially established to restore compatibility with RimWorld 1.7, but its purpose extends beyond a single game version. The long-term goal is to maintain, improve and expand the framework as RimWorld continues to evolve.

### Project Goals

- Maintain compatibility with current and future RimWorld versions.
- Preserve the functionality and identity of the original framework.
- Resolve compatibility issues introduced by game updates.
- Improve existing systems and introduce additional features.
- Maintain publicly available and documented source code.
- Provide continued maintenance and bug fixes.
- Support the GrimWorld modding community.
- Preserve compatibility with existing GrimWorld modules wherever reasonably possible.

This continuation is based on the original publicly available GrimWorld Framework source code.

---

## Supported RimWorld Versions

| RimWorld Version | Status |
| --- | --- |
| 1.7 | Currently targeted and maintained |
| Future versions | Planned, subject to technical feasibility and available development time |
| 1.6 and earlier | Legacy files retained; not actively maintained by this continuation |

Future RimWorld versions will be supported where reasonably possible.

Support for future versions is not guaranteed immediately upon release, as game updates may require significant changes to the framework.

---

## RimWorld 1.7 Migration

The initial migration includes the following changes:

- Updated source projects for RimWorld 1.7.
- Migration to .NET 10.
- Updated project files and assembly references.
- Migration from legacy Unity asset bundle shaders to native Waylith shaders.
- Native three-color apparel mask shader implementation.
- Restoration of apparel textures and color customization.
- Updated Harmony integration.
- Removal of the bundled Harmony assembly from the RimWorld 1.7 distribution in favor of the official Harmony dependency.
- Framework compatibility fixes and improvements.
- Improved source code documentation and maintainability.

The original version directories are retained in the repository for historical reference.

The migration serves as the foundation for continued framework development and future RimWorld compatibility updates.

---

## New Feature: Multi-Apparel Painter

The original apparel painting system has been expanded with a new interface that allows players to customize multiple equipped apparel items simultaneously.

Instead of opening a separate painting window for every piece of armor, players can customize their pawn's equipped paintable apparel through a single interface.

### Full Pawn Preview

- Live preview of the selected pawn.
- Displays equipped apparel together.
- Four-direction pawn rotation.
- Immediate visual feedback when changing colors or patterns.
- Preview changes without immediately modifying actual apparel.
- Dedicated preview rendering.
- Non-destructive customization before saving.

### General Customization

The General tab allows players to customize multiple paintable apparel items simultaneously.

- Edit all three color channels.
- Apply individual color channels across all paintable apparel.
- Apply a uniform three-color scheme.
- Apply predefined chapter palettes.
- Preserve individual apparel patterns.
- Support mixed colors across different apparel pieces.

### Individual Apparel Customization

Each equipped paintable apparel item receives its own dynamically generated tab.

Individual apparel tabs allow players to:

- Customize an item's three color channels independently.
- Select available armor patterns.
- Preview patterns using currently selected colors.
- Apply individual chapter palettes.
- Preserve customization settings when switching between tabs.
- View pending changes through unsaved change indicators.

Non-paintable apparel is not modified by the customization system.

### Chapter Palette Support

Chapter presets are resolved individually for each apparel piece.

When selecting a chapter palette from the General tab, the painter attempts to find the corresponding preset for every equipped paintable apparel item.

This allows different armor pieces to retain their intended chapter-specific colors rather than forcing identical colors onto every item.

Apparel without a matching chapter preset remains unchanged.

### Custom Palettes

- Create and save custom three-color palettes.
- Overwrite existing custom palettes.
- Apply custom palettes to individual apparel items.
- Apply custom palettes across all equipped paintable apparel.
- Share custom palettes with the original individual item painter.

Custom palettes are stored within the current RimWorld game using the existing GrimWorld palette storage system.

Additional palette management features, including palette thumbnails and deletion controls, are part of continued development.

### Saving and Reverting

The multi-apparel painter maintains independent pending customization states for every paintable apparel item.

- **Save All:** Applies all pending apparel colors and patterns.
- **Revert All:** Restores apparel to its last saved customization.
- **Close:** Discards unsaved apparel customization changes.

Saving a custom palette is independent of saving apparel customization.

---

## How to Use the Apparel Painter

Select a player-controlled pawn wearing paintable GrimWorld apparel.

When the Color Apparel gizmo is available:

| Action | Function |
| --- | --- |
| Left-click Color Apparel | Open the multi-apparel painter |
| Right-click Color Apparel | Open the original individual item selection menu |
| Select General | Customize equipped paintable apparel |
| Select an apparel tab | Customize an individual apparel item |
| Select a color channel | Edit one of the three available colors |
| Select a pattern | Change the selected item's pending pattern |
| Select a chapter palette | Apply the corresponding chapter colors |
| Select a custom palette | Apply a saved three-color scheme |
| Save Palette | Create or overwrite a custom palette |
| Save All | Commit pending apparel customization |
| Revert All | Restore the last saved apparel customization |
| Close the window | Discard unsaved apparel customization |

The original individual item painter remains available, including painting supported apparel that is not currently equipped.

---

## Requirements

- A supported version of RimWorld.
- Harmony.

### Required Dependency

- [Harmony - Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077)
- [Harmony - GitHub](https://github.com/pardeike/HarmonyRimWorld)

Combat Extended and Vanilla Expanded Framework are not mandatory dependencies of GrimWorld Framework itself.

Existing load-order declarations for these mods have been retained.

Individual GrimWorld modules may have additional dependencies.

---

## Installation

### Steam Workshop

Once this unofficial continuation is available on Steam Workshop:

1. Subscribe to Harmony.
2. Subscribe to this unofficial continuation of GrimWorld Framework.
3. Disable the original GrimWorld Framework.
4. Enable this continuation in RimWorld's mod manager.
5. Ensure Harmony is loaded before GrimWorld Framework.
6. Enable the compatible GrimWorld modules you wish to use.

### Manual Installation

1. Download the appropriate release or compatible repository revision.
2. Extract the mod into your RimWorld `Mods` directory.
3. Ensure the extracted folder contains the `About` directory and the files required for your RimWorld version.
4. Install Harmony separately.
5. Disable the original GrimWorld Framework.
6. Enable this continuation in RimWorld's mod manager.

The directory structure for the RimWorld 1.7 version should resemble:

    RimWorld/
    └── Mods/
        └── GrimWorld-Framework/
            ├── About/
            │   ├── About.xml
            │   └── Preview.png
            ├── 1.7/
            │   ├── Assemblies/
            │   ├── Defs/
            │   └── Shaders/
            ├── Languages/
            ├── Source/
            └── Textures/

Always use a release or repository revision containing the compiled assemblies and resources required by your RimWorld version.

Future releases may introduce additional version-specific directories.

---

## Compatibility

| Component | Support |
| --- | --- |
| RimWorld 1.7 | Current target version |
| Future RimWorld versions | Planned |
| Harmony | Required |
| Native Waylith shaders | Implemented |
| Original apparel painter | Retained |
| Multi-apparel painter | Implemented |
| Existing GrimWorld modules | Individual compatibility may vary |
| Combat Extended | Compatibility requires testing |
| Vanilla Expanded Framework | Compatibility requires testing |

### Package ID

The original package ID has been retained:

    Grimworld.Framework

This allows existing GrimWorld modules to continue recognizing the framework as their dependency.

**Do not enable the original GrimWorld Framework and this unofficial continuation simultaneously.**

Both versions use the same package ID and are intended to provide the same core framework functionality.

Updating the framework does not automatically make every individual GrimWorld module compatible with newer RimWorld versions.

### Existing Saves

The continuation aims to preserve compatibility with existing GrimWorld data and functionality wherever possible.

However, compatibility with every existing save, mod combination, game version and GrimWorld module cannot be guaranteed.

Backing up your save before replacing or updating the framework is strongly recommended.

---

## Development

The source code is publicly available in the `Source` directory.

The RimWorld 1.7 continuation uses updated SDK-style C# project files targeting .NET 10.

Development requirements and target frameworks may change with future RimWorld versions.

### Current Development Requirements

- .NET 10 SDK.
- RimWorld 1.7 installation.
- Harmony assembly.
- Git.
- A suitable C# development environment, such as Visual Studio or JetBrains Rider.

Project files reference the required RimWorld and Harmony assemblies.

Depending on your installation directory, you may need to adjust the assembly reference paths before compiling.

### Building the Apparel Painter

From the repository root:

    dotnet build ./Source/ItemPainter/GW4KArmor/GW4KArmor.csproj -c Release

The currently configured output directory is:

    1.7/Assemblies/

### Source Code Organization

| Directory | Purpose |
| --- | --- |
| `Source/` | Framework C# source code |
| `Source/ItemPainter/` | Apparel painting and color picker systems |
| `1.7/Assemblies/` | Compiled RimWorld 1.7 assemblies |
| `1.7/Defs/` | Version-specific definitions |
| `1.7/Shaders/` | Native Waylith shader files |
| `About/` | Mod metadata and preview artwork |
| `Textures/` | Shared framework textures |
| `Languages/` | Localization files |

Additional version-specific directories may be introduced as support for future RimWorld releases is developed.

### Development Principles

Development of this continuation follows several core principles:

- Preserve existing framework functionality wherever possible.
- Avoid unnecessary breaking changes.
- Maintain compatibility with existing GrimWorld modules.
- Prefer publicly available and reviewable source code.
- Keep modifications understandable and maintainable.
- Test changes before considering them ready for release.
- Clearly document known limitations and compatibility issues.
- Respect the original developers and their contributions.

### Code Documentation

New and modified source code aims to follow consistent documentation conventions:

- XML documentation for classes, methods and properties.
- Parameter and return-value documentation where applicable.
- Inline comments explaining important implementation decisions.
- Organized regions for larger classes.
- Clear separation between saved state and temporary preview state.
- Appropriate cleanup of rendering resources.
- Documentation of compatibility-related changes.

The goal is to keep the framework understandable and maintainable for current and future contributors.

---

## Artificial Intelligence Usage Disclaimer

For transparency, AI-assisted tools, including ChatGPT, are used during the development and maintenance of this unofficial continuation.

These tools are primarily used for:

- Debugging and troubleshooting.
- Analyzing error messages, stack traces and game logs.
- Investigating compatibility issues.
- Understanding changes to game APIs and rendering systems.
- Reviewing and improving existing source code.
- Assisting with the implementation and refactoring of code.
- Writing and improving XML documentation and source code comments.
- Preparing README files, changelogs and other project documentation.
- Assisting with development planning and testing procedures.

AI is used as a development assistance tool rather than an autonomous developer or maintainer.

AI-generated suggestions and code are not assumed to be correct simply because they were generated by an AI tool. Changes are subject to developer review, compilation, runtime testing and further correction where necessary.

The project maintainer remains responsible for development decisions, implementation, testing and published releases.

The use of AI does not change the attribution or ownership of the original GrimWorld Framework or its contributors' work.

The original framework and its systems remain credited to their respective developers.

The source code is publicly available so that users and contributors can independently inspect, review and evaluate the changes made in this continuation.

As with any software project, bugs and unintended behavior may still occur. Users are encouraged to report reproducible issues through the project's issue tracker.

---

## Development Status

This continuation is under active development.

### Implemented

- [x] Initial RimWorld 1.7 source migration.
- [x] .NET 10 project migration.
- [x] Native Waylith three-color mask shader.
- [x] Restoration of apparel texture rendering.
- [x] Full pawn preview.
- [x] Four-direction pawn rotation.
- [x] General apparel color customization.
- [x] Individual apparel color customization.
- [x] Individual apparel pattern selection.
- [x] Chapter-specific palette handling.
- [x] Shared custom palette storage.
- [x] Custom palette saving and overwriting.
- [x] Save All and Revert All functionality.
- [x] Dynamic apparel tabs.
- [x] Unsaved change indicators.
- [x] Scout Armor pattern thumbnail correction.
- [x] Updated mod metadata and preview artwork.
- [x] Improved source code documentation.

### Ongoing Development

- [ ] Final palette thumbnail improvements.
- [ ] Custom palette deletion and confirmation.
- [ ] Additional interface improvements.
- [ ] Comprehensive framework regression testing.
- [ ] Testing additional GrimWorld modules.
- [ ] Testing compatibility with other frameworks and mods.
- [ ] Verification of third-party component redistribution permissions.
- [ ] Public Steam Workshop release preparation.

### Long-Term Development

- Continued support for future RimWorld versions.
- Ongoing compatibility maintenance.
- Bug fixes and performance improvements.
- Further improvements to existing framework systems.
- Additional features where appropriate.
- Community feedback and contributions.
- Improved technical documentation.

Implemented features may still require additional testing.

Development priorities may change depending on game updates, community feedback, technical feasibility and available development time.

---

## Bug Reports and Feature Requests

Bug reports, suggestions and contributions are welcome.

When reporting a bug, please include as much relevant information as possible:

- RimWorld version.
- GrimWorld Framework revision or release.
- Active GrimWorld modules.
- Relevant third-party mods.
- Steps to reproduce the issue.
- Expected behavior.
- Actual behavior.
- Screenshots, when applicable.
- Relevant sections of `Player.log`.

Please report issues through this continuation's repository once its issue tracker is enabled.

[GitHub Issues](https://github.com/HarrowKrodarius/GrimWorld-Framework/issues)

Please avoid reporting issues specific to this unofficial continuation to the original GrimWorld development team.

---

## Contributing

Contributions to this continuation are welcome.

Potential areas of contribution include:

- RimWorld compatibility fixes.
- Future game version migrations.
- Bug fixes.
- Code improvements.
- Performance improvements.
- User interface improvements.
- Localization.
- Documentation.
- Compatibility testing.
- Additional framework functionality.

Contributions should preserve compatibility with existing GrimWorld systems wherever reasonably possible.

New source code should be appropriately documented and follow the existing project structure.

Contributors should respect the applicable project licenses and retain existing attribution notices.

---

## Development and Credits

### Harrow Krodarius

**Unofficial Continuation Developer and Maintainer**

Responsible for:

- RimWorld 1.7 migration.
- .NET 10 migration.
- Native Waylith shader implementation.
- Apparel texture compatibility fixes.
- Multi-apparel painter development.
- Live pawn preview implementation.
- General and individual apparel customization.
- Framework compatibility improvements.
- Source code documentation.
- Continued development and maintenance.
- Future RimWorld compatibility work.

GitHub:

https://github.com/HarrowKrodarius

### GrimWorld Team

**Original Framework Developers**

Full credit goes to the original GrimWorld Team and its respective contributors for:

- Original GrimWorld Framework development.
- Original apparel painting system.
- Original framework architecture.
- Original gameplay systems.
- Original source code.
- Original assets, textures and artwork.
- Original functionality and supporting systems.

This continuation would not exist without the work of the original GrimWorld development team.

Existing individual contributor credits and third-party attribution notices remain applicable.

The intention of this project is to preserve and build upon their work, not to replace or claim ownership of their original contributions.

---

## Source Code and Development Links

### Unofficial Continuation

Maintained by Harrow Krodarius:

https://github.com/HarrowKrodarius/GrimWorld-Framework

### Original Framework

Developed by the GrimWorld Team:

https://github.com/GrimWorld-40-000/GrimWorld-Framework

### Bug Reports and Feature Requests

https://github.com/HarrowKrodarius/GrimWorld-Framework/issues

---

## License

The original GrimWorld Framework's published license is:

**Creative Commons Attribution-NonCommercial-ShareAlike 4.0 International (CC BY-NC-SA 4.0)**

https://creativecommons.org/licenses/by-nc-sa/4.0/

This continuation is intended to comply with the applicable original licensing conditions, including:

- Attribution to the original creators.
- Non-commercial distribution.
- Distribution of adaptations under the same applicable license.
- Clear identification of modifications.
- Preservation of applicable attribution and licensing notices.

Where applicable, modifications made as part of this continuation are distributed under the same CC BY-NC-SA 4.0 license.

Third-party components remain subject to their respective licenses and redistribution requirements.

The original assets and source code remain credited to their respective creators.

The licensing of individual bundled third-party components must be verified before public redistribution.

---

## Disclaimer

This project is an unofficial, independently maintained continuation of GrimWorld Framework.

It is not affiliated with, sponsored by or endorsed by:

- The original GrimWorld development team.
- Ludeon Studios.
- Games Workshop.

Warhammer 40,000 and its associated intellectual property belong to their respective rights holders.

This project is intended as a non-commercial community modification for RimWorld.

No ownership of the original GrimWorld Framework, Warhammer 40,000 intellectual property or third-party assets is claimed.

Future development and compatibility updates are provided on a best-effort basis.

---

*Preserving the original framework. Maintaining compatibility. Expanding its possibilities.*

**Unofficially continued by Harrow Krodarius.**
