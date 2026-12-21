# GrimWorld 40,000 — Mod Compatibility

For the most up-to-date information regarding migration progress, planned features, compatibility fixes, known issues and upcoming development, please consult the [GrimWorld Development Board](https://github.com/users/HarrowKrodarius/projects/2). The development board is the primary source for current development status across the GrimWorld collection.

This document tracks third-party mod compatibility with the
GrimWorld 40,000 Unofficial Continuation for RimWorld 1.7.

Compatibility is assessed per module and functionality. Unlisted mods
are considered untested, not necessarily incompatible.

## Compatibility Status

- 🟢 **Compatible:** Tested and working within the specified scope.
- 🟡 **Semi-Compatible:** Working with known issues or limitations.
- 🔴 **Incompatible:** Causes significant functionality issues.
- 🔵 **Patch Required:** Requires an additional compatibility patch.
- ⚪ **Untested:** Compatibility has not yet been established.

## Compatibility List

| Mod | Status | GrimWorld Module | Functionality | Notes |
| --- | --- | --- | --- | --- |
| [Combat Extended (CE)](https://github.com/CombatExtended-Continued/CombatExtended) | 🟢 Compatible | Most existing modules | Combat, weapons, armor and equipment | Compatibility is primarily maintained by the Combat Extended team. Some modules have outstanding compatibility issues. Native GrimWorld support may be introduced in the future. |
| [Vault-Tec - Handy things for your vault!](https://steamcommunity.com/sharedfiles/filedetails/?id=1888778429) | 🟡 Semi-Compatible | Core Imperialis | Wall construction and research | Vault-Tec declares a duplicate `Name="Wall"` XML inheritance name, which can cause Imperial walls to inherit the Vault-Tec Blueprints research requirement. This is a pre-existing third-party conflict. |
| [[FSF] Complex Jobs](https://steamcommunity.com/sharedfiles/filedetails/?id=2069684319) | 🟢 Compatible | Framework, Core Imperialis, Angels of Death, Hammer of the Imperium, Talons of the Emperor, Scattered Sons, Masters of Mankind | Work types and work tab | Native GrimWorld patches move the GrimWorld benches into the matching Complex Jobs work types. See below. |

## Combat Extended

Combat Extended (CE) supports RimWorld 1.7 and remains an optional
dependency for the GrimWorld collection.

### Current Compatibility

For most existing GrimWorld modules, Combat Extended compatibility
is provided through patches maintained by the Combat Extended team
within Combat Extended itself.

Credit for these compatibility patches belongs to the Combat
Extended team and its respective contributors.

The unofficial continuation aims to preserve compatibility with
existing patches by maintaining original package IDs, definition
names and gameplay functionality wherever practical.

Existing Combat Extended conversion patches will not be duplicated
or replaced unnecessarily.

### Upstream Supported Modules

According to the Combat Extended team's supported third-party mod
list, the following original GrimWorld modules receive built-in
compatibility support:

| GrimWorld Module | Upstream CE Support |
| --- | --- |
| GrimWorld Framework | Not explicitly listed |
| Core Imperialis | Supported |
| Hammer of the Imperium | Supported |
| Regiments of Renown | Supported |
| Angels of Death | Supported |
| Aspectus Imperialis | Not explicitly listed |
| Masters of Mankind | Not explicitly listed |
| Scattered Sons | Supported |
| Talons of the Emperor | Supported |
| Dead Men | Supported |
| Undying Legions | Not explicitly listed |

Absence from the upstream compatibility list does not automatically
indicate incompatibility or that a dedicated patch is required.

Upstream support for an original module does not automatically
establish complete compatibility with every revision of the
unofficial continuation.

Source:

[Combat Extended - Supported Third-Party Mods](https://github.com/CombatExtended-Continued/CombatExtended/blob/Development/SupportedThirdPartyMods.md)

### Module-Specific Compatibility

Some individual GrimWorld modules have outstanding compatibility
issues despite Combat Extended supporting RimWorld 1.7.

Known issues involving ammunition definitions, turret configurations
and melee weapons will be reviewed during the migration of their
respective content modules.

Targeted Framework startup and gameplay testing has successfully
been performed with and without Combat Extended.

Weapon switching, equipment restrictions, shield functionality and
other selected gameplay systems have been tested within the current
development environment.

Compatibility will continue to be assessed individually during
each module migration.

These results do not imply that every item, weapon, turret or
gameplay mechanic across the collection has been independently tested.

### Future Native Support

Native Combat Extended compatibility, maintained directly within
the GrimWorld repositories, may be introduced in the future.

Potential development includes:

- Conditional module-specific compatibility patches.
- Improved weapon and ammunition integration.
- Armor and equipment compatibility improvements.
- Compatibility for new GrimWorld gameplay systems.
- Compatibility with future genetic and psychic mechanics.
- Coordination with the Combat Extended development team.

Any native integration must avoid conflicting with existing
Combat Extended patches and remain optional.

Introducing native Combat Extended support is not a requirement
for the initial Steam Workshop release in Phase 02.

### Reporting Combat Extended Issues

Issues originating from GrimWorld functionality should be reported
through the affected GrimWorld module's issue tracker.

Issues originating from Combat Extended's own compatibility patches
should be reported to the Combat Extended team where appropriate.

If the origin of an issue is unclear, provide sufficient information
to allow the affected component to be identified.

Combat Extended resources:

- [Combat Extended repository](https://github.com/CombatExtended-Continued/CombatExtended)
- [Supported third-party mods](https://github.com/CombatExtended-Continued/CombatExtended/blob/Development/SupportedThirdPartyMods.md)
- [Combat Extended issue tracker](https://github.com/CombatExtended-Continued/CombatExtended/issues)

## [FSF] Complex Jobs

[FSF] Complex Jobs (`FrozenSnowFox.ComplexJobs`) splits the vanilla work types into smaller ones and moves the vanilla work givers into them by name. GrimWorld ships its own patches for it (GW-059, December 2026), in `1.7/Patches/Compatibility/ComplexJobs_WorkGivers.xml` of the modules concerned. They only apply when Complex Jobs is active, so nothing changes without it. Load Complex Jobs at the end of the mod list, as its author asks.

| GrimWorld work | Without Complex Jobs | With Complex Jobs | Why |
| --- | --- | --- | --- |
| Fabrication benches (Angels of Death, Hammer of the Imperium, Talons of the Emperor, Scattered Sons; shared Framework work giver base) | Smithing | Fabricate | Follows the vanilla fabrication bench |
| Vulkan's autoforge (Masters of Mankind) | Crafting | Fabricate | Same kind of work as the other fabrication benches |
| Furnace (Core Imperialis) | Crafting | Refine | Makes manufactured materials, like the vanilla refinery |
| Repair table, vehicle bench, STC fragment study, garage doors | Basic, Smithing, Research, Basic | unchanged | Complex Jobs keeps the matching vanilla and Vanilla Expanded work there |

Each fabrication bench also has its own Work tab label (for example "work at Astartes workbenches"), so the work type tooltip no longer lists "fabricate things" several times.

Tested in a 365-mod list with Combat Extended and Vehicle Framework: every bench is worked by a pawn with only the new work type enabled, the unchanged work stays where it was, and save/reload keeps bills and priorities. Undying Legions (Canoptek construct work, stasis crypt) and Sabbat's Blight get their Complex Jobs support with their own 1.7 ports.

## Angels of Death - Accepted Consumer Compatibility

Validated December 16, 2026, using RimWorld 1.7.

| Component | Validation result |
| --- | --- |
| Harmony | Accepted dependency profile |
| Vanilla Expanded Framework | Accepted dependency profile |
| GrimWorld Framework | Representative shared functionality passed |
| Core Imperialis | Shared definitions and audio integration passed |
| GW4KArmor and ColorPicker | Apparel rendering, recoloring and palettes passed |
| ShieldApparelFix | Draft-state visibility and relevant equipment checks passed |
| Grav Damage | Representative mass-based damage behavior passed |
| Combat Extended | Integration not tested in this acceptance profile |
| Vehicle Framework | Inactive content exclusion passed; enabled integration untested |

Acceptance results:

- 119/119 automated runtime checks.
- 93/93 in-game assertions.
- 23/23 tester-reported gameplay checks.
- Zero detected automated runtime error markers.
- 187/187 original environment files unchanged.

Runtime acceptance run:
`10ba5dc491404116acce2bb3947610e0`

Manual gameplay logs were unavailable and no dedicated gameplay
save was retained. Existing colony and historical game version
compatibility remain unverified.

Upstream Combat Extended support must not be confused with
acceptance of the maintained Angels continuation.

## Reporting Issues

Report compatibility issues through the affected GrimWorld module's
GitHub issue tracker, including:

- RimWorld version.
- GrimWorld module versions.
- Third-party mod versions.
- Active mod list and load order.
- Relevant game logs.
- Steps to reproduce the issue.
- Expected and actual behavior.

Compatibility with untested functionality or future mod versions
is not guaranteed.

Compatibility findings are updated as individual modules are
restored, tested and maintained.

## Aspectus Imperialis - Accepted Consumer Compatibility

GW-004 acceptance recorded at the December 17, 2026 checkpoint for RimWorld 1.7, with the accepted Framework and Core baselines unchanged.

| Scope | Accepted result |
| --- | --- |
| Corrected original startup | 88/88 automated checks; 66/66 assertions |
| Final organized startup with Royalty | 91/91 automated checks; 66/66 assertions |
| Final organized startup without Royalty | 91/91 automated checks; 66/66 assertions |
| Representative native furniture gameplay | 22/22 tester-reported checks |
| Final retired-fireplace save reload | 8/8 tester-reported checks |
| Post-organization existing save load/resave/reload | 5/5 tester-reported checks |

Both final automated runs exited successfully, collected fresh native Player.log files and detected no error markers. They verified 52 Aspectus and ten Core definitions, as well as the absence of retired local assemblies. Original configuration and saves, six protected directories and the recovery snapshot remained unchanged. Manual gameplay checks exited successfully with no observed gameplay errors; fresh native logs were unavailable for these checks. Earlier custom fireplace fixture failures were superseded by retirement, not converted into passed tests.

Aspectus now uses existing native hearth functionality. It owns its module-specific content; reusable technology remains with Framework and shared Imperial definitions with Core. Conditional Royalty loading is retained. The module has no active local assemblies or maintained C# project.

Deferred coverage includes dedicated no-Royalty gameplay, throne and inherited meditation/Ideology ritual behavior, broad Base Game/DLC/third-party compatibility (including Combat Extended), Odyssey gravship and vacuum behavior, historical saves outside the tested colony, and improved manual log collection. Door XML inspection is not gameplay acceptance: the seven inspected Core/Aspectus doors inherit native vacuum exchange capability; airtight declarations were inspected, but actual vacuum behavior remains unverified. No dedicated buildable airlock was identified in the inspected definitions.

This acceptance is limited to the documented scope and does not establish redistribution permission or release readiness.

## Hammer of the Imperium - Accepted Consumer Compatibility

GW-005 acceptance recorded on December 18, 2026 for RimWorld 1.7, with the accepted Framework and Core baselines unchanged.

| Scope | Accepted result |
| --- | --- |
| Original startup | 25 passed, 1 failed (obsolete Security trench component); failed baseline retained |
| Migrated startup with Vehicle Framework and Vanilla Expanded Security | 30/30 automated checks; zero error markers |
| Gameplay and save/reload in a 365-mod list with Combat Extended | 23/24 tester-reported checks passed; one not applicable under Combat Extended |

The automated run exited successfully, collected a fresh native Player.log and verified Hammer loaded from its maintained checkout. Original configuration and saves, protected directories and the recovery snapshot remained unchanged. The live gameplay session's native Player.log was collected and classified; the live list's pre-existing saves remained unchanged.

Combat Extended's own GrimWorld vehicle patches target turret names renamed upstream in August 2025, which produces non-CE ammunition reference errors for GrimWorld vehicles when Combat Extended and Vehicle Framework are both active (Hammer Chimera and Angels vehicles; tracked as GW-053; Talons of the Emperor now ships its own Combat Extended vehicle patches). Under Combat Extended, the lascannon turret uses Combat Extended ammunition and the chainsword's Combat Extended melee tools omit its hit sound. Hammer and Core Imperialis both define `GW_LascanonShot` and the `Backpack` apparel layer; Hammer's definitions win by load order.

Deferred coverage includes gameplay without Combat Extended and without Vanilla Expanded Security, the dormant Abhumans integration and trench map generator, the Even More Linkables patch, historical saves outside the tested colony and broader third-party compatibility.

This acceptance is limited to the documented scope and does not establish redistribution permission or release readiness.

## Regiments of Renown - Accepted Consumer Compatibility

GW-006 acceptance recorded on December 19, 2026 for RimWorld 1.7, with the accepted Framework, Core and Hammer baselines unchanged.

| Scope | Accepted result |
| --- | --- |
| Original startup | 30 passed, 0 failed; zero error markers |
| Migrated startup with Vehicle Framework and Vanilla Expanded Security | 34/34 automated checks; zero error markers |
| Gameplay and save/reload in a 365-mod list with Combat Extended | 10/10 tester-reported checks passed |

The automated run exited successfully, collected a fresh native Player.log and verified Regiments loaded from its maintained checkout. Original configuration and saves, protected directories and the recovery snapshot remained unchanged. The live gameplay session's native Player.log was collected and classified; it contained no errors naming Regiments definitions.

Combat Extended replaces the ammunition of the Zarona MKII and the Regiments heavy stubber, so the renamed `GW_ROR_Bullet_HeavyStubber` is used only without Combat Extended. Combat Extended ships no loadout patches for Regiments or Hammer pawn kinds, so under Combat Extended these pawns spawn with a loaded weapon but no spare ammunition; this predates the migrations and is deferred to a compatibility task after GW-053. The Tallarn TDR goggles are barely visible from the side and not visible from the front or back. Unused original textures, including the Lucifer Black cape set, are preserved but not loaded.

Deferred coverage includes gameplay without Combat Extended, inspection of every regiment kit, apparel painting and palette compatibility, historical saves outside the tested colony and broader third-party compatibility.

This acceptance is limited to the documented scope and does not establish redistribution permission or release readiness.

## Dead Men - Accepted Consumer Compatibility

GW-007 acceptance recorded on December 19, 2026 for RimWorld 1.7, with the accepted Framework, Core and Hammer baselines unchanged.

| Scope | Accepted result |
| --- | --- |
| Original startup | 33 passed, 0 failed; zero error markers |
| Migrated startup with Vehicle Framework and Vanilla Expanded Security | 37/37 automated checks; zero error markers |
| Gameplay and save/reload in a 365-mod list with Combat Extended | 10 of 11 tester-reported checks passed; 1 expected failure (below) |

The automated run exited successfully, collected a fresh native Player.log and verified Dead Men loaded from its maintained checkout. Original configuration and saves, protected directories and the recovery snapshot remained unchanged. The live gameplay session's native Player.log was collected and classified; it contained no errors naming Dead Men definitions.

Combat Extended's Dead Men scenario patch adds starting ammunition to Hammer of the Imperium's `HOI_FaultyRecon` and `HOI_AloneInTheWild` scenarios instead of Dead Men's `HOI_DM_TheLastLine`, so under Combat Extended The Last Line starts with its lasgun but no ammunition. Only the Dead Men engineer has its own spare-ammunition loadout; other Dead Men pawn kinds share the Regiments and Hammer limitation. Both predate the migration and are deferred to a compatibility task after GW-053. The discontinued Abhumans integration was removed from the 1.7 faction, so Death Korps groups no longer include Ratlings or Ogryns. Thirteen unused original textures (older Krieg helmet and gas mask sets) are preserved but not loaded.

Deferred coverage includes gameplay without Combat Extended, historical saves outside the tested colony and broader third-party compatibility.

This acceptance is limited to the documented scope and does not establish redistribution permission or release readiness.

## Scattered Sons - Accepted Consumer Compatibility

GW-008 acceptance recorded on December 19, 2026 for RimWorld 1.7, with the accepted Framework and Core baselines unchanged.

| Scope | Accepted result |
| --- | --- |
| Original startup | 35 passed, 0 failed; zero error markers |
| Migrated startup with Vehicle Framework and Vanilla Expanded Security, without the optional modules | 39/39 automated checks; zero error markers |
| Gameplay and save/reload in a 365-mod list with Combat Extended, Save Our Ship 2, Angels of Death and Talons of the Emperor | 11 of 13 tester-reported checks passed; 2 not exercised (below) |

The automated run exited successfully, collected a fresh native Player.log and verified Scattered Sons loaded from its maintained checkout. Original configuration and saves, protected directories and the recovery snapshot remained unchanged. The live gameplay session's native Player.log was collected and classified; it contained no errors from Scattered Sons definitions.

Angels of Death and Talons of the Emperor are optional: with them, Primarch fabrication follows the Codex Astartes and Custodes fabrication; without them these research links are skipped. Combat Extended loads its Scattered Sons patches by the unchanged package ID. The shield parry and sword combat were not exercised in play. The live log showed a Framework `ExplosiveJump.PawnFlyer_ExplosiveLanding` NullReferenceException (landing destination lookup) on a flyer generated at runtime for the Imperial Warden backpack; Scattered Sons defines no jump content, and the Framework fix is tracked separately. A few identical copies of Core Imperialis definitions (volkite sounds, shoulder and backpack layers, shoulder pad category) remain for a later cleanup. Primarch Assault is dormant and does not load.

Deferred coverage includes gameplay without Combat Extended, historical saves outside the tested colony and broader third-party compatibility.

This acceptance is limited to the documented scope and does not establish redistribution permission or release readiness.

## Talons of the Emperor - Accepted Consumer Compatibility

GW-009 acceptance recorded on December 20, 2026 for RimWorld 1.7, with the accepted Framework and Core baselines unchanged.

| Scope | Accepted result |
| --- | --- |
| Original startup | 38 passed, 0 failed; zero error markers |
| Final migrated startup with Vehicle Framework and Vanilla Expanded Security, without the optional modules | 42/42 automated checks; zero error markers |
| Gameplay and save/reload in a 365-mod list with Combat Extended, Vehicle Framework, Save Our Ship 2 and Angels of Death | All tester-reported checks passed, including the vehicles under Combat Extended |

The automated run exited successfully, collected a fresh native Player.log and verified Talons of the Emperor loaded from its maintained checkout. Original configuration and saves, protected directories and the recovery snapshot remained unchanged. The last gameplay session's native Player.log was collected and classified; it contained no new errors from Talons of the Emperor definitions.

Angels of Death is optional and adds a research link. Combat Extended has no vehicle patch for Talons of the Emperor and removes the GrimWorld non-CE vehicle ammunition when Vehicle Framework is active; the module therefore ships its own Combat Extended vehicle patches in `1.7/Mods/Vehicles/Patches/CE`, one per vehicle. They give the las turrets a projectile speed and shot height so they hit pawns and vehicles, and set the turret recoil to 0 because Vehicle Framework adds the recoil value times the barrel index to the Combat Extended shot angle (default -1), which sent every second shot of a twin-barrelled turret into the ground. Other modules' twin-barrelled Combat Extended turrets likely show the same behaviour (GW-053). Combat Extended has no melee values for the Executioner Greatblade. The Venatari jump pack is the flyer behind the Framework `ExplosiveJump` landing error; the Framework fix is tracked separately. The Caladius upgrade turrets use placeholder art.

Deferred coverage includes gameplay without Combat Extended, historical saves outside the tested colony and broader third-party compatibility.

This acceptance is limited to the documented scope and does not establish redistribution permission or release readiness.

## Masters of Mankind - Accepted Consumer Compatibility

GW-010 acceptance recorded on December 20, 2026 for RimWorld 1.7, with the accepted Framework and Core baselines unchanged.

| Scope | Accepted result |
| --- | --- |
| Original startup | 41 passed, 0 failed; zero error markers |
| Migrated startup with Vehicle Framework and Vanilla Expanded Security, without the optional modules | 45/45 automated checks; zero error markers |
| Gameplay and save/reload in a 365-mod list with Combat Extended, Save Our Ship 2, Angels of Death and Talons of the Emperor | 11 of 11 tester-reported checks passed |
| Combat Extended support in the same mod list | 9 of 9 tester-reported checks passed |

The automated run exited successfully, collected a fresh native Player.log and verified Masters of Mankind loaded from its maintained checkout. Original configuration and saves, protected directories and the recovery snapshot remained unchanged. The last live session's native Player.log was collected and classified; it contained no errors naming Masters of Mankind content.

Angels of Death is optional and adds a research link. Core Imperialis patches key on the unchanged package ID `grimworld.HighestRulers`. Combat Extended ships no Masters of Mankind patch, so the module carries its own Combat Extended patches in `1.7/Mods/CombatExtended`, loaded only with Combat Extended; they add values with `PatchOperationAdd` and must be reviewed if Combat Extended later ships its own Masters of Mankind patch. Rally the Legion, the Emperor's Legion of the Damned summon, is not granted to any pawn since the Original GrimWorld Team removed it while fixing a crash on equipping the full Emperor set; its restoration is a later bugfix, and the Legion of the Damned pawn kinds were tested by spawning them directly.

Deferred coverage includes gameplay without Combat Extended, historical saves outside the tested colony and broader third-party compatibility.

This acceptance is limited to the documented scope and does not establish redistribution permission or release readiness.
