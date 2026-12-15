#!/usr/bin/env bash

# GrimWorld 40,000 - Framework
# Unified build and assembly verification script.
#
# Maintainer: Harrow Krodarius
# Original framework: Original GrimWorld Team

set -euo pipefail

#region Configuration

SOURCE_DIR="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"
ROOT_DIR="$(cd "$SOURCE_DIR/.." && pwd)"

cd "$ROOT_DIR"

ACTIVE_DIR="1.7/Assemblies"
LEGACY_DIR="1.6/Assemblies"

REBUILD=false
VERIFY_ONLY=false
INCLUDE_LEGACY=false

# Top-level projects. Internal project dependencies are built
# automatically through MSBuild ProjectReference declarations.
PROJECTS=(
    "Source/AutoFabricationBench/AutoFabricationBench.csproj"
    "Source/ChainProjectiles/ChainProjectiles.csproj"
    "Source/Chamber/Chamber/Chamber.csproj"
    "Source/ExplosiveJump/ExplosiveJump.csproj"
    "Source/GW40kHediffAura/GW40kHediffAura.csproj"
    "Source/GWGarageDoors/GWGarageDoors.csproj"
    "Source/GWParryShield/GWParryShield.csproj"
    "Source/gwrulers/gwrulers.csproj"
    "Source/ItemPainter/GW4KArmor/GW4KArmor.csproj"
    "Source/ShieldApparelFix/ShieldApparelFix.csproj"
    "Source/WeaponSwitch/WeaponSwitch.csproj"
)

# The garage door assembly retains its original internal identity,
# which differs from its distributed filename.
GARAGE_DOOR_PROJECT="Source/GWGarageDoors/GWGarageDoors.csproj"
GARAGE_DOOR_OUTPUT="Source/GWGarageDoors/bin/Release"

# Preserve the original shield assembly identity while distributing
# the maintained implementation under its historical filename.
SHIELD_APPAREL_PROJECT="Source/ShieldApparelFix/ShieldApparelFix.csproj"
SHIELD_APPAREL_OUTPUT="Source/ShieldApparelFix/bin/Release"

LEGACY_QUEST_PROJECT="Source/Quests/eridanus_quests/eridanus_quests/eridanus_quests.csproj"

# Assemblies compiled from maintained source projects.
COMPILED_ASSEMBLIES=(
    "AutoFabricationBench.dll"
    "ChainProjectiles.dll"
    "Chamber.dll"
    "ColorPicker.dll"
    "ExplosiveJump.dll"
    "GrimWorld_Framework.dll"
    "GrimworldItemLimit.dll"
    "GW40kHediffAura.dll"
    "GW4KArmor.dll"
    "GWGarageDoors.dll"
    "GWParryShield.dll"
    "gwrulers.dll"
    "ShieldApparelFix.dll"
    "WeaponSwitch.dll"
)

# Original binary-only assemblies retained for compatibility.
LEGACY_ASSEMBLIES=(
    "BM_ApparelSet.dll"
    "CompAbilityBurstProjectiles.dll"
    "GravDamege.dll"
    "GW_ApparelRestriction.dll"
    "GW_PsyDamage.dll"
    "HediffStageAttackProgress.dll"
    "OnAttackHediff.dll"
    "RecipeMod.dll"
    "XpDrain.dll"
)

#endregion

#region Argument Handling

show_help() {
    cat <<'HELP'
GrimWorld Framework Build System

Usage:
    bash Source/build.sh [options]

Options:
    --rebuild          Recompile all active source projects.
    --verify           Verify assembly inventory without building.
    --include-legacy   Also compile the isolated legacy quest project.
    --help, -h         Display this help message.

Environment overrides:
    RimWorldPath       RimWorld installation directory.
    HarmonyPath        Full path to the required 0Harmony.dll.

Examples:
    bash Source/build.sh
    bash Source/build.sh --rebuild
    bash Source/build.sh --verify
    bash Source/build.sh --rebuild --include-legacy

The legacy quest assembly is never distributed in 1.7/Assemblies.
Original binary-only assemblies are preserved unchanged.
HELP
}

while [[ $# -gt 0 ]]; do
    case "$1" in
        --rebuild)
            REBUILD=true
            ;;
        --verify)
            VERIFY_ONLY=true
            ;;
        --include-legacy)
            INCLUDE_LEGACY=true
            ;;
        --help|-h)
            show_help
            exit 0
            ;;
        *)
            echo "ERROR: Unknown argument: $1"
            exit 1
            ;;
    esac

    shift
done

if [[ "$VERIFY_ONLY" == true ]] &&
   [[ "$REBUILD" == true || "$INCLUDE_LEGACY" == true ]]; then
    echo "ERROR: --verify cannot be combined with build options."
    exit 1
fi

#endregion

#region Utility Functions

print_section() {
    echo
    echo "=================================================="
    echo " $1"
    echo "=================================================="
}

fail() {
    echo "ERROR: $1" >&2
    exit 1
}

# Resolve an assembly filename without relying on filename casing.
find_assembly() {
    local directory="$1"
    local name="$2"

    find "$directory" -maxdepth 1 \
        -type f -iname "$name" -print -quit
}

