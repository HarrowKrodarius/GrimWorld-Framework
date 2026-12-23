# GrimWorld 40,000 — Module List

For the most up-to-date information regarding migration progress, planned features, compatibility fixes, known issues and upcoming development, please consult the [GrimWorld Development Board](https://github.com/users/HarrowKrodarius/projects/2). The development board is the primary source for current development status across the GrimWorld collection.

This document provides an overview of the GrimWorld 40,000
Unofficial Continuation, its modules, repositories and current
RimWorld 1.7 migration status.

Each module is maintained independently while sharing functionality
through the appropriate GrimWorld frameworks.

## Development Status

- 🟢 **Complete:** Migration and required testing completed within the documented development scope; release requirements may remain pending.
- 🟡 **In Progress:** Migration or regression testing underway.
- ⚪ **Pending:** Migration has not yet started.
- 🔵 **Planned:** Future development or restoration project.

## Dependency and Release Model

Framework remains independently loadable with Harmony. Core Imperialis requires Framework and Vanilla Expanded Framework. Every other Imperial GrimWorld content module must explicitly declare both Framework and Core Imperialis as dependencies; non-Imperial races get their own faction core instead (Core-Necrodermis for the Necrons); additional dependencies are declared only where required. Framework owns reusable technical infrastructure and generic gameplay systems; Core owns shared Imperial content and definitions; faction modules own faction-specific content. Optional integrations must be conditionally loaded. This is the target architecture; existing module metadata is standardized during its migration.

Phase 01 restores and standardizes Framework and the nine existing content modules. Phase 02 is the initial collection-wide Workshop release. Phase 03 modernizes remaining legacy code, Phase 04 establishes the Genetics and Constructs Framework, Phase 05 builds the Necrons from scratch, with their Core-Necrodermis faction core and expansions ([NECRONS.md](NECRONS.md)), Phase 06 expands existing module genetics and Phase 07 establishes Psychic Framework. See [ROADMAP.md](ROADMAP.md).

## Main Framework

| Module | Description | Status | Repositories |
| --- | --- | --- | --- |
| GrimWorld Framework | Shared gameplay mechanics, equipment systems, rendering and apparel customization. | 🟢 Phase 01 foundation accepted; released as 1.0.0 | [Continuation](https://github.com/HarrowKrodarius/GrimWorld-Framework) · [Original](https://github.com/GrimWorld-40-000/GrimWorld-Framework) |

## Existing Content Modules

These modules were restored for RimWorld 1.7 and released on the
Steam Workshop as version 1.0.0 on 2026-12-22.

| Module | Description | Status | Repositories |
| --- | --- | --- | --- |
| Core Imperialis | Shared Imperial infrastructure, resources, buildings, equipment and research. | 🟢 Phase 01 accepted; released as 1.0.0 | [Continuation](https://github.com/HarrowKrodarius/Core-Imperialis) · [Original](https://github.com/GrimWorld-40-000/Core-Imperialis) |
| Aspectus Imperialis | Imperial visual customization, decoration and aesthetics. | 🟢 Phase 01 technically accepted; released as 1.0.0 | [Continuation](https://github.com/HarrowKrodarius/Aspectus-Imperialis) · [Original](https://github.com/GrimWorld-40-000/Aspectus-Imperialis) |
| Hammer of the Imperium | Astra Militarum equipment, weapons, vehicles and military infrastructure. | 🟢 Phase 01 technically accepted; released as 1.0.0 | [Continuation](https://github.com/HarrowKrodarius/Hammer-of-the-Imperium) · [Original](https://github.com/GrimWorld-40-000/Hammer-of-the-Imperium) |
| Regiments of Renown | Additional Astra Militarum regiments and specialized equipment. | 🟢 Phase 01 technically accepted; released as 1.0.0 | [Continuation](https://github.com/HarrowKrodarius/Regiments-of-Renown) · [Original](https://github.com/GrimWorld-40-000/Regiments-of-Renown) |
| Dead Men | Death Korps of Krieg equipment and faction-specific content. | 🟢 Phase 01 technically accepted; released as 1.0.0 | [Continuation](https://github.com/HarrowKrodarius/Dead-Men) · [Original](https://github.com/GrimWorld-40-000/Dead-Men) |
| Angels of Death | Adeptus Astartes armor, weapons, equipment and gameplay systems. | 🟢 Phase 01 accepted; released as 1.0.0 | [Continuation](https://github.com/HarrowKrodarius/Angels-of-Death) · [Original](https://github.com/GrimWorld-40-000/Angels-of-Death) |
| Scattered Sons | Additional Space Marine chapter-specific equipment and content. | 🟢 Phase 01 technically accepted; released as 1.0.0 | [Continuation](https://github.com/HarrowKrodarius/Scattered-Sons) · [Original](https://github.com/GrimWorld-40-000/Scattered-Sons) |
| Talons of the Emperor | Adeptus Custodes and Sisters of Silence equipment and gameplay content. | 🟢 Phase 01 technically accepted; released as 1.0.0 | [Continuation](https://github.com/HarrowKrodarius/Talons-of-the-Emperor) · [Original](https://github.com/GrimWorld-40-000/Talons-of-the-Emperor) |
| Masters of Mankind | Imperial legendary characters, equipment and unique gameplay mechanics. | 🟢 Phase 01 technically accepted; released as 1.0.0 | [Continuation](https://github.com/HarrowKrodarius/Masters-of-Mankind) · [Original](https://github.com/GrimWorld-40-000/Masters-of-Mankind) |

## Planned Additional Frameworks

These frameworks will be developed as separate, independently
installable mods.

| Module | Description | Status | Repository |
| --- | --- | --- | --- |
| GrimWorld Genetics and Constructs Framework | Shared genetic, racial, anatomical and biological gameplay systems, plus shared construct control (Biotech-based). First version written new as part of the Necron project. | 🔵 Planned | Not yet established |
| GrimWorld Psychic Framework | Shared psychic abilities, Warp mechanics, psychic suppression and null fields. | 🔵 Planned | Not yet established |

Neither framework will be a mandatory dependency of the main
GrimWorld Framework.

Individual content modules may require or optionally integrate with
these frameworks depending on their functionality. The collection keeps at most three frameworks: the main Framework, Genetics and Constructs, and Psychic.

## Planned Faction Cores

| Module | Description | Status | Repository |
| --- | --- | --- | --- |
| Core-Necrodermis | Necron faction core: Necron-wide code, base definitions, shared textures and Necron vehicle infrastructure. Requires Framework and Genetics and Constructs; never Core Imperialis. | 🔵 Planned (Phase 05) | Not yet established |

## Planned Necron Modules

The Necrons are built from scratch. The original team's Undying Legions module is not restored, and none of its content is used. Legions Awakened comes first; the others are optional and ship as their art becomes available. See [NECRONS.md](NECRONS.md).

| Module | Description | Status | Repository |
| --- | --- | --- | --- |
| Legions Awakened | The Necron module, a new faction: units, weapons, buildings, research and raids. RimWorld 1.7 only. Requires Framework, the Genetics and Constructs Framework and Core-Necrodermis. | 🔵 Planned (Phase 05) | [Repository](https://github.com/HarrowKrodarius/Legions-Awakened) |
| Destroyer Cult | Destroyer units and the Destroyer madness mechanic. Requires Core-Necrodermis; Legions Awakened optional. | 🔵 Planned | Not yet established |
| Canoptek Court | New Canoptek constructs under Cryptek command. Requires Core-Necrodermis; Legions Awakened optional. | 🔵 Planned | Not yet established |
| Tomb questline (name open) | Optional endgame: an awakened tomb spawns a new dynasty to survive or, under a Necron noble, take over. Requires Legions Awakened. | 🔵 Planned | Not yet established |
| Aspectus Necrontyr | Necron construction and decor set. Requires Framework only; necrodermis variants with Core-Necrodermis. | 🔵 Planned | Not yet established |

## Conditional Future Content Modules

| Module | Description | Status | Repository |
| --- | --- | --- | --- |
| Adeptus Mechanicus | Potential faction expansion after the Necrons. | 🔵 Conditional; volunteer artists required | Not established |

Adeptus Mechanicus is a conditional future faction module, to be considered after the Necrons. Development depends on recruiting volunteer artists and applicable permissions. No repository, implementation scope or release date is committed. Framework and Core Imperialis would be required; other dependencies remain to be evaluated. It is not part of Phase 01 restoration or Phase 02 release.

## Collection Summary

| Category | Count |
| --- | ---: |
| Main Framework | 1 |
| Existing content modules | 9 |
| Current collection repositories | 10 |
| Planned additional frameworks | 2 |
| Planned faction cores | 1 |
| Planned Necron modules | 5 |
| **Planned total (excluding conditional modules)** | **18** |
| Conditional future content modules | 1 |
| Potential total if Adeptus Mechanicus proceeds | 19 |

## Project Documentation

- [Framework README](README.md)
- [Development Roadmap](ROADMAP.md)
- [Necron Roadmap](NECRONS.md)
- [Assembly Inventory](ASSEMBLIES.md)
- [Build Instructions](BUILDING.md)
- [Mod Compatibility List](COMPATIBILITY.md)
- [Attribution and Notices](NOTICE.md)
- [License](LICENSE)

## Project Links

- [Unofficial Continuation — Harrow Krodarius](https://github.com/HarrowKrodarius)
- [Original GrimWorld Development Organization](https://github.com/GrimWorld-40-000)

Migration status does not establish complete third-party compatibility
or readiness for public distribution.

All public releases remain subject to testing, attribution and
applicable redistribution permissions.
