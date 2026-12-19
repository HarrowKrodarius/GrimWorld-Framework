# GrimWorld Unofficial - Necron Roadmap

This document is the official plan for the Necron part of the GrimWorld Unofficial collection: the restoration of Undying Legions, the shared code it gives to the frameworks, the new Necron faction core and the planned Necron expansions. It expands Phases 04 and 05 of the [Development Roadmap](ROADMAP.md). Current task status is tracked on the [GrimWorld Unofficial Development Board](https://github.com/users/HarrowKrodarius/projects/2).

**Status: Planned. Nothing in this document has been built or tested in RimWorld 1.7 yet.** The design decisions were taken by the maintainer on 2026-12-18 and 2026-12-19. Undying Legions work starts after the initial Steam Workshop release (Phase 02).

## Contents

- [Module architecture](#module-architecture)
- [Where Undying Legions stands today](#where-undying-legions-stands-today)
- [Undying Legions restoration phases](#undying-legions-restoration-phases)
- [Shared extraction and Genetics and Constructs](#shared-extraction-and-genetics-and-constructs)
- [Unit roster](#unit-roster)
- [Destroyer Cult](#destroyer-cult)
- [Canoptek Court and Cryptek Arcana](#canoptek-court-and-cryptek-arcana)
- [Necron vehicles](#necron-vehicles)
- [Aspectus Necrontyr](#aspectus-necrontyr)
- [Endgame questline: the awakening tomb](#endgame-questline-the-awakening-tomb)
- [Art](#art)
- [Decisions](#decisions)

## Module architecture

Necron content follows the faction-core rule: **a content module needs Framework and its own faction core, never Core Imperialis.** Necron content needs Framework, Genetics and Constructs, and Core-Necrodermis. Each expansion is a separate optional module.

```mermaid
flowchart BT
    FW["GrimWorld Framework<br/>(Harmony)"]
    GC["Genetics and Constructs<br/>(new framework, Biotech)"]
    CN["Core-Necrodermis<br/>(new Necron faction core)"]
    UL["Undying Legions"]
    DC["Destroyer Cult<br/>(new)"]
    CC["Canoptek Court<br/>(new)"]
    TQ["Tomb questline<br/>(new, name open)"]
    AN["Aspectus Necrontyr<br/>(new, decor)"]
    GC --> FW
    CN --> GC
    UL --> CN
    DC --> CN
    CC --> CN
    TQ --> UL
    AN --> FW
    DC -. optional .-> UL
    CC -. optional .-> UL
    AN -. "optional (necrodermis variants)" .-> CN
```

| Module | Package ID | Requires | Optional |
| --- | --- | --- | --- |
| Genetics and Constructs | to be assigned | Framework, Biotech | - |
| Core-Necrodermis | to be assigned | Framework, Genetics and Constructs | Vehicle Framework |
| Undying Legions | kept from the original | Core-Necrodermis (and its requirements), Vanilla Expanded Framework | Vehicle Framework, Combat Extended |
| Destroyer Cult | `Grimworld.UndyingLegions.DestroyerCult` | Core-Necrodermis | Undying Legions |
| Canoptek Court | `Grimworld.UndyingLegions.CanoptekCourt` | Core-Necrodermis | Undying Legions |
| Tomb questline (name open) | to be assigned | Undying Legions | Aspectus Necrontyr |
| Aspectus Necrontyr | `Grimworld.AspectusNecrontyr` | Framework | Core-Necrodermis, Royalty |

All Necron modules are **RimWorld 1.7 only**. Undying Legions was never released, so it gets no 1.6 version and no legacy version folder.

## Where Undying Legions stands today

Undying Legions is a deep but unfinished alpha that was never released: strong core systems, an incomplete roster, no research tree and placeholder art. No public record of it exists (no Workshop item). Its three DLLs are 1.6-era .NET Framework 4.7.2 builds; a trial build of all three for .NET 10 against RimWorld 1.7 (`Krafs.Rimworld.Ref 1.7.5041`, `Lib.Harmony 3.0.0-rc.11`) succeeded with 0 errors, and all 128 Harmony patch targets still exist.

| Area | Count | State |
| --- | --- | --- |
| Factions | 2 | Necrons and Flayed Ones, both with raid groups |
| Units (pawn kinds) | 14 active | 7 commented out, including Destroyer and Praetorian |
| Xenotypes / genes | 8 / 41 | Complete in XML |
| Abilities | 16 | 9 are not granted to anything |
| Weapons | 13 | Gauss, tesla, Disintegrator, Exterminator, staffs, melee |
| Research projects | 0 | Nothing is research-gated |
| Recipes | 4 active | 4 Monolith summon recipes commented out |
| Placeholder art | 27 defs | Vanilla textures standing in, including the Monolith and stasis crypt |
| Missing icons | 5 | Nech work-mode icons show the error texture |
| C# | 323 files, about 27,500 lines | 31 files are decompiler output |

Known loose ends:

- Destroyer and Praetorian were cut on 2026-05-27 (commit `35ccd62`) and never had their own art.
- Hijack is marked temporary, waiting for a Technomancer gene that does not exist. Mindshackle I-III, Teleport, Transmute, Jump and Judge are defined but granted to no one.
- Kidnap raids have unfinished conversion (thrall trait, pawn kind, return as an enemy).
- Units are part-way through a move from mech-based Nechs to humanlike pawns; the Spyder is still mech-based.
- About.xml lacks the Vanilla Expanded Framework dependency. Combat Extended ships no Necron patches.

## Undying Legions restoration phases

```mermaid
flowchart TD
    A["A: Port to 1.7 as-is"]
    B["B: Framework legacy DLLs<br/>(alongside A)"]
    C["C: Shared extraction<br/>Framework + Genetics and Constructs"]
    D["D: Core-Necrodermis split"]
    E["E: Content completion"]
    F["F: Release"]
    V["Necron vehicles"]
    AN["Aspectus Necrontyr<br/>(can start any time)"]
    X["Destroyer Cult<br/>Canoptek Court"]
    Q["Tomb questline (endgame)"]
    A --> C
    B --> C
    C --> D
    D --> E
    E --> F
    D --> V
    F --> X
    F --> Q
```

Each phase becomes its own board task with a GW ID assigned at registration. Every phase ends with the startup run and the relevant part of the Phase A gameplay checklist, which is the regression test for Phases C, D and E.

| Phase | What it does | Needs first | Done when |
| --- | --- | --- | --- |
| A: Port to 1.7 as-is | .NET 10 projects, source cleanup, 1.7 layout (`1.7/Defs`, `1.7/Patches`, `1.7/Assemblies`, `Common/Textures`), About.xml with the VEF dependency, a gameplay checklist recording today's behaviour | Nothing | Migrated startup run is clean and the checklist is recorded |
| B: Framework legacy DLLs | Rebuilds the nine binary-only Framework DLLs from decompiled source on .NET 10 and checks their users (Masters of Mankind, Talons of the Emperor) | Nothing; runs alongside A | Startup run is clean and the users still work |
| C: Shared extraction | Moves generic utilities to Framework and builds the first version of Genetics and Constructs; Undying Legions switches to the shared classes | A and B | Phase A checklist passes, plus a check with only Framework and Genetics and Constructs loaded |
| D: Core-Necrodermis split | Moves Necron-wide code, base defs and shared textures into the new faction core; Undying Legions becomes a content module on top of it | C, and the maintainer's go on the split | Core-Necrodermis loads alone, and the full checklist passes with Undying Legions on top |
| E: Content completion | Research tree, Monolith recipes and art, missing icons, Hijack, kidnap outcomes, the mech-to-humanlike end state, Cryptek Arcana, removal of the cut Destroyer and Praetorian leftovers | D | Every item is finished or cut on purpose |
| F: Release | Combat Extended patches, Workshop page, class and def names frozen, Release Readiness review | E | The module is ready for the Workshop |

All class and def renames happen before Phase F. Gene, comp and hediff class names are stored in saves, so renaming them after release would need compatibility handling.

### Phase checklist

- [ ] A: Port Undying Legions to RimWorld 1.7 and .NET 10 as-is.
- [ ] A: Record today's behaviour as an interactive gameplay checklist.
- [ ] B: Rebuild the nine binary-only Framework legacy DLLs on .NET 10.
- [ ] C: Establish the Genetics and Constructs repository and move the shared code into it.
- [ ] C: Move generic utilities into Framework.
- [ ] D: Establish the Core-Necrodermis repository and split Undying Legions on top of it.
- [ ] E: Complete or deliberately cut every loose end.
- [ ] F: Freeze names, add Combat Extended patches and prepare the Workshop release.

## Shared extraction and Genetics and Constructs

Phase C runs before the split in Phase D, so that only Necron code moves into Core-Necrodermis.

```mermaid
flowchart LR
    UL["Undying Legions today"]
    subgraph FW["GrimWorld Framework"]
        FW1["Generic utilities"]
        FW2["Apparel restriction<br/>(merged with GW_ApparelRestriction)"]
    end
    subgraph GC["Genetics and Constructs"]
        GC1["Gene, need and biology toolkit"]
        GC2["Generic resource need<br/>(necrodermis becomes data)"]
        GC3["Construct control"]
        GC4["Prisoner to construct"]
    end
    subgraph CN["Core-Necrodermis"]
        CN1["Necron physiology and genes"]
        CN2["Canoptek policies, Scarab, Spyder"]
        CN3["Gauss energy, Monolith summon"]
    end
    UL --> FW
    UL --> GC
    UL --> CN
```

- **Immunities mostly become vanilla.** The fire, toxic and EMP immunity patches are hard-wired to Necron pawns today; RimWorld 1.7 GeneDef fields (`damageFactors`, `immuneToToxGasExposure`, `makeImmuneTo`, `disablesNeeds`) cover most of them, so code stays only for what vanilla cannot express.
- **One apparel restriction system.** The gene-driven apparel allowlist merges with Framework's `GW_ApparelRestriction` (rebuilt in Phase B).
- **Necrodermis becomes data.** The necrodermis need becomes one XML configuration of a generic resource need, so other races can define their own.

### Construct control

The Nech system is Biotech's mechanitor system with extras. About 60% of it is generic and moves into Genetics and Constructs, renamed from its Necron names, where future Adeptus Mechanicus servitors can use it too. The Necron-only parts stay in Core-Necrodermis.

```mermaid
flowchart TB
    subgraph GC["Genetics and Constructs (shared)"]
        G1["Controller and bandwidth"]
        G2["Control groups and work modes"]
        G3["Command panel"]
        G4["Prisoner to construct"]
    end
    subgraph CN["Core-Necrodermis (Necron-only)"]
        N1["Canoptek consume and repair"]
        N2["Scarab and Spyder"]
        N3["Gauss recharge"]
        N4["Monolith summon tiers"]
        N5["Vekh thrall conversion"]
    end
    subgraph AM["Adeptus Mechanicus (conditional, GW-050)"]
        A1["Servitors as constructs"]
        A2["Research: turn prisoner into servitor"]
    end
    CN --> GC
    AM --> GC
```

## Unit roster

### Undying Legions today

| Unit | Weapons | State |
| --- | --- | --- |
| Necron Warrior | Gauss Flayer, Gauss Reaper | In raids; humanlike since April 2026 |
| Immortal | Gauss Blaster, Tesla Carbine | In raids |
| Cryptothrall | Melee | In raids; its chassis gene is commented out |
| Flayed One | Claw | In raids for both factions |
| Deathmark | Disintegrator | In raids; Hunter's Mark and Phase abilities |
| Lychguard | Hyper Sword or Warscythe | In raids |
| Cryptek | Staff | In raids; Hijack and Mindshackle are not wired |
| Overlord | Warscythe | In raids |
| Canoptek Scarab | None | In raids; paintable, command groups |
| Canoptek Spyder | Particle beamer, siege cannon | In raids; still mech-based |
| Vekh thralls (3 kinds) | Neolithic melee | Kidnap-raid thralls; conversion unfinished |

The cut Destroyer and Praetorian leftovers are removed in Phase E: their race defs, head types, the two `GW30K_` Destroyer traits, the commented-out pawn kinds and the Praetorian-only Jump and Judge abilities. Praetorian is not part of any expansion.

### Planned additions

| Unit | Module | Role | Wave |
| --- | --- | --- | --- |
| Skorpekh Destroyer | Destroyer Cult | Fast melee shock trooper that leaps in | MVP |
| Lokhust Destroyer | Destroyer Cult | Hovering, fast ranged gun platform | MVP |
| Lokhust Heavy Destroyer | Destroyer Cult | Slow anti-armour and anti-building | 2 |
| Skorpekh Lord | Destroyer Cult | Melee leader with a Destroyer aura | 2 |
| Canoptek Plasmacyte | Destroyer Cult or Canoptek Court | Small construct that buffs Skorpekhs | 3 |
| Ophydian Destroyer | Destroyer Cult | Burrowing ambusher | 3 |
| Hexmark Destroyer | Destroyer Cult | Ranged duellist hitting several targets | 3 |
| Destroyer Lord | Destroyer Cult | Ranged leader with an aura | 3 |
| Canoptek Wraith | Canoptek Court | Phase-shifting melee construct | MVP |
| Canoptek Reanimator | Canoptek Court | Speeds up resurrection nearby | MVP |
| Canoptek Doomstalker | Canoptek Court | Heavy ranged defensive construct | 2 |
| Tomb Sentinel and Tomb Stalker | Canoptek Court | Large ambush constructs | 3 |
| Canoptek Acanthrite | Canoptek Court | Anti-armour melee swarm | 3 |

## Destroyer Cult

A separate content module on Framework, Genetics and Constructs, and Core-Necrodermis. Undying Legions is optional: when loaded, a patch adds Destroyers to the Necron raid groups. It waits for Phase D because it builds on the final Genetics and Constructs and Core-Necrodermis class names.

The units are defined fresh with real art and roles; the old Destroyer was only a stat block on the Warrior look. Hatred of the living, gauss weapons, resurrection, leap, burrow, auras and multi-shot attacks already exist in the suite. The one new system is Destroyer madness:

```mermaid
flowchart LR
    K["Kills refill<br/>kill hunger"] --> S["Stable: strong,<br/>no colony work"]
    S --> D["Kill hunger<br/>drains over time"]
    D --> E{"Empty?"}
    E -- "no, kills keep coming" --> K
    E -- yes --> R["Rampage risk:<br/>attacks anything living,<br/>including non-Necron colonists"]
```

- Rampages are a real danger, with a mod setting to lower the chance or turn them off.
- A one-way "Destroyer reconstruction" recipe at the Monolith turns a Necron colonist into a Destroyer (wave 3, behind research).
- Destroyers join Necron raid groups at low commonality, plus a rare "Destroyer Cult purge" raid group. They are never traders or visitors.

- [ ] MVP: Skorpekh and Lokhust Destroyers, Destroyer madness, raid integration.
- [ ] Wave 2: Lokhust Heavy Destroyer and Skorpekh Lord.
- [ ] Wave 3: Plasmacyte, Ophydian, Hexmark, Destroyer Lord and the reconstruction recipe.

## Canoptek Court and Cryptek Arcana

The construct-control backbone already exists. What is missing is Cryptek specialisations and more Canoptek constructs, so the work splits in two.

### Cryptek Arcana (Undying Legions, Phase E)

Each Cryptek gets one specialisation gene at generation, and the gene grants its abilities. This wires up the abilities that are defined but granted to no one. All four specialisations share the existing Cryptek texture until they get their own art.

```mermaid
flowchart TD
    CR["Cryptek<br/>(one specialisation each)"]
    CR --> T["Technomancer<br/>Existing: Hijack, Transmute<br/>New: Rite of Reanimation"]
    CR --> P["Psychomancer<br/>Existing: Mindshackle I-III<br/>New: Fear aura"]
    CR --> C["Chronomancer<br/>Existing: Teleport<br/>New: Speed and slow aura"]
    CR --> L["Plasmancer<br/>Existing: none<br/>New: Plasma lance"]
```

Phase E also restores the Cryptothrall chassis gene.

### Canoptek Court module

A separate content module on Framework, Genetics and Constructs, and Core-Necrodermis, with Undying Legions optional. Every new construct is a Nech-style pawn under a Cryptek or Overlord command link, so it appears in the command panel and work modes without new controllers. A Cryptek colonist with the right research summons constructs at the Monolith (the commented-out summon recipes are the hook). Enemy Courts arrive as a Cryptek-plus-constructs raid group.

- [ ] MVP: Canoptek Wraith and Canoptek Reanimator.
- [ ] Wave 2: Canoptek Doomstalker.
- [ ] Wave 3: Tomb Sentinel, Tomb Stalker and Canoptek Acanthrite.

## Necron vehicles

Vehicles follow the suite pattern rather than becoming an expansion: shared infrastructure in Core-Necrodermis, vehicles in Undying Legions, each in an optional `1.7/Mods/Vehicles` folder (Vehicle Framework) with textures in `Common/Mods/Vehicles`. Core Imperialis vehicle infrastructure is not reused, because Necron content must not need Core Imperialis.

```mermaid
flowchart LR
    subgraph CN["Core-Necrodermis: 1.7/Mods/Vehicles"]
        I1["Gauss-core fuel"]
        I2["Necrodermis repair"]
        I3["Living-metal self-repair comp"]
        I4["Vehicle research and NonCE ammo"]
    end
    subgraph UL["Undying Legions: 1.7/Mods/Vehicles"]
        V1["Ghost Ark, Annihilation Barge"]
        V2["Command Barge, Doomsday Ark"]
        V3["Night Scythe, Doom Scythe"]
    end
    FW["Framework garage doors"]
    UL --> CN
    UL --> FW
```

Every vehicle uses NonCE ammo owned by Core-Necrodermis, with Combat Extended handling inside the module behind a CE check, so nothing depends on Combat Extended's own GrimWorld patch folders.

| Vehicle | Role | Wave |
| --- | --- | --- |
| Ghost Ark | Transport with a repair and resurrection aura for Warriors | MVP |
| Annihilation Barge | Light anti-infantry tesla platform | MVP |
| Catacomb Command Barge | Fast command vehicle with an aura | 2 |
| Doomsday Ark | Heavy long-range bombard | 2 |
| Night Scythe | Aircraft for world-map troop transport | 3 |
| Doom Scythe | Death-ray gunship aircraft | 3 |
| Obelisk or Tesseract Vault | Late-game super-heavy | Later |

The Monolith stays a building (the summon hub). Vehicles can start once Core-Necrodermis exists and do not need Phase E.

## Aspectus Necrontyr

A Necron construction and decor module in the Aspectus Imperialis style. It needs only Framework, so players who want the look can use it without Undying Legions. Pieces that use necrodermis or self-repair sit in a `1.7/Mods/Necrodermis` folder that loads only when Core-Necrodermis is active; a Royalty folder adds the throne room. The look is dark green-black metal, emerald glow and etched glyphs.

| Group | MVP pieces | Later pieces |
| --- | --- | --- |
| Architecture | Tomb walls (plain, glyph-etched, glow-seam), tomb door, 2-wide and 3-wide tomb gates, pillars, glyph obelisks; tomb flagstone, glyph tile, glowing circuit and polished obsidian floors | Phase door, player embrasure |
| Lighting | Wall glow strip, floor glyph light, standing energy lamp | Hanging tesla orb |
| Furniture | Sarcophagus bed, Throne of the Phaeron, Canoptek storage alcove | Command dais, tomb table and seats, reliquary display, Cryptek workbench skin |
| Decor | Recolourable dynasty banner | Hieroglyph wall panel, Necron lord statue, tomb brazier, broken stasis pod and rubble, glyph rug |

The module can start at any time; only its necrodermis variants wait for Phase D.

## Endgame questline: the awakening tomb

An optional endgame that starts only if the player explores a Necron tomb and wakes it. A colony no Necron noble leads has to survive the dynasty; a colony a Necron noble leads can take it over. It ships as its own module that requires Undying Legions (name still open), after the Undying Legions release, and it can be switched off in the mod settings. The design follows Necron lore as closely as possible.

```mermaid
flowchart TD
    D["1. Discovery<br/>tomb site on the world map"]
    X["2. Exploring the tomb<br/>underground map, tomb alert meter"]
    W["3. The awakening<br/>new dynasty faction"]
    R["4. Reclamation<br/>more tombs wake and reclaim land"]
    N{"Is the colony led<br/>by a Necron noble?"}
    WA["5A. War route<br/>raid waves, evacuations,<br/>storm the tomb"]
    NE["5B. Necron route<br/>win the Lords,<br/>duel the Phaeron"]
    E1["Tomb silenced<br/>or vassalage"]
    E2["You rule the dynasty"]
    END["6. End the game<br/>or keep playing"]
    D --> X
    X -- "inner vault opened<br/>or alert meter full" --> W
    W --> R
    W --> N
    N -- no --> WA
    N -- yes --> NE
    WA --> E1
    NE --> E2
    E1 --> END
    E2 --> END
```

### 1. Discovery

Offered once, when the colony is established enough (a wealth or day threshold) and the Necron faction exists. A letter marks a tomb site: a surface ruin with toppled pylons and a sealed tomb gate, watched by dormant Scarab sentries. There is no timeout.

### 2. Exploring the tomb

The gate leads into a separate underground map, the way Anomaly's undercave hangs under a pit gate, laid out with RimWorld's room-layout generator:

- **Stasis halls** with dormant Warriors and Immortals in stasis crypts.
- **Canoptek workshops** with Scarab swarms and, once the Canoptek Court exists, Tomb Sentinels.
- **Relic vaults** with necrodermis, gauss weapons and rare phase tech.
- **The inner vault**, sealed, with the Phaeron's throne room behind it.

**Tomb alert.** Fighting, opening crypts, mining and noisy work raise an alert meter. Each threshold wakes the sleepers nearest the noise, and a full meter forces the awakening, with a clear warning before it fills.

**Building pieces.** The first version builds the tomb, the surface ruin and the reclaimed sites from vanilla walls, floors and furniture. Once Aspectus Necrontyr exists, the generators switch to its tomb walls, gates, glyph floors, lights and decor.

### 3. The awakening

It starts when the player opens the inner vault (after a warning) or when the alert meter fills. The tomb revives its legions and the player has a short countdown to get out before the entrance seals. The awakening creates a **new dynasty faction** with its own name; it uses the Necron roster but keeps its own relations, so the endings never change how the regular Necron faction treats the player.

### 4. Reclamation

As in the lore, the first awakening sets off a slow chain. Every so often another dormant tomb nearby wakes and joins the dynasty, up to a cap (both mod settings), and some wake flawed: a mad Lord or a thin garrison. Each awake tomb **reclaims** the world tiles around it in a slowly growing radius. Necrons do not reshape ecosystems; they take back their old worlds and purge the living. Canoptek swarms strip the land, pylons and monoliths rise, and other factions' settlements inside the zone are purged.

- **Colony map:** when the zone reaches the colony, a reclamation condition starts (slowly, with a mod setting): Scarab swarms strip-mine at the map edges and harvest raids come for captives. It lifts when the nearest tomb is silenced.
- **War route:** every extra tomb is another raid source; silencing a tomb stops its spread and its tiles recover.
- **Necron route:** every extra tomb brings another Lord to win over.
- **After the endings:** a silenced dynasty stops spreading; a vassal or ruled dynasty keeps its tombs as a source of necrodermis and tribute.

### 5A. War route

**Dynasty war.** A fixed number of rising raid waves (a mod setting, around five): siege raids with drop walls, bombardment and kidnapping, Scarab swarms and Deathmark assassins.

**Civilian evacuations.** When the reclaimed zone is about to reach another faction's settlement, that faction asks for help:

- **Hold the evacuation:** the player's team holds the settlement while civilians escape, against Necron harvest waves and Flayed Ones hunting stragglers.
- **Refugees at your gate:** civilians shelter at the colony for a set time, with Necron harvest raids following them.

Saved civilians raise goodwill and some may join; an evacuated settlement can resettle outside the zone. A failed or ignored evacuation means the settlement is purged. A caravan escort quest follows in a later update.

**Storming the tomb.** After the last wave the assault opens; destroying every outlying pylon site opens it early. The player fights through to the throne room, destroys the Monolith and defeats the Phaeron, a boss built on the Overlord with resurrection-protocol phases.

**Endings.** *The tomb falls silent:* raids stop, with relic rewards (unique weapons, a necrodermis cache, a phase-tech research unlock). *Vassalage:* at any point the player can bow to the dynasty, which stops the raids in exchange for periodic tribute.

### 5B. Necron route

The colony's leader (or ideology leader; without Ideology or Royalty, the highest-ranked Necron colonist) must be a Necron noble when the tomb wakes.

```mermaid
flowchart TD
    L["Each Lord of the dynasty<br/>(about 3, plus one per extra tomb)"]
    C{"Duel or tribute?"}
    DU["Honour duel<br/>your noble vs the Lord"]
    TR["Tribute<br/>relics, necrodermis or captives"]
    RA["Court raid"]
    WO["Lord won over"]
    PH["Final duel with the Phaeron<br/>before the court"]
    BA["Throne-room battle"]
    RU["You rule the dynasty<br/>vassal faction, top summon tier"]
    L --> C
    C --> DU
    C --> TR
    DU -- win --> WO
    DU -- lose --> RA
    TR -- pay --> WO
    TR -- refuse --> RA
    RA -- beat it --> WO
    WO -- all Lords won --> PH
    PH -- win --> RU
    PH -- lose --> BA
    BA -- win --> RU
```

The dynasty becomes the player's vassal faction, which answers calls for military aid and sends tribute, and the player's Monolith unlocks a top summon tier for the dynasty's elite units.

### 6. After either ending

A final dialog lets the player end the game with a Necron ending screen or keep playing, as with Ideology's Archonexus.

### 7. Technical basis on RimWorld 1.7

Checked against the 1.7 reference assemblies; nothing has been run yet.

| Piece | Built with |
| --- | --- |
| Quest flow | Quest script with sequence, signal, letter, raid, delay and site-generation nodes; Ideology's Archonexus quest as the model |
| Tomb site | A site part with a surface generation step |
| Tomb interior | A pocket map entered through `MapPortal`, laid out with `LayoutWorker`, `LayoutRoomDef` and `RoomContentsWorker` |
| Sleepers | Existing stasis crypt and eternal slumber code |
| Tomb alert meter | New map component |
| Dynasty faction | Created at runtime from the Necron roster |
| Reclamation | A "Necron reclaimed" tile mutator (`Tile.AddMutator`, `RemoveMutator`), spreading like Biotech's world pollution |
| Raids and harvest forces | Existing Necron siege raid strategy |
| Evacuation quests | Vanilla site, raid, timer and refugee hospitality pieces |
| Honour duels | New enforced 1v1; Scattered Sons' Primarch Assault duels may be a reference |
| Phaeron boss | Overlord plus resurrection protocol, with new boss phases |
| Ending screen | `QuestNode_EndGame` |

To check before building: whether the map portal and pocket map code works without the Anomaly DLC.

## Art

Art is the critical path for everything after Phase D. Art production is deferred until artists are available. Vanilla placeholders are used only in test builds; releases may reuse real Necron art as a flagged placeholder (as the Cryptek specialisations do). The expansions ship in the order their art is ready.

| Part | What needs drawing |
| --- | --- |
| Undying Legions, Phase E | Stasis crypt; five Nech work-mode icons; Cryptek specialisation and ability icons; replacements for the other vanilla placeholders. Monolith and Obelisk textures already exist |
| Each Destroyer Cult unit | Body and head in three directions (or headless), weapon textures, gene, xenotype and ability icons |
| Each Canoptek construct | Body in three directions, ability icons |
| Each vehicle | Hull in four directions, turret textures, icons |
| Aspectus Necrontyr MVP | Linked wall atlases, door and gate, floor tiles, lights, bed, throne, shelf, banner with recolour mask, UI icons |

## Decisions

Decided by the maintainer:

| Date | Decision |
| --- | --- |
| 2026-12-18 | One faction core per xenos race: Necron content gets Core-Necrodermis and never needs Core Imperialis |
| 2026-12-19 | At most three frameworks: Framework, Genetics and Constructs, and the planned Psychic Framework |
| 2026-12-19 | Genetics and Constructs is one separate mod on Framework (Biotech-based): gene, need and biology toolkit plus shared construct control |
| 2026-12-19 | Undying Legions is RimWorld 1.7 only; no 1.6 version |
| 2026-12-19 | The cut Destroyer and Praetorian leftovers are removed from Undying Legions in Phase E |
| 2026-12-19 | Gauss energy is Necron-only, in Core-Necrodermis |
| 2026-12-19 | Hijack and the orphaned Cryptek abilities are wired up through Cryptek Arcana in Phase E; specialisations share the Cryptek texture for now |
| 2026-12-19 | Kidnap conversion is built on the shared prisoner-to-construct piece (also used for Adeptus Mechanicus servitors) |
| 2026-12-19 | Mech-based units are decided per unit in Phase E: infantry humanlike, Scarabs and Spyder become constructs, old mech defs deleted |
| 2026-12-19 | Destroyer Cult is its own module; MVP Skorpekh and Lokhust; madness is a real danger with a mod setting; reconstruction recipe in wave 3 behind research |
| 2026-12-19 | Canoptek Court is its own module; MVP Wraith and Reanimator |
| 2026-12-19 | Vehicles follow the suite pattern with gauss-core fuel and self-repair; MVP Ghost Ark and Annihilation Barge |
| 2026-12-19 | The construction set is a separate decor module named Aspectus Necrontyr, on Framework only |
| 2026-12-19 | Placeholder art: vanilla stand-ins only in test builds; releases may reuse real Necron art as a flagged placeholder |
| 2026-12-19 | Tomb questline: player chooses ending screen or keep playing; Necron route needs a Necron noble leader; ruling gives a vassal dynasty and top summon tier; the awakening creates a new dynasty faction; own module requiring Undying Legions; tomb alert meter; fixed rising raid waves then the assault; Lords won by duel or tribute; final duel with the Phaeron; lore-accurate reclamation that can reach the colony slowly, with a setting; evacuation quests (hold the evacuation, refugees at your gate) |
| 2026-12-20 | Tombs are generated from vanilla pieces first and from Aspectus Necrontyr pieces once it exists |

Still open:

- The tomb questline module's name.
- **Flayer contagion** (possible option only): Flayed One melee hits on Necrons could give or advance Dysphorakh. It risks removing the fun for Necron colonies, so it would only ship as a mod setting, off by default or with a low chance, after the Phase E balance pass.

All planned content remains subject to technical feasibility, available development time, artwork and applicable permissions.