#endregion

#region Dependency Validation

validate_dependencies() {
    print_section "VALIDATING BUILD DEPENDENCIES"

    command -v dotnet >/dev/null 2>&1 ||
        fail ".NET SDK not found."

    echo "Installed .NET SDK:"
    dotnet --version

    # Use the same defaults as Directory.Build.props.
    local rimworld="${RimWorldPath:-$ROOT_DIR/../..}"
    local harmony="${HarmonyPath:-$rimworld/../../workshop/content/294100/2009463077/1.7/Assemblies/0Harmony.dll}"

    # Convert Windows paths for filesystem checks in Git Bash.
    if command -v cygpath >/dev/null 2>&1; then
        rimworld="$(cygpath -u "$rimworld")"
        harmony="$(cygpath -u "$harmony")"
    fi

    local assembly

    for assembly in Assembly-CSharp.dll UnityStubs.dll Waylith.dll; do
        [[ -f "$rimworld/$assembly" ]] ||
            fail "Missing game assembly: $rimworld/$assembly"

        echo "[PASS] $assembly"
    done

    [[ -f "$harmony" ]] ||
        fail "Harmony assembly not found: $harmony"

    echo "[PASS] Harmony"

    [[ -f Source/Directory.Build.props ]] ||
        fail "Shared build configuration missing."

    echo "[PASS] Directory.Build.props"

    local project

    for project in "${PROJECTS[@]}"; do
        [[ -f "$project" ]] ||
            fail "Missing project: $project"
    done

    if [[ "$INCLUDE_LEGACY" == true ]]; then
        [[ -f "$LEGACY_QUEST_PROJECT" ]] ||
            fail "Legacy quest project missing."
    fi

    echo "[PASS] Required source projects found."
}

#endregion

#region Assembly Verification

verify_legacy_assemblies() {
    print_section "VERIFYING ORIGINAL LEGACY ASSEMBLIES"

    local name original active

    for name in "${LEGACY_ASSEMBLIES[@]}"; do
        original="$(find_assembly "$LEGACY_DIR" "$name")"
        active="$(find_assembly "$ACTIVE_DIR" "$name")"

        [[ -n "$original" ]] ||
            fail "Historical assembly missing: $name"

        [[ -n "$active" ]] ||
            fail "Active legacy assembly missing: $name"

        cmp -s "$original" "$active" ||
            fail "Legacy assembly differs from original: $name"

        echo "[PASS] $name"
    done
}

verify_assembly_inventory() {
    print_section "VERIFYING ACTIVE ASSEMBLY INVENTORY"

    local name actual expected
    local count

    [[ -d "$ACTIVE_DIR" ]] ||
        fail "Active assembly directory missing."

    for name in "${COMPILED_ASSEMBLIES[@]}"; do
        actual="$(find_assembly "$ACTIVE_DIR" "$name")"

        [[ -n "$actual" && -s "$actual" ]] ||
            fail "Compiled assembly missing or empty: $name"

        echo "[PASS] $(basename "$actual")"
    done

    verify_legacy_assemblies

    # Compare complete inventories, ignoring filename casing.
    expected="$(
        printf '%s\n' \
            "${COMPILED_ASSEMBLIES[@]}" \
            "${LEGACY_ASSEMBLIES[@]}" |
            tr '[:upper:]' '[:lower:]' |
            LC_ALL=C sort
    )"

    actual="$(
        find "$ACTIVE_DIR" -maxdepth 1 \
            -type f -iname '*.dll' -printf '%f\n' |
            tr '[:upper:]' '[:lower:]' |
            LC_ALL=C sort
    )"

    if [[ "$expected" != "$actual" ]]; then
        echo "Unexpected assembly inventory:"
        diff -u \
            <(printf '%s\n' "$expected") \
            <(printf '%s\n' "$actual") || true

        fail "Active assembly inventory does not match expectations."
    fi

    count="$(
        find "$ACTIVE_DIR" -maxdepth 1 \
            -type f -iname '*.dll' | wc -l
    )"

    echo
    echo "[PASS] Active DLL count: $count"
    echo "[PASS] No unexpected DLLs."
    echo "[PASS] No bundled game or Harmony assemblies."
    echo "[PASS] Legacy quest assembly excluded."

    print_section "ASSEMBLY SHA256 HASHES"

    find "$ACTIVE_DIR" -maxdepth 1 \
        -type f -iname '*.dll' -print0 |
        sort -z |
        xargs -0 -r sha256sum
}

#endregion

#region Compilation

build_project() {
    local project="$1"

    local arguments=(
        build
        "$project"
        --configuration Release
    )

    if [[ "$REBUILD" == true ]]; then
        arguments+=(--no-incremental)
    fi

    print_section "BUILDING $(basename "$project")"

    dotnet "${arguments[@]}"
}

