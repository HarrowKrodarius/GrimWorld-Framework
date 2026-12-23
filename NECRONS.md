# GrimWorld Unofficial - Necron Roadmap

This document is the official plan for the Necron part of the GrimWorld Unofficial collection. **The Necrons are a new project, built from scratch.** They are not a port, restoration or continuation of the original team's Undying Legions module, and nothing from that module goes into them. This document expands Phases 04 and 05 of the [Development Roadmap](ROADMAP.md). Current task status is tracked on the [GrimWorld Unofficial Development Board](https://github.com/users/HarrowKrodarius/projects/2).

**Status: Planned. Nothing in this document has been built yet.** Plan rewritten as from scratch on 2026-12-23; it replaces the restoration plan of 2026-12-19. Work starts after the open bug fixes and one smaller content release.

## Contents

- [From scratch: the rules](#from-scratch-the-rules)
- [Module architecture](#module-architecture)
- [Build order](#build-order)
- [Systems to build](#systems-to-build)
- [Unit roster](#unit-roster)
- [Cryptek Arcana](#cryptek-arcana)
- [Destroyer Cult](#destroyer-cult)
- [Canoptek Court](#canoptek-court)
- [Necron vehicles](#necron-vehicles)
- [Aspectus Necrontyr](#aspectus-necrontyr)
- [Endgame questline: the awakening tomb](#endgame-questline-the-awakening-tomb)
- [Art](#art)
- [Decisions](#decisions)

## From scratch: the rules

1. **Nothing is taken from the original Undying Legions module:** no C# code, DLLs, XML definitions, texts, sounds, textures, definition names or package ID. This includes decompiled, renamed or lightly edited copies.
2. **The original is not a reference while building.** Behaviour is designed from Warhammer 40,000 lore, this document and RimWorld 1.7's own systems.
3. **New repositories.** Every Necron module starts in an empty repository with its own history, not in a copy of the original.
4. **New identity.** New module name, new package IDs and a new definition prefix. The original mod and the new one share no definitions, so saves do not carry over.
5. **All art is new or used with permission.** The plan does not count on any art from the original module.
6. **The source of every asset is written down** in the module's NOTICE.md: who made it and under which terms.

7. **License: [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/).** This covers Core-Necrodermis, Legions Awakened and the Necron expansions.

Code and XML from Framework and the released modules may be copied and adapted, because they use the same license. The source, its makers and the changes are written down in the module's NOTICE.md. Parts that a NOTICE.md lists under other terms keep those terms.

## Module architecture

Necron content follows the faction-core rule: **a content module needs Framework and its own faction core, never Core Imperialis.** Necron content needs Framework, Genetics and Constructs, and Core-Necrodermis. Each expansion is a separate optional module.

```mermaid
flowchart BT
    FW["GrimWorld Framework<br/>(exists)"]
    GC["Genetics and Constructs<br/>(new framework, Biotech)"]
    CN["Core-Necrodermis<br/>(new Necron faction core)"]
    NM["Legions Awakened<br/>(new Necron module)"]
    DC["Destroyer Cult<br/>(new)"]
    CC["Canoptek Court<br/>(new)"]
    TQ["Tomb questline<br/>(new, name open)"]
    AN["Aspectus Necrontyr<br/>(new, decor)"]
    GC --> FW
    CN --> GC
    NM --> CN
    DC --> CN
    CC --> CN
    TQ --> NM
    AN --> FW
    DC -. optional .-> NM
    CC -. optional .-> NM
    AN -. "optional (necrodermis variants)" .-> CN
```

| Module | Package ID | Requires | Optional |
| --- | --- | --- | --- |
| Genetics and Constructs | to be assigned | Framework, Biotech | - |
| Core-Necrodermis | to be assigned | Framework, Genetics and Constructs | Vehicle Framework |
| Legions Awakened | `Grimworld.LegionsAwakened` (proposed) | Core-Necrodermis and its requirements | Vehicle Framework, Combat Extended |
| Destroyer Cult | to be assigned | Core-Necrodermis | Legions Awakened |
| Canoptek Court | to be assigned | Core-Necrodermis | Legions Awakened |
| Tomb questline (name open) | to be assigned | Legions Awakened | Aspectus Necrontyr |
| Aspectus Necrontyr | `Grimworld.AspectusNecrontyr` | Framework | Core-Necrodermis, Royalty |

All Necron modules are **RimWorld 1.7 only**. Vanilla Expanded Framework becomes a requirement only if a feature really needs it.

## Build order

```mermaid
flowchart TD
    S1["1: Clean start"]
    S2["2: Genetics and Constructs<br/>first version"]
    S3["3: Core-Necrodermis<br/>first version"]
    S4["4: Legions Awakened<br/>first version"]
    S5["5: First release"]
    V["Necron vehicles"]
    AN["Aspectus Necrontyr<br/>(can start any time)"]
    R["Roster waves 2 and 3"]
    X["Destroyer Cult<br/>Canoptek Court"]
    Q["Tomb questline (endgame)"]
    S1 --> S2
    S2 --> S3
    S3 --> S4
    S4 --> S5
    S3 --> V
    S5 --> R
    S5 --> X
    R --> Q
    R -- "Court needs the Cryptek" --> X
```

| Step | Task | What gets built | Done when |
| --- | --- | --- | --- |
| 1: Clean start | GW-041 | Names, package IDs, definition prefix, empty repositories in the standard 1.7 layout, and the art list for the first version | Empty modules load in the right order and the art list is ready for artists |
| 2: Genetics and Constructs | GW-040 | The shared framework, written new: a resource need, construct control and gene helpers, only as far as step 3 needs them | It loads with only Framework and Biotech, and a test pawn uses each part |
| 3: Core-Necrodermis | GW-067 | The Necron body, necrodermis, reanimation, gauss weapons base and Canoptek Scarab | A spawned test Necron lives, falls and gets back up without Legions Awakened |
| 4: Legions Awakened | GW-068 | Faction, Warrior, Immortal, Overlord, their weapons, stasis crypt, Monolith, research and raids | A colony can fight Necrons and play as Necrons from start to late game |
| 5: First release | GW-069 | Combat Extended patches, frozen names, Workshop pages | The three modules are public |

Every step ends with a clean startup run and an interactive gameplay checklist written for the new content. Class and definition names are frozen in step 5, because renaming them after release breaks saves.

The nine legacy Framework DLLs (GW-039) are a separate maintenance task. The Necrons do not wait for it.

### Step checklist

- [ ] 1: Choose names, IDs and prefix, and establish the empty repositories.
- [ ] 1: Write the art list for the first version.
- [ ] 2: Build the first version of Genetics and Constructs.
- [ ] 3: Build the first version of Core-Necrodermis.
- [ ] 4: Build the first version of Legions Awakened.
- [ ] 5: Freeze names, add Combat Extended patches and release.

## Systems to build

Each row says what the system has to do. How it is written is decided when it is built, starting from what RimWorld 1.7 already offers.

### Genetics and Constructs (shared framework)

| System | What it has to do | RimWorld starting point |
| --- | --- | --- |
| Resource need | A need that drains and refills from an item, set up in XML so any race can define its own | Needs and gene resources |
| Physical immunities | Fire, toxic, vacuum, food and sleep rules for non-living bodies | GeneDef fields such as `damageFactors`, `immuneToToxGasExposure`, `makeImmuneTo` and `disablesNeeds`; code only where these fall short |
| Construct control | A controller pawn commands constructs up to a limit, in groups with work modes, and can lose control of them | Biotech's mechanitor system |
| Prisoner to construct | A research-gated way to turn a prisoner into a construct; Adeptus Mechanicus servitors can use it too | Surgery recipes and pawn generation |

### Core-Necrodermis (Necron-only)

| System | What it has to do | RimWorld starting point |
| --- | --- | --- |
| Necron body | A living-metal body with its own parts, no blood, food or sleep, and slow self-repair | BodyDef, race properties, genes |
| Necrodermis | The living metal as an item and as the Necron resource need | The shared resource need |
| Reanimation | A fallen Necron can get back up unless its body is destroyed; repeated deaths make it harder | Biotech's deathrest and resurrection code |
| Gauss weapons | Weapons that strip armour and flesh, with their own energy instead of ammunition | Vanilla projectiles, damage and hediff definitions |
| Canoptek Scarab | A small construct that repairs Necrons and buildings and breaks down scrap | The shared construct control |

### Legions Awakened (the Necron module)

| System | What it has to do | RimWorld starting point |
| --- | --- | --- |
| Faction and raids | A Necron faction with its own raid groups | FactionDef and pawn groups |
| Playing as Necrons | A starting scenario and Necron colonists | ScenarioDef |
| Stasis crypt | A Necron can sleep in it, and heal, for as long as needed | Cryptosleep casket and deathrest casket |
| Monolith | The main Necron building, where Necrons and constructs are called in, in tiers | Work bench recipes |
| Research | A Necron research tab that gates weapons, crypts and Monolith tiers | ResearchProjectDef |

## Unit roster

Every unit is new: its own definitions, stats, abilities and art. The first version stays small on purpose, because each unit needs new art.

| Unit | Module | Role | Wave |
| --- | --- | --- | --- |
| Necron Warrior | Legions Awakened | Slow line infantry with a gauss flayer | First version |
| Immortal | Legions Awakened | Tougher infantry with a gauss blaster or tesla carbine | First version |
| Overlord | Legions Awakened | Noble leader and construct controller with a warscythe | First version |
| Canoptek Scarab | Core-Necrodermis | Repair and salvage construct | First version |
| Cryptek | Legions Awakened | Specialist with one [Arcana](#cryptek-arcana) | 2 |
| Lychguard | Legions Awakened | Bodyguard with a warscythe, or a sword and shield | 2 |
| Deathmark | Legions Awakened | Sniper that marks one target and arrives by surprise | 2 |
| Flayed One | Legions Awakened | Melee stalker, also as a hostile faction of its own | 3 |
| Cryptothrall | Legions Awakened | Bodyguard of a Cryptek | 3 |
| Canoptek Spyder | Legions Awakened | Large construct that makes and repairs Scarabs | 3 |
| Skorpekh Destroyer | Destroyer Cult | Fast melee shock trooper that leaps in | MVP |
| Lokhust Destroyer | Destroyer Cult | Hovering, fast ranged gun platform | MVP |
| Lokhust Heavy Destroyer | Destroyer Cult | Slow anti-armour and anti-building | 2 |
| Skorpekh Lord | Destroyer Cult | Melee leader with a Destroyer aura | 2 |
| Canoptek Plasmacyte | Destroyer Cult or Canoptek Court | Small construct that buffs Skorpekhs | 3 |
| Ophydian Destroyer | Destroyer Cult | Burrowing ambusher | 3 |
| Hexmark Destroyer | Destroyer Cult | Ranged duellist hitting several targets | 3 |
| Destroyer Lord | Destroyer Cult | Ranged leader with an aura | 3 |
| Canoptek Wraith | Canoptek Court | Phase-shifting melee construct | MVP |
| Canoptek Reanimator | Canoptek Court | Speeds up reanimation nearby | MVP |
| Canoptek Doomstalker | Canoptek Court | Heavy ranged defensive construct | 2 |
| Tomb Sentinel and Tomb Stalker | Canoptek Court | Large ambush constructs | 3 |
| Canoptek Acanthrite | Canoptek Court | Anti-armour melee swarm | 3 |

Infantry and nobles are humanlike pawns. Scarabs, the Spyder and all Canoptek units are constructs. Praetorians are not planned.

## Cryptek Arcana

Crypteks come with roster wave 2. Each Cryptek gets one specialisation at generation, and a gene grants its abilities. All abilities are designed and written new. The four can share one new Cryptek texture until each has its own.

```mermaid
flowchart TD
    CR["Cryptek<br/>(one specialisation each)"]
    CR --> T["Technomancer<br/>Take over a machine,<br/>remake materials,<br/>raise the fallen"]
    CR --> P["Psychomancer<br/>Bend a mind,<br/>fear aura"]
    CR --> C["Chronomancer<br/>Step through space,<br/>speed and slow aura"]
    CR --> L["Plasmancer<br/>Plasma lance"]
```

## Destroyer Cult

A separate content module on Framework, Genetics and Constructs, and Core-Necrodermis. Legions Awakened is optional: when loaded, a patch adds Destroyers to the Necron raid groups. It comes after the first release, because it builds on the final Genetics and Constructs and Core-Necrodermis class names.

Gauss weapons and reanimation come from Core-Necrodermis. Leaps, burrowing, auras and multi-shot attacks start from vanilla or GrimWorld Framework parts where those fit. The one big new system is Destroyer madness:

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

## Canoptek Court

A separate content module on Framework, Genetics and Constructs, and Core-Necrodermis, with Legions Awakened optional. Every new construct is under a Cryptek's or Overlord's command and uses the shared construct control. With the right research, a Cryptek colonist calls in constructs at the Monolith. Enemy Courts arrive as a raid group of a Cryptek with constructs. It needs the Cryptek from roster wave 2.

- [ ] MVP: Canoptek Wraith and Canoptek Reanimator.
- [ ] Wave 2: Canoptek Doomstalker.
- [ ] Wave 3: Tomb Sentinel, Tomb Stalker and Canoptek Acanthrite.

## Necron vehicles

Vehicles follow the suite pattern rather than becoming an expansion: shared infrastructure in Core-Necrodermis, vehicles in Legions Awakened, each in an optional `1.7/Mods/Vehicles` folder (Vehicle Framework) with textures in `Common/Mods/Vehicles`. Core Imperialis vehicle infrastructure is not reused, because Necron content must not need Core Imperialis.

```mermaid
flowchart LR
    subgraph CN["Core-Necrodermis: 1.7/Mods/Vehicles"]
        I1["Gauss-core fuel"]
        I2["Necrodermis repair"]
        I3["Living-metal self-repair comp"]
        I4["Vehicle research and NonCE ammo"]
    end
    subgraph NM["Legions Awakened: 1.7/Mods/Vehicles"]
        V1["Ghost Ark, Annihilation Barge"]
        V2["Command Barge, Doomsday Ark"]
        V3["Night Scythe, Doom Scythe"]
    end
    FW["Framework garage doors"]
    NM --> CN
    NM --> FW
```

Every vehicle uses NonCE ammo owned by Core-Necrodermis, with Combat Extended handling inside the module behind a CE check, so nothing depends on Combat Extended's own GrimWorld patch folders.

| Vehicle | Role | Wave |
| --- | --- | --- |
| Ghost Ark | Transport with a repair and reanimation aura for Warriors | MVP |
| Annihilation Barge | Light anti-infantry tesla platform | MVP |
| Catacomb Command Barge | Fast command vehicle with an aura | 2 |
| Doomsday Ark | Heavy long-range bombard | 2 |
| Night Scythe | Aircraft for world-map troop transport | 3 |
| Doom Scythe | Death-ray gunship aircraft | 3 |
| Obelisk or Tesseract Vault | Late-game super-heavy | Later |

The Monolith stays a building. Vehicles can start once Core-Necrodermis exists (step 3); they ship with or after the first release.

## Aspectus Necrontyr

A new Necron construction and decor module, the Necron counterpart of Aspectus Imperialis. It needs only Framework, so players who want the look can use it without the other Necron modules. Pieces that use necrodermis or self-repair sit in a `1.7/Mods/Necrodermis` folder that loads only when Core-Necrodermis is active; a Royalty folder adds the throne room. The look is dark green-black metal, emerald glow and etched glyphs.

| Group | MVP pieces | Later pieces |
| --- | --- | --- |
| Architecture | Tomb walls (plain, glyph-etched, glow-seam), tomb door, 2-wide and 3-wide tomb gates, pillars, glyph obelisks; tomb flagstone, glyph tile, glowing circuit and polished obsidian floors | Phase door, player embrasure |
| Lighting | Wall glow strip, floor glyph light, standing energy lamp | Hanging tesla orb |
| Furniture | Sarcophagus bed, Throne of the Phaeron, Canoptek storage alcove | Command dais, tomb table and seats, reliquary display, Cryptek workbench skin |
| Decor | Recolourable dynasty banner | Hieroglyph wall panel, Necron lord statue, tomb brazier, broken stasis pod and rubble, glyph rug |

The module can start at any time; only its necrodermis variants wait for Core-Necrodermis (step 3).

## Endgame questline: the awakening tomb

An optional endgame that starts only if the player explores a Necron tomb and wakes it. A colony no Necron noble leads has to survive the dynasty; a colony a Necron noble leads can take it over. It ships as its own module that requires Legions Awakened (its own name is still open), after roster waves 2 and 3, and it can be switched off in the mod settings. The design follows Necron lore as closely as possible.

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

**Dynasty war.** A fixed number of rising raid waves (a mod setting, around five): siege raids with cover, bombardment and kidnapping, Scarab swarms and Deathmark assassins.

**Civilian evacuations.** When the reclaimed zone is about to reach another faction's settlement, that faction asks for help:

- **Hold the evacuation:** the player's team holds the settlement while civilians escape, against Necron harvest waves and Flayed Ones hunting stragglers.
- **Refugees at your gate:** civilians shelter at the colony for a set time, with Necron harvest raids following them.

Saved civilians raise goodwill and some may join; an evacuated settlement can resettle outside the zone. A failed or ignored evacuation means the settlement is purged. A caravan escort quest follows in a later update.

**Storming the tomb.** After the last wave the assault opens; destroying every outlying pylon site opens it early. The player fights through to the throne room, destroys the Monolith and defeats the Phaeron, a boss built on the Overlord, who reanimates in phases.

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
| Sleepers | The new stasis crypt, filled with dormant pawns |
| Tomb alert meter | New map component |
| Dynasty faction | Created at runtime from the Necron roster |
| Reclamation | A "Necron reclaimed" tile mutator (`Tile.AddMutator`, `RemoveMutator`), spreading like Biotech's world pollution |
| Raids and harvest forces | Vanilla siege, breach and kidnap raid behaviour with Necron pawns |
| Evacuation quests | Vanilla site, raid, timer and refugee hospitality pieces |
| Honour duels | New enforced 1v1 |
| Phaeron boss | A stronger Overlord that reanimates in phases |
| Ending screen | `QuestNode_EndGame` |

To check before building: whether the map portal and pocket map code works without the Anomaly DLC.

## Art

New art is the critical path. Every Necron texture, icon and sound has to be made for this project or used with clear permission from its maker; the plan does not count on art from the original module. Vanilla placeholders are used only in test builds, so code and balance can be tested before the art is finished. A release may reuse finished new Necron art as a flagged placeholder, as the Cryptek specialisations do. Parts ship in the order their art is ready.

| Part | What needs drawing |
| --- | --- |
| First version units | Warrior, Immortal and Overlord: body and head in three directions; Scarab: body in three directions |
| First version items and buildings | Gauss flayer, gauss blaster, tesla carbine, warscythe; stasis crypt, Monolith; necrodermis; faction, gene, ability and construct work-mode icons |
| Roster waves 2 and 3 | Cryptek, Lychguard, Deathmark, Flayed One, Cryptothrall and Spyder with their weapons and ability icons |
| Each Destroyer Cult unit | Body and head in three directions (or headless), weapon textures, gene, xenotype and ability icons |
| Each Canoptek construct | Body in three directions, ability icons |
| Each vehicle | Hull in four directions, turret textures, icons |
| Aspectus Necrontyr MVP | Linked wall atlases, door and gate, floor tiles, lights, bed, throne, shelf, banner with recolour mask, UI icons |

## Decisions

Decided by the maintainer:

| Date | Decision |
| --- | --- |
| 2026-12-23 | The Necrons are built from scratch. The restoration of the original Undying Legions module is dropped and none of its content is used |
| 2026-12-23 | The Necron modules are licensed under CC BY-NC-SA 4.0 |
| 2026-12-23 | The Necron module is named **Legions Awakened** |
| 2026-12-23 | Order: open bug fixes, then one smaller content release, then the Necrons |
| 2026-12-20 | Tombs are generated from vanilla pieces first and from Aspectus Necrontyr pieces once it exists |
| 2026-12-19 | Genetics and Constructs is one separate mod on Framework (Biotech-based): gene, need and biology toolkit plus shared construct control |
| 2026-12-19 | At most three frameworks: Framework, Genetics and Constructs, and the planned Psychic Framework |
| 2026-12-19 | RimWorld 1.7 only |
| 2026-12-19 | Gauss energy is Necron-only, in Core-Necrodermis |
| 2026-12-19 | Infantry humanlike; Scarabs and Spyder are constructs |
| 2026-12-19 | Turning prisoners into constructs is one shared piece, also for Adeptus Mechanicus servitors |
| 2026-12-19 | Destroyer Cult is its own module; MVP Skorpekh and Lokhust; madness is a real danger with a mod setting; reconstruction recipe in wave 3 behind research |
| 2026-12-19 | Canoptek Court is its own module; MVP Wraith and Reanimator |
| 2026-12-19 | Vehicles follow the suite pattern with gauss-core fuel and self-repair; MVP Ghost Ark and Annihilation Barge |
| 2026-12-19 | The construction set is a separate decor module named Aspectus Necrontyr, on Framework only |
| 2026-12-19 | Placeholder art: vanilla stand-ins only in test builds; releases may reuse finished Necron art as a flagged placeholder |
| 2026-12-19 | Tomb questline: player chooses ending screen or keep playing; Necron route needs a Necron noble leader; ruling gives a vassal dynasty and top summon tier; the awakening creates a new dynasty faction; own module requiring Legions Awakened; tomb alert meter; fixed rising raid waves then the assault; Lords won by duel or tribute; final duel with the Phaeron; lore-accurate reclamation that can reach the colony slowly, with a setting; evacuation quests (hold the evacuation, refugees at your gate) |
| 2026-12-18 | One faction core per xenos race: Necron content gets Core-Necrodermis and never needs Core Imperialis |

Still open:

- The package IDs of the new modules; `Grimworld.LegionsAwakened` is a proposal.
- The roster waves above are a proposal.
- The tomb questline module's name.
- **Flayer curse** (possible option only): Flayed One melee hits on Necrons could slowly turn them into Flayed Ones. It risks removing the fun for Necron colonies, so it would only ship as a mod setting, off by default or with a low chance.

All planned content remains subject to technical feasibility, available development time, artwork and applicable permissions.
