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
| [Combat Extended (CE)](https://github.com/CombatExtended-Continued/CombatExtended) | 🟢 Compatible | All modules except Undying Legions (not yet reviewed) | Combat, weapons, ammunition, armour, apparel, loadouts and vehicle weapons | Combat Extended's built-in GrimWorld patches plus native GrimWorld patches (GW-057) that fill gaps and fix values for this continuation. See below. |
| [Vault-Tec - Handy things for your vault!](https://steamcommunity.com/sharedfiles/filedetails/?id=1888778429) | 🟡 Semi-Compatible | Core Imperialis | Wall construction and research | Vault-Tec declares a duplicate `Name="Wall"` XML inheritance name, which can cause Imperial walls to inherit the Vault-Tec Blueprints research requirement. This is a pre-existing third-party conflict. |
| [[FSF] Complex Jobs](https://steamcommunity.com/sharedfiles/filedetails/?id=2069684319) | 🟢 Compatible | Framework, Core Imperialis, Angels of Death, Hammer of the Imperium, Talons of the Emperor, Scattered Sons, Masters of Mankind | Work types and work tab | Native GrimWorld patches move the GrimWorld benches into the matching Complex Jobs work types. See below. |

## Combat Extended

Combat Extended (CE) supports RimWorld 1.7 and remains an optional
dependency for the GrimWorld collection: no module requires it.

### How compatibility is provided

GrimWorld under Combat Extended uses two layers of patches:

1. **Combat Extended's built-in GrimWorld patches.** Combat Extended
   ships patches for most original GrimWorld modules (weapons, ammunition,
   armour, apparel, vehicles). They load through our unchanged package IDs.
   Credit for these patches belongs to the Combat Extended team and its
   contributors.
2. **Native GrimWorld patches.** Since GW-057 (December 2026) each module
   also carries its own Combat Extended patches. They load only when
   Combat Extended is active and apply on top of Combat Extended's own
   patches. They fill gaps, correct values for this continuation and
   cover content Combat Extended does not know about.

Native patches follow these rules:

- Combat Extended values never go inline in Defs. They live in
  `1.7/Mods/CombatExtended/` (loaded with `IfModActive="CETeam.CombatExtended"`)
  or, for vehicles, in `1.7/Mods/Vehicles/Patches/CE/` (loaded with Vehicle
  Framework, applied only with Combat Extended).
- Values are set conditionally, so they work with or without Combat
  Extended's own patch for the same item.
- Combat Extended's own patch files are never replaced or duplicated.
  Fixes for this continuation stay in GrimWorld and are not sent upstream,
  because Combat Extended also supports older versions of the original mods.

### What the native patches cover

| Area | What GrimWorld adds under Combat Extended |
| --- | --- |
| Spare ammunition | Guard, regiment and Death Korps pawns spawn with spare magazines. Backpacks and webbing give carry bulk (small backpack, medicae and vox-caster packs, Kasrkin packs, flamer and powerpack webbing). Kasrkin follow their tabletop loadouts with at least one reload. Pawns carry a melee sidearm. |
| Scenarios | Starting ammunition for Faulty Recon, The Last Line and Angels in the Ashes. |
| Weapons | Earthshaker cannon as a Combat Extended mortar-style gun with its own 132mm shells. Sisters of Silence weapons (Executioner Greatblade, Vratine bolter). Pyrithite spear: the ranged form is the melta gun and the melee form stays melee. |
| Armour and apparel | Carry capacity for Space Marine power armour, Custodes armour and Masters of Mankind armour. Combat Extended stats for the Commissar gorget, Enginseer robe and backpack, regiment apparel (Catachan, Tanith, Tallarn, Tempestus Scions, Lucifer Blacks, Elysians) and the Vanatari jump pack. |
| Vehicles (with Vehicle Framework) | Combat Extended turret data for all Hammer of the Imperium and Angels of Death vehicle weapons (ammunition, projectile speed, recoil), and flamer turrets converted to Combat Extended flamers. Every vehicle weapon names its Combat Extended ammunition in its description, with a link, also for weapons added by upgrades. |
| Ammunition crafting | GrimWorld ammunition is crafted at the imperium loading bench. |
| Research | Core Imperialis research entries for Combat Extended. |

Where Combat Extended's own patch targets an old or misspelled defName
(Enginseer robe, Catachan vest, Tempestus Scion helmet, Lucifer Black
mask), the native patch gives the item Combat Extended's intended values.

### Per module

| GrimWorld Module | Combat Extended built-in | Native GrimWorld patches |
| --- | --- | --- |
| GrimWorld Framework | Not listed | Not needed (no weapons or apparel) |
| Core Imperialis | Supported | Loading bench recipes, research, shared vehicle storm bolter |
| Angels of Death | Supported | Armour carry, scenario ammunition, vehicle turrets |
| Aspectus Imperialis | Not listed | None so far (not reviewed in GW-057) |
| Hammer of the Imperium | Supported | Loadouts, backpacks and webbing, Earthshaker, Commissar and Enginseer gear, vehicle turrets |
| Regiments of Renown | Supported | Loadouts, regiment apparel |
| Dead Men | Supported | Loadouts, The Last Line ammunition |
| Scattered Sons | Supported | Values moved out of Defs |
| Talons of the Emperor | Supported | Custodes armour carry, Sisters of Silence weapons, Pyrithite spear, Vanatari jump pack, vehicles |
| Masters of Mankind | Not listed | Full native support (weapons, armour, carry capacity) |
| Undying Legions | Not listed | Not yet |

Source for the built-in list:
[Combat Extended - Supported Third-Party Mods](https://github.com/CombatExtended-Continued/CombatExtended/blob/Development/SupportedThirdPartyMods.md)

### Testing and known limitations

Tested in December 2026 on RimWorld 1.7 with Combat Extended 16.7.4.0 and
Vehicle Framework, in a 365-mod list. Covered: pawn loadouts and spare
ammunition, scenario starts, the converted weapons and apparel, and
vehicle weapons with their upgrades. Checks without Combat Extended were
limited to load and spot checks.

- Some values are working values taken from the nearest Combat Extended
  equivalent (for example the Executioner Greatblade and Guard webbing),
  not from a Combat Extended patch.
- Combat Extended scales carry capacity by body size, so a small pawn with
  heavy gear may still spawn with fewer spare magazines.
- Regiments of Renown and Dead Men backpacks are added only under Combat
  Extended for now. They will move into the Defs later, as was done for
  the Cadian Shock Troops and Kasrkin.

### Reporting Combat Extended issues

Report problems with GrimWorld content under Combat Extended on the
affected GrimWorld module's issue tracker first, even when the cause may be
one of Combat Extended's own patches. Fixes for this continuation are made
in the native GrimWorld patches.

Issues with Combat Extended itself belong on the
[Combat Extended issue tracker](https://github.com/CombatExtended-Continued/CombatExtended/issues).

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

Combat Extended's own GrimWorld vehicle patches target turret names renamed upstream in August 2025; GrimWorld's own Combat Extended vehicle patches (GW-053, GW-057) now cover these turrets. Under Combat Extended, the lascannon turret uses Combat Extended ammunition and the chainsword's Combat Extended melee tools omit its hit sound. Hammer and Core Imperialis both define `GW_LascanonShot` and the `Backpack` apparel layer; Hammer's definitions win by load order.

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

Combat Extended replaces the ammunition of the Zarona MKII and the Regiments heavy stubber, so the renamed `GW_ROR_Bullet_HeavyStubber` is used only without Combat Extended. Combat Extended ships no loadout patches for Regiments or Hammer pawn kinds; native GrimWorld patches (GW-057) now give these pawns spare ammunition under Combat Extended. The Tallarn TDR goggles are barely visible from the side and not visible from the front or back. Unused original textures, including the Lucifer Black cape set, are preserved but not loaded.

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

Combat Extended's Dead Men scenario patch adds starting ammunition to Hammer of the Imperium's `HOI_FaultyRecon` and `HOI_AloneInTheWild` scenarios instead of Dead Men's `HOI_DM_TheLastLine`, so native GrimWorld patches (GW-057) give The Last Line its starting ammunition and the Dead Men pawn kinds spare ammunition under Combat Extended. The discontinued Abhumans integration was removed from the 1.7 faction, so Death Korps groups no longer include Ratlings or Ogryns. Thirteen unused original textures (older Krieg helmet and gas mask sets) are preserved but not loaded.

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
