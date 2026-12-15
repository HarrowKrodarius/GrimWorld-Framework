# Licensing and Attribution Notice

## Project

GrimWorld 40,000 - Framework [Unofficial Continuation]

## Original Development

Full credit for the original GrimWorld Framework goes to the
GrimWorld Team and its respective contributors.

This includes the original framework architecture, source code,
gameplay systems, apparel painting functionality, textures,
assets and supporting systems.

Original repository:
https://github.com/GrimWorld-40-000/GrimWorld-Framework

Original Steam Workshop publication:
https://steamcommunity.com/sharedfiles/filedetails/?id=3119805903

All existing copyright, licensing and contributor notices
remain applicable.

### Original Contributor Attribution

The following contributions are documented in the original
Workshop description, source code, project metadata or
preserved development history.

| Contributor | Documented Contribution |
| --- | --- |
| Clashgore | Project founder, management, balancing and descriptions |
| Maxim | Coding and C# development |
| Alite | Programming |
| Epicguru | Coding, C# development and original ColorPicker |
| Telefonmast | Commissioned modifications to the original painting tools |
| BlackMarket420 | Apparel set functionality and weapon stance switching |
| Taranchuk | Apparel set functionality |
| Sandwish | Shield parry functionality |
| Eridanus22 | Original legacy quest system |

### Additional Development Contributors

The preserved Git history also records contributions under
the following names:

- KennonNichols
- aranmaso
- atxmatt2510
- Matt
- AlexisPopcorn
- doop0707
- Robert
- DimonSever000
- LazyEpsilon
- TwoLargeGayMen
- AlmaHue
- Elliot Thomas
- Patrick Pedersen
- YasinAhmet

Some contributor names may represent alternate identities
used by the same individual.

Inclusion in this list acknowledges recorded development
contributions without assigning ownership or specific
component authorship.

This list is not necessarily exhaustive.

Additional attribution will be incorporated as original
contributions and component histories are identified.

## Unofficial Continuation

Maintained by Harrow Krodarius (2026 onwards).

Continuation repository:
https://github.com/HarrowKrodarius/GrimWorld-Framework

Contributions to this continuation include:

- RimWorld 1.7 migration.
- Support for future RimWorld versions where technically feasible.
- .NET 10 migration.
- Native Waylith shader implementation.
- Apparel texture compatibility fixes.
- Multi-apparel painter development.
- Live pawn preview and customization features.
- Individual apparel color and pattern customization.
- Improved chapter and custom palette functionality.
- Apparel mask discovery and clipboard resolution fixes.
- Reconstruction of the ExplosiveJump, GarageDoors, WeaponSwitch and ShieldApparelFix source projects.
- Maintained equipment restriction, parry and Chamber compatibility corrections.
- Shared definition ownership and conditional patch corrections.
- Isolated runtime diagnostic tooling (not part of the distributed Framework).
- Framework compatibility improvements.
- Bug fixes and performance improvements.
- Centralized MSBuild configuration.
- Unified build and assembly verification tooling.
- Internal project dependency improvements.
- Source code documentation.
- Technical documentation and assembly inventories.
- Preservation of inactive historical quest functionality.
- Continued development and maintenance.

This continuation aims to preserve and build upon the
original developers' work without claiming ownership of
their contributions.

## License

SPDX-License-Identifier: CC-BY-NC-SA-4.0

Creative Commons Attribution-NonCommercial-ShareAlike
4.0 International.

The original GrimWorld Framework Workshop description
identifies CC BY-NC-SA 4.0 as its published license.

Material originally licensed under CC BY-NC-SA 4.0
remains subject to that license.

Modifications contributed by Harrow Krodarius to that
material are distributed under the same license, to the
extent that the maintainer holds the necessary rights.

The full license text is provided in the LICENSE file.

Official license:
https://creativecommons.org/licenses/by-nc-sa/4.0/

Full legal text:
https://creativecommons.org/licenses/by-nc-sa/4.0/legalcode

The presence of the LICENSE file does not establish that
every historical assembly, external dependency, asset or
third-party contribution is covered by the same license.

## Component-Specific Attribution

### Apparel Painter and ColorPicker

The original painting tools contain documented
contributions from Epicguru and Telefonmast.

The existing project metadata and source attribution
identify Epicguru as the original author and Telefonmast
as responsible for commissioned modifications.

The continuation preserves these original contributions
while introducing RimWorld 1.7 compatibility improvements,
native Waylith rendering and multi-apparel customization.

Original source attribution and copyright notices
remain applicable.

### Native Waylith Shader

The native Waylith shader is an adaptation of the
original GrimWorld three-color masking implementation.

Credit for the original shader behavior remains with
the original GrimWorld developers and contributors.

The RimWorld 1.7 GLSL adaptation was developed as part
of the unofficial continuation.

The historical Unity shader source is retained for
reference and preservation.

### ExplosiveJump

The ExplosiveJump component was originally distributed
with the GrimWorld Framework.

Its original source project was not available among the
upstream source projects inspected during migration.

The continuation reconstructs the component as a
maintainable C# project using the retained original
implementation as a reference.

The original functionality and contribution remain
attributed to their respective original rights holders.

Individual original authorship and applicable
redistribution permissions remain subject to review.

The reconstruction does not imply ownership of the
original implementation.