# Distribute the maintained garage door assembly while preserving
# its original internal assembly identity and distributed filename.
distribute_garage_door_assembly() {
    print_section "DISTRIBUTING GARAGE DOOR ASSEMBLY"

    local assembly="$GARAGE_DOOR_OUTPUT/GarageDoors.dll"
    local documentation="$GARAGE_DOOR_OUTPUT/GarageDoors.xml"

    local target_assembly="$ACTIVE_DIR/GWGarageDoors.dll"
    local target_documentation="$ACTIVE_DIR/GWGarageDoors.xml"

    [[ -s "$assembly" ]] ||
        fail "Compiled garage door assembly missing or empty."

    [[ -s "$documentation" ]] ||
        fail "Garage door XML documentation missing or empty."

    if [[ -n "$(find_assembly \
        "$ACTIVE_DIR" "Vehicles_of_Grimworld.dll")" ]]; then

        fail "Redundant garage door assembly is still active."
    fi

    cp -f -- "$assembly" "$target_assembly"
    cp -f -- "$documentation" "$target_documentation"

    cmp -s "$assembly" "$target_assembly" ||
        fail "Distributed garage door assembly differs from build output."

    cmp -s "$documentation" "$target_documentation" ||
        fail "Distributed garage door documentation differs from build output."

    echo "[PASS] Garage door assembly distributed."
    echo "[PASS] Garage door XML documentation distributed."
    echo "[PASS] Distributed files match compilation output."
}

# Distribute the maintained shield rendering assembly while preserving
# its original internal assembly identity and distributed filename.
distribute_shield_apparel_assembly() {
    print_section "DISTRIBUTING SHIELD APPAREL ASSEMBLY"

    local extension source target

    # Do not allow both internal and historical filenames to be active.
    if [[ -n "$(find_assembly "$ACTIVE_DIR" "ShieldApparel.dll")" ]]; then
        fail "Unexpected ShieldApparel.dll in active distribution."
    fi

    # Verify the complete output before replacing any distributed file.
    for extension in dll xml deps.json; do
        source="$SHIELD_APPAREL_OUTPUT/ShieldApparel.$extension"

        [[ -s "$source" ]] ||
            fail "Shield apparel build output missing or empty: $source"
    done

    # Distribute all maintained project artifacts.
    for extension in dll xml deps.json; do
        source="$SHIELD_APPAREL_OUTPUT/ShieldApparel.$extension"
        target="$ACTIVE_DIR/ShieldApparelFix.$extension"

        cp -f -- "$source" "$target"

        cmp -s "$source" "$target" ||
            fail "Distributed shield apparel artifact differs from build output: $target"

        echo "[PASS] Shield apparel artifact distributed: $target"
    done
}

build_framework() {
    local project

    # Reject the redundant assembly before rebuilding any projects.
    if [[ -n "$(find_assembly \
        "$ACTIVE_DIR" "Vehicles_of_Grimworld.dll")" ]]; then

        fail "Retire Vehicles_of_Grimworld.dll before building the consolidated Framework."
    fi

    for project in "${PROJECTS[@]}"; do
        build_project "$project"

        if [[ "$project" == "$GARAGE_DOOR_PROJECT" ]]; then
            distribute_garage_door_assembly
        elif [[ "$project" == "$SHIELD_APPAREL_PROJECT" ]]; then
            distribute_shield_apparel_assembly
        fi
    done
}

build_legacy_quest() {
    print_section "BUILDING ISOLATED LEGACY QUEST PROJECT"

    build_project "$LEGACY_QUEST_PROJECT"

    local output
    output="$(dirname "$LEGACY_QUEST_PROJECT")/bin/Release/eridanus_quests.dll"

    [[ -s "$output" ]] ||
        fail "Isolated quest assembly was not generated."

    echo "[PASS] Legacy quest assembly compiled."
    echo "Output: $output"
    echo "The quest assembly remains outside the active distribution."
}

#endregion

#region Entry Point

print_section "GRIMWORLD FRAMEWORK BUILD SYSTEM"

echo "Repository: $ROOT_DIR"
echo "Configuration: Release"
echo "Full rebuild: $REBUILD"
echo "Verification only: $VERIFY_ONLY"
echo "Include isolated legacy quest: $INCLUDE_LEGACY"

if [[ "$VERIFY_ONLY" == true ]]; then
    verify_assembly_inventory

    print_section "VERIFICATION SUCCESSFUL"
    exit 0
fi

validate_dependencies

# Ensure original assemblies are intact before compilation.
verify_legacy_assemblies

build_framework

if [[ "$INCLUDE_LEGACY" == true ]]; then
    build_legacy_quest
fi

# Confirm compilation did not introduce unexpected assemblies
# or modify any of the original binary-only components.
verify_assembly_inventory

print_section "BUILD SUCCESSFUL"

echo "Compiled active projects: ${#COMPILED_ASSEMBLIES[@]}"
echo "Preserved legacy assemblies: ${#LEGACY_ASSEMBLIES[@]}"
echo "Active assembly directory: $ACTIVE_DIR"

if [[ "$INCLUDE_LEGACY" == true ]]; then
    echo "Isolated legacy quest project: Compiled"
else
    echo "Isolated legacy quest project: Skipped"
fi

#endregion
