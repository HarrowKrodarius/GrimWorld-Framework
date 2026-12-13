
# GrimWorld 40,000 - Framework [Unofficial Continuation]

![RimWorld](https://img.shields.io/badge/RimWorld-1.7-orange)
![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)
![Status](https://img.shields.io/badge/Status-Active_Development-green)
![Unofficial](https://img.shields.io/badge/Continuation-Unofficial-yellow)

## About

GrimWorld Framework provides the core shared functionality used by the GrimWorld 40,000 collection of mods for RimWorld.

This repository is an independently maintained, unofficial continuation of the original GrimWorld Framework, maintained by **Harrow Krodarius**.

The primary goals of this continuation are to:

- Restore compatibility with RimWorld 1.7.
- Preserve the functionality of the original framework.
- Resolve compatibility issues introduced by newer game versions.
- Improve existing systems and introduce additional features.
- Keep the source code publicly available.
- Provide continued maintenance and bug fixes.

This continuation is based on the original publicly available GrimWorld Framework source code.

---

## RimWorld 1.7 Migration

The migration includes the following changes:

- Updated source projects for RimWorld 1.7.
- Migration to .NET 10.
- Updated project files and assembly references.
- Migration from legacy Unity asset bundle shaders to native Waylith shaders.
- Native three-color apparel mask shader implementation.
- Restoration of apparel textures and color customization.
- Updated Harmony integration.
- Removal of the bundled Harmony assembly from the RimWorld 1.7 distribution in favor of the official Harmony dependency.
- Compatibility fixes and code improvements.
- Improved source code documentation and maintainability.

The original version directories are retained in the repository for historical reference.

The unofficial continuation officially targets RimWorld 1.7 only.

---

## New Feature: Multi-Apparel Painter

The original apparel painting system has been expanded with a new interface that allows players to customize multiple equipped apparel items simultaneously.

Instead of opening a separate painting window for every piece of armor, players can customize their pawn's equipped paintable apparel through a single interface.

### Full Pawn Preview

- Live preview of the selected pawn.
- Displays equipped apparel together.
- Four-direction pawn rotation.
- Immediate visual feedback when changing colors or patterns.
- Preview changes without immediately modifying the actual apparel.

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
- Preview patterns using the currently selected colors.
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

Additional palette management and thumbnail improvements are part of ongoing development.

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
| Select General | Customize all equipped paintable apparel |
| Select an apparel tab | Customize an individual apparel item |
| Select a pattern | Change the selected item's pending pattern |
| Select a chapter palette | Apply the corresponding chapter colors |
| Save All | Commit pending apparel customization |
| Revert All | Restore the last saved apparel customization |

The original individual item painter remains available, including painting supported apparel that is not currently equipped.

---

## Requirements

- RimWorld 1.7
- Harmony

### Required Dependency

[Harmony - Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077)

[Harmony - GitHub](https://github.com/pardeike/HarmonyRimWorld)

Combat Extended and Vanilla Expanded Framework are not mandatory dependencies of GrimWorld Framework itself.

Existing load-order declarations for these mods have been retained.

Individual GrimWorld modules may have additional dependencies.

---

## Installation

### Steam Workshop

Once the unofficial continuation is available on Steam Workshop:

1. Subscribe to Harmony.
2. Subscribe to this unofficial continuation of GrimWorld Framework.
3. Disable the original GrimWorld Framework.
4. Enable this continuation in RimWorld's mod manager.
5. Ensure Harmony is loaded before GrimWorld Framework.
6. Enable the compatible GrimWorld modules you wish to use.

### Manual Installation

1. Download the appropriate version of this repository.
2. Extract the repository into your RimWorld `Mods` directory.
3. Ensure the extracted folder contains the `About` and `1.7` directories.
4. Install Harmony separately.
5. Disable the original GrimWorld Framework.
6. Enable this continuation in RimWorld's mod manager.

The resulting directory structure should resemble:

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

Use a revision or branch containing the required RimWorld 1.7 updates and compiled assemblies.

---

## Compatibility

| Component | Support |
| --- | --- |
| RimWorld 1.7 | Target version |
| RimWorld 1.6 and earlier | Not supported by this continuation |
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

Updating the framework does not automatically make every individual GrimWorld module compatible with RimWorld 1.7.

### Existing Saves

The continuation aims to preserve compatibility with existing GrimWorld data and functionality wherever possible.

However, compatibility with every existing save, mod combination and GrimWorld module cannot be guaranteed.

Backing up your save before replacing the original framework is strongly recommended.

---

## Development

The source code is publicly available in the `Source` directory.

The continuation uses updated SDK-style C# project files targeting .NET 10.

### Development Requirements

- .NET 10 SDK
- RimWorld 1.7 installation
- Harmony assembly
- Git
- A suitable C# development environment, such as Visual Studio or JetBrains Rider

Project files reference the required RimWorld and Harmony assemblies.

Depending on your installation directory, you may need to adjust the assembly reference paths before compiling.

### Building the Apparel Painter

From the repository root:

    dotnet build ./Source/ItemPainter/GW4KArmor/GW4KArmor.csproj -c Release

The configured output directory is:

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

### Code Documentation

New and modified source code aims to follow consistent documentation conventions:

- XML documentation for classes, methods and properties.
- Parameter and return-value documentation where applicable.
- Inline comments explaining important implementation decisions.
- Organized regions for larger classes.
- Clear separation between saved state and temporary preview state.
- Appropriate cleanup of rendering resources.

The goal is to keep the framework understandable and maintainable for future contributors.

---

## Development Status

This continuation is under active development.

### Implemented

- [x] RimWorld 1.7 source migration.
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

### Ongoing Development

- [ ] Final palette thumbnail improvements.
- [ ] Custom palette deletion and confirmation.
- [ ] Final interface polish.
- [ ] Comprehensive framework regression testing.
- [ ] Testing additional GrimWorld modules.
- [ ] Testing compatibility with other frameworks and mods.
- [ ] Verification of third-party component redistribution permissions.
- [ ] Public Steam Workshop release preparation.
- [ ] Continued maintenance and bug fixes.

Implemented features may still require additional testing.

This list will be updated as development progresses.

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
- Relevant sections of Player.log.

Please report issues through this continuation's repository once its issue tracker is enabled.

[GitHub Issues](https://github.com/HarrowKrodarius/GrimWorld-Framework/issues)

Please avoid reporting issues specific to this unofficial continuation to the original GrimWorld development team.

---

## Contributing

Contributions to this continuation are welcome.

Potential areas of contribution include:

- RimWorld compatibility fixes.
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

## Source Code

### Unofficial Continuation

Maintained by Harrow Krodarius:

https://github.com/HarrowKrodarius/GrimWorld-Framework

### Original Framework

Developed by the GrimWorld Team:

https://github.com/GrimWorld-40-000/GrimWorld-Framework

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

Third-party components remain subject to their respective licenses and redistribution requirements.

The original assets and source code remain credited to their respective creators.

The licensing of individual bundled third-party components must be verified before public redistribution.

---

## Disclaimer

This project is an unofficial, independently maintained continuation of GrimWorld Framework.

It is not affiliated with, sponsored by or endorsed by the original GrimWorld development team, Ludeon Studios or Games Workshop.

Warhammer 40,000 and its associated intellectual property belong to their respective rights holders.

This project is intended as a non-commercial community modification for RimWorld.

---

*Preserving the original framework. Maintaining compatibility. Expanding its possibilities.*