### GarageDoors, WeaponSwitch and ShieldApparelFix

These components were reconstructed using retained original implementations as references. Their original functionality and contributions remain attributed to the respective original rights holders. BlackMarket420 is credited for original weapon stance switching in the documented contributor list above; this does not establish exclusive authorship of the entire WeaponSwitch assembly. Component-specific authorship and redistribution permissions remain subject to review. The redundant historical Vehicles_of_Grimworld implementation is excluded from the active 1.7 distribution, but historical files remain preserved. The continuation does not claim ownership of original implementations.

### Legacy Quest System

Original contributor: Eridanus22.

The original parent-faction and Deathwatch quest
functionality has been preserved and migrated to .NET 10.

The migrated quest assembly is intentionally excluded
from the active RimWorld 1.7 distribution.

Future restoration will retain original attribution
and applicable licensing requirements.

### Retained Legacy Assemblies

The RimWorld 1.7 Framework retains nine original
binary-only assemblies from the historical RimWorld 1.6
distribution.

These assemblies have been verified as byte-for-byte
identical to their retained historical counterparts.

Their inclusion does not establish that all components
have available source code, verified runtime compatibility
or independently verified redistribution permissions.

Component-specific authorship and licensing information
will be reviewed before public release.

See [ASSEMBLIES.md](ASSEMBLIES.md) for the complete
assembly inventory.

## External Dependencies

### Harmony

Project:
https://github.com/pardeike/Harmony

RimWorld integration:
https://github.com/pardeike/HarmonyRimWorld

Steam Workshop:
https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077

License: MIT.

Harmony is an external runtime and compilation dependency.

The active RimWorld 1.7 Framework distribution does not
bundle its own Harmony assembly.

Historical version directories retain their original
distributed files.

The licensing notices associated with historical bundled
dependencies remain subject to preservation and review.

### Krafs.Publicizer

Developer: Krafs.

Project:
https://github.com/krafs/Publicizer

Package:
https://www.nuget.org/packages/Krafs.Publicizer/2.3.0

Version: 2.3.0.

License: MIT.

Publicizer is used as a build-time dependency by
GW4KArmor and the isolated legacy quest project.

The Publicizer library is not distributed as a separate
active Framework assembly.

### RimWorld and Game Assemblies

RimWorld is developed by Ludeon Studios.

Game assemblies are referenced from a local RimWorld
installation for compilation.

The Framework does not distribute copies of the game
assemblies in its active RimWorld 1.7 assembly directory.

The continuation does not claim ownership of RimWorld,
its code, assets or associated intellectual property.

### Historical Unity Development Resources

Historical Unity shader project files are preserved as
part of the original Framework development history.

Unity tooling, packages and third-party development
resources remain subject to their own applicable terms.

## Third-Party Material

Third-party components, libraries, assets and
contributions remain subject to their respective
licenses and attribution requirements.

Nothing in this notice grants rights to third-party
material beyond those granted by its respective
rights holders.

Existing copyright, licensing and attribution notices
must be preserved.

## Redistribution Review

The following matters remain subject to review before
a public release of the continuation:

- Component-specific permissions for retained legacy
  assemblies.
- Original authorship and redistribution permissions
  for reconstructed components.
- Applicable licenses for historical bundled dependencies.
- Third-party source code and asset permissions.
- Original textures, artwork and other visual assets.
- Module-specific licensing and contributor attribution.
- Applicable rights relating to Warhammer 40,000
  intellectual property.

Public source availability alone is not treated as
permission to redistribute or modify material.

The original Framework's published license is not
automatically assumed to cover separately licensed
components, other GrimWorld modules or unreleased
development projects.

Local development, compilation and testing do not
establish public redistribution clearance.

## AI-Assisted Development

For transparency, AI-assisted tools,
are used during the development and maintenance of
this continuation.

Their use includes:

- Debugging and troubleshooting.
- Analysis of game logs, errors and stack traces.
- Investigation of compatibility issues.
- Code analysis and review.
- Implementation and refactoring assistance.
- XML documentation and source code comments.
- README files and technical documentation.
- Development planning and testing procedures.
- Assistance with updating project preview artwork.

AI is used as a development assistance tool, not as
an autonomous developer or maintainer.

AI-assisted changes are subject to developer review,
compilation and runtime testing where applicable.

Harrow Krodarius remains responsible for development
decisions, maintenance, testing and published releases.

The use of AI does not alter the attribution or
ownership of the original GrimWorld developers'
contributions.

## Unofficial Status

This project is an independently maintained,
unofficial continuation of GrimWorld Framework.

It is not affiliated with, sponsored by or endorsed by:

- The original GrimWorld development team.
- Ludeon Studios.
- Games Workshop.

Warhammer 40,000 and its associated intellectual
property belong to their respective rights holders.

No ownership of the original GrimWorld Framework,
Warhammer 40,000 intellectual property or third-party
assets is claimed.

This project is intended as a non-commercial
community modification for RimWorld.

## Future Development

Continued maintenance and support for future RimWorld
versions are provided on a best-effort basis, subject
to technical feasibility, available development time
and applicable permissions.

---

Preserving the original framework.
Maintaining compatibility.
Expanding its possibilities.

Unofficially continued by Harrow Krodarius.
