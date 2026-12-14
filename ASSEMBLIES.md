# GrimWorld Framework — Assembly Inventory

## Scope

Inventory audited on December 14, 2026, for RimWorld 1.7. The active distribution contains 24 DLLs: ten compiled original source projects, one reconstructed project and thirteen unchanged historical binaries. One additional migrated quest project is compiled separately but not distributed in the active assembly directory.

This inventory records static references and known testing scope, not a guarantee of runtime compatibility or redistribution rights. See [BUILDING.md](BUILDING.md), [ROADMAP.md](ROADMAP.md) and [NOTICE.md](NOTICE.md).

## Active maintained projects

All eleven active source-built assemblies target .NET 10 and reference Assembly-CSharp 1.7.9833.26819. Where used, the migrated Harmony reference is 3.0.0.0. The game and Harmony binaries are not bundled in the active directory.

| DLL | Project relative to Source/ | Purpose | Testing scope |
| --- | --- | --- | --- |
| AutoFabricationBench.dll | AutoFabricationBench/AutoFabricationBench.csproj | Automated production | Autoforge placement verified; crafting deferred |
| ChainProjectiles.dll | ChainProjectiles/ChainProjectiles.csproj | Projectile chaining | Compiled; identify active consumers |
| Chamber.dll | Chamber/Chamber/Chamber.csproj | Indoctrination chamber | Compiled; full cycle deferred to Core Imperialis |
| ColorPicker.dll | ItemPainter/ColorPicker/ColorPicker.csproj | Color selection and palettes | Basic painter regression passed |
| ExplosiveJump.dll | ExplosiveJump/ExplosiveJump.csproj | Explosive landing mechanics | Reconstructed; normal and midflight save/load tests passed |
| GrimWorld_Framework.dll | GrimWorld-Framework/GrimWorld_Framework.csproj | Core shared systems and settings | Basic smoke tests and settings persistence passed |
| GrimworldItemLimit.dll | CraftingLimit/GrimworldItemLimit.csproj | Item crafting limits | Compiled; identify active consumers |
| GW40kHediffAura.dll | GW40kHediffAura/GW40kHediffAura.csproj | Equipped aura mechanics | Basic aura test passed |
| GW4KArmor.dll | ItemPainter/GW4KArmor/GW4KArmor.csproj | Apparel painting and rendering | Original and multi-apparel painter tests passed |
| GWParryShield.dll | GWParryShield/GWParryShield.csproj | Shield parry | Basic shield parry test passed |
| gwrulers.dll | gwrulers/gwrulers.csproj | Shared ruler utilities | Compiled; detailed gameplay checks deferred |

Runtime tests above refer to the migration before the final build refactoring; the rebuilt distribution still requires a final smoke test. The lowercase rulers filename follows the compiler's output and existing internal assembly identity.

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
| GWGarageDoors.dll | 1.6.9303.4720 | 2.3.6.0 | UnityEngine.CoreModule | Garage doors and pawn jobs |
| HediffStageAttackProgress.dll | 1.5.8909.13066 | — | — | Attack-driven hediff stage progression |
| OnAttackHediff.dll | 1.5.8874.2866 | — | — | Attack-triggered hediffs |
| RecipeMod.dll | 1.5.9102.32373 | — | UnityEngine.CoreModule | Equipment repair recipes |
| ShieldApparelFix.dll | 1.6.9438.37837 | 2.3.6.0 | — | Shield rendering and apparel tracking |
| Vehicles_of_Grimworld.dll | 1.5.8871.9634 | 2.2.2.0 | UnityEngine.CoreModule | Older garage door implementation |
| WeaponSwitch.dll | 1.6.9294.7492 | 2.3.6.0 | CombatExtended; UnityEngine.CoreModule | Weapon mode switching and CE integration |
| XpDrain.dll | 1.6.9438.37837 | — | — | Equipment hediffs and kill experience |

All thirteen also reference mscorlib 4.0.0.0; some reference System.Core. Seven reference RimWorld 1.6 and six reference 1.5. Six reference UnityEngine.CoreModule and eight reference older Harmony versions. No active DLL directly references Vehicle Framework. Reflection-based or XML-based integrations may not appear in static assembly references.

## Inherited technical debt

### Garage door duplication — Core Imperialis migration

`GWGarageDoors.dll` (internal name `GarageDoors`) was introduced in upstream commit `3c1d0f4` on August 24, 2025. It overlaps with the older `Vehicles_of_Grimworld.dll`. Both define garage door classes, job drivers, work givers, DefOf and mod initialization in the `Vehicles_of_Grimworld` namespace, with Harmony ID `Vehicles_of_Grimworld.Mod`.

Both Framework and Core Imperialis define `GW_OpenGarageDoorRequest`, `GW_CloseGarageDoorRequest`, `GW_OpenGarageDoor` and `GW_CloseGarageDoor`. Core contains the actual garage building definitions. The duplicate implementations and definitions are inherited; runtime impact is not yet established.

The newer decompiled DrawColor setter appears recursive, but unresolved legacy references affect decompilation. Inspect actual IL before confirming the defect. Review original source availability and applicable permissions, then consolidate to a single compatible implementation while preserving namespace and definition names where practical. Test manual and powered doors, pawn jobs, power, rendering and save/load during Core Imperialis migration. Neither binary has been removed yet.

### Weapon switching and optional dependencies

WeaponSwitch has a direct CombatExtended reference. Verify switching with and without CE in consuming modules before claiming optional dependency safety for this component.

### Other deferred tests

- Core Imperialis: Indoctrination Chamber full cycle and garage doors.
- Masters of Mankind: Autoforge full crafting cycle and Rally the Legion activation, effects and expiration.
- Relevant consuming modules: detailed testing of remaining legacy components, ChainProjectiles and CraftingLimit.

Do not reconstruct binaries solely for modernization. Review source availability and redistribution permissions first.

## Inactive quest project

`Source/Quests/eridanus_quests/eridanus_quests/eridanus_quests.csproj` targets .NET 10 and compiles to its own `bin/Release/` directory. It is not included in the 24 active DLLs.

The historical DLL under `Source/Quests/eridanus_quests/Assemblies/` differs from the original 1.5 distributed DLL and contains older LendAstartesToFaction class names rather than the migrated LendColonistsToFaction names. Preserve it as a historical development artifact pending the quest restoration phase. Historical versions remain intact.

## Build verification

Two consecutive unified Release rebuilds using SDK 10.0.400 produced identical SHA256 hashes for all 24 active DLLs. All 12 source projects compiled successfully (including the isolated quest project); seven unused-member warnings remain. This establishes repeatability in the current environment only, not cross-machine reproducibility or complete runtime compatibility.
