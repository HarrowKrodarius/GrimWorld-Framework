# GrimWorld Framework — Assembly Inventory

## Scope

Inventory updated December 15, 2026, for RimWorld 1.7. The active distribution contains 23 DLLs: ten maintained original source assemblies, four reconstructed components and nine unchanged historical binaries. The full distribution contains 50 files (23 DLLs, 14 XML documentation files, 13 dependency manifests). One additional migrated quest project is compiled separately but not distributed in the active assembly directory.

This inventory records static references and known testing scope, not a guarantee of runtime compatibility or redistribution rights. See [BUILDING.md](BUILDING.md), [ROADMAP.md](ROADMAP.md) and [NOTICE.md](NOTICE.md).

## Active maintained projects

All fourteen active source-built assemblies target .NET 10 and reference Assembly-CSharp 1.7.9833.26819. Where used, the migrated Harmony reference is 3.0.0.0. The game and Harmony binaries are not bundled in the active directory.

| DLL | Project relative to Source/ | Purpose | Testing scope |
| --- | --- | --- | --- |
| AutoFabricationBench.dll | AutoFabricationBench/AutoFabricationBench.csproj | Automated production | Autoforge placement verified; crafting deferred |
| ChainProjectiles.dll | ChainProjectiles/ChainProjectiles.csproj | Projectile chaining | Compiled; identify active consumers |
| Chamber.dll | Chamber/Chamber/Chamber.csproj | Indoctrination chamber | Targeted gameplay passed; natural completion, cancel transport and occupied destruction pending |
| ColorPicker.dll | ItemPainter/ColorPicker/ColorPicker.csproj | Color selection and palettes | Basic painter regression passed |
| ExplosiveJump.dll | ExplosiveJump/ExplosiveJump.csproj | Explosive landing mechanics | Reconstructed; normal and midflight save/load tests passed |
| GrimWorld_Framework.dll | GrimWorld-Framework/GrimWorld_Framework.csproj | Core shared systems and settings | Basic smoke tests and settings persistence passed |
| GrimworldItemLimit.dll | CraftingLimit/GrimworldItemLimit.csproj | Item crafting limits | Compiled; identify active consumers |
| GW40kHediffAura.dll | GW40kHediffAura/GW40kHediffAura.csproj | Equipped aura mechanics | Basic aura test passed |
| GW4KArmor.dll | ItemPainter/GW4KArmor/GW4KArmor.csproj | Apparel painting and rendering | Original and multi-apparel painter tests passed |
| GWParryShield.dll | GWParryShield/GWParryShield.csproj | Shield parry | Equipment/parry regression accepted within scope; dedicated persistence pending |
| GWGarageDoors.dll | GWGarageDoors/GWGarageDoors.csproj | Garage doors | Consolidated; six variants, advanced 28/29 and save/load 20/20 |
| WeaponSwitch.dll | WeaponSwitch/WeaponSwitch.csproj | Weapon mode switching | Reconstructed; targeted CE/no-CE tests passed |
| ShieldApparelFix.dll | ShieldApparelFix/ShieldApparelFix.csproj | Draft-state shield rendering | Reconstructed; 22/22 gameplay tests passed |
| gwrulers.dll | gwrulers/gwrulers.csproj | Shared ruler utilities | Compiled; detailed gameplay checks deferred |

Testing scope reflects the accepted staging baseline; not all optional paths or module consumers have been tested. The lowercase rulers filename follows the compiler's output and existing internal assembly identity.

## Internal project dependencies

- Chamber → GrimWorld_Framework → GrimworldItemLimit.
- GW4KArmor → ColorPicker.

These are MSBuild project references, not references to precompiled distribution DLLs. Krafs.Publicizer 2.3.0 is a build-time dependency of GW4KArmor and the isolated quest project.

## Retained binary-only assemblies

Each DLL below was verified byte-for-byte identical to its counterpart in the retained 1.6 directory. The referenced game versions are metadata from the binary, not a statement of supported versions. Functionality descriptions are inferred from inspected class inventories.

| DLL | Referenced game version | Harmony reference | Additional notable static references | Apparent purpose |
| --- | --- | --- | --- | --- |
| BM_ApparelSet.dll | 1.6.9294.7492 | 2.3.6.0 | — | Apparel set effects and equipment restrictions |
| CompAbilityBurstProjectiles.dll | 1.5.8890.16364 | — | — | Burst projectile abilities |
| GravDamege.dll | 1.5.8909.13066 | 2.3.3.0 | UnityEngine.CoreModule | Mass-dependent damage |
| GW_ApparelRestriction.dll | 1.6.9438.37837 | 2.4.1.0 | UnityEngine.CoreModule | Apparel restrictions and wear menu patches |
| GW_PsyDamage.dll | 1.6.9303.4720 | 2.3.6.0 | UnityEngine.CoreModule | Psychic-dependent damage |
| HediffStageAttackProgress.dll | 1.5.8909.13066 | — | — | Attack-driven hediff stage progression |
| OnAttackHediff.dll | 1.5.8874.2866 | — | — | Attack-triggered hediffs |
| RecipeMod.dll | 1.5.9102.32373 | — | UnityEngine.CoreModule | Equipment repair recipes |
| XpDrain.dll | 1.6.9438.37837 | — | — | Equipment hediffs and kill experience |

All nine reference historical game assemblies. No direct Vehicle Framework reference was identified in the earlier inventory. Reflection-based or XML-based integrations may not appear in static assembly references. Retained binaries are not claimed fully compatible merely because they load.

## Resolved and retained technical debt

### Garage door duplication

The historical `GWGarageDoors.dll` (internal `GarageDoors`) introduced in upstream commit `3c1d0f4` overlapped with `Vehicles_of_Grimworld.dll`. The maintained reconstruction preserves `Vehicles_of_Grimworld` namespace, existing state keys and jobs. The redundant older assembly is excluded from 1.7; historical distributions remain intact. Framework owns shared jobs/designations and Core owns buildings. Actual vehicle passage, multi-map behavior and exceptional transfer paths remain follow-up tests.

### Weapon switching and optional dependencies

The reconstructed WeaponSwitch no longer directly references CombatExtended. Targeted CE and non-CE gameplay passed in the tested setup. Optional retain-ammo, delayed job and exceptional rollback paths remain unverified. CE conversion patches remain upstream-owned.

### Shield rendering and legacy apparel restrictions

ShieldApparelFix retains the internal assembly name `ShieldApparel`; it now invalidates graphics on actual draft-state changes rather than periodically notifying the apparel tracker. All 22 manual gameplay checks passed. The retained `GW_ApparelRestriction.dll` has 12 known XML references in Masters and Talons. Its general reconstruction is deferred until Phase 03; fix demonstrated release-blocking defects during module restoration.

### Angels of Death consumer validation

The December 16, 2026 Angels acceptance used the unchanged
Framework distribution from staging baseline `4aaeb29`.

| Assembly | Consumer validation |
| --- | --- |
| ShieldApparelFix.dll | Managed name ShieldApparel; expected registrations and draft-state visibility passed |
| GW4KArmor.dll | Apparel rendering and painter behavior passed |
| ColorPicker.dll | Multi-apparel recoloring and chapter palettes passed |
| GrimWorld_Framework.dll | Representative shared systems and fabrication integration passed |
| GravDamege.dll | Assembly availability and representative mass-based damage passed |

The obsolete local Angels ShieldApparel source project was
retired because Framework provides the maintained functionality.

No Framework assembly changes were required.

### Grav Damage legacy implementation

Framework retains the original binary `GravDamege.dll`.

Angels consumes `GravDamege.ModExtension_MassToDamage`.
The historical assembly and namespace spelling is preserved.

The inspected implementation uses target pawn definition base
mass and inventory item definition base masses to calculate
additional damage.

Representative gameplay behavior passed. Existing configured
thresholds and damage multipliers remain unchanged.

Potential Phase 03 investigation areas include inventory stack
counts, actual item mass, equipment mass, defensive null
handling, threshold validation and native damage processing.

These are potential modernization improvements, not confirmed
migration defects. No reconstruction is required for the
accepted Angels migration.

### Other deferred tests

- Core: Chamber natural completion, transport cancellation and occupied destruction; Cogitator lifecycle and transactions; garage passage and exceptional paths; parry persistence.
- Masters: Autoforge full crafting cycle and Rally the Legion activation, effects and expiration.
- Consuming modules: ChainProjectiles, CraftingLimit and remaining legacy component behavior.
- Unattributed native allocation warnings: investigate as warranted; do not attribute them to ShieldApparel without evidence.

Retain functional legacy code through release. Review source availability and redistribution rights before modernization in Phase 03.

## Inactive quest project

`Source/Quests/eridanus_quests/eridanus_quests/eridanus_quests.csproj` targets .NET 10 and compiles to its own `bin/Release/` directory. It is not included in the 23 active DLLs.

The historical DLL under `Source/Quests/eridanus_quests/Assemblies/` differs from the original 1.5 distributed DLL and contains older LendAstartesToFaction class names rather than the migrated LendColonistsToFaction names. Preserve it as a historical development artifact pending the quest restoration phase. Historical versions remain intact.

## Build verification

The December 15, 2026 maintained rebuild using SDK 10.0.400 reproduced all 50 accepted runtime files byte-for-byte. The 14 maintained DLLs and nine preserved legacy DLLs passed inventory verification. Seven existing unused-member warnings remain; zero build errors. The isolated quest build was verified independently earlier. This establishes same-environment repeatability, not cross-machine reproducibility or complete runtime compatibility.

ShieldApparel generated XML and JSON are LF in Git and CRLF in the current runtime checkout; byte-level normalization and checkout equivalence were verified. Four generated whitespace-only XML lines were accepted without editing the artifact. Repository-wide line-ending and generated-file policies are reviewed during Phase 01 standardization.
