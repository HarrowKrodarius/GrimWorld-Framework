# Building GrimWorld Framework

## Requirements

- .NET 10 SDK (verified with 10.0.400).
- RimWorld 1.7 installation containing Assembly-CSharp.dll, UnityStubs.dll and Waylith.dll.
- Compatible Harmony 1.7 installation (Workshop item 2009463077; migrated references use assembly version 3.0.0.0).
- Git and Bash (Git Bash on Windows), with standard GNU utilities.
- NuGet access or a populated package cache for Krafs.Publicizer 2.3.0.

Close RimWorld before rebuilding its active assemblies. Do not redistribute game assemblies or bundle Harmony with the active distribution.

## Quick start

From the repository root:

```bash
bash Source/build.sh
```

| Command | Purpose |
| --- | --- |
| `bash Source/build.sh` | Incremental Release build |
| `bash Source/build.sh --rebuild` | Full Release recompilation |
| `bash Source/build.sh --verify` | Read-only assembly inventory and legacy integrity verification |
| `bash Source/build.sh --include-legacy` | Build active projects and isolated quest project |
| `bash Source/build.sh --rebuild --include-legacy` | Full rebuild including isolated quests |
| `bash Source/build.sh --help` | Display options |

`--verify` cannot be combined with build options. It does not need the SDK. Build failure can leave partially updated outputs; do not launch the game until a complete build and inventory verification succeed.

## Installation paths

`Source/Directory.Build.props` defines shared properties, including .NET 10, deterministic compilation, XML documentation and embedded debug information. Individual projects retain their assembly identities, references, compiler exclusions and output paths.

The default layout assumes the repository is inside `RimWorld/Mods/`, with Harmony in the same Steam library's Workshop directory. `RimWorldPath` points to the game installation root; `HarmonyPath` points to the full 0Harmony.dll path.

For a different installation, use absolute paths. Example for Git Bash (replace paths as needed):

```bash
RimWorldPath='F:/SteamLibrary/steamapps/common/RimWorld' \
HarmonyPath='F:/SteamLibrary/steamapps/workshop/content/294100/2009463077/1.7/Assemblies/0Harmony.dll' \
bash Source/build.sh --rebuild
```

The paths may also be supplied as MSBuild properties for individual builds. Game references have Private=false. The shared build configuration does not copy external game or Harmony assemblies into the active distribution.

## Building an individual project

```bash
dotnet build Source/ItemPainter/GW4KArmor/GW4KArmor.csproj -c Release
```

MSBuild builds ColorPicker automatically. Similarly, building Chamber builds GrimWorld_Framework and GrimworldItemLimit automatically.

## Output and verification

Active output: `1.7/Assemblies/`. Expected inventory: 11 source-built DLLs plus 13 original binary-only DLLs. XML documentation and dependency metadata are retained for the maintained projects. Debug information is embedded in the rebuilt assemblies.

The script verifies the DLL inventory and compares each retained legacy DLL with its 1.6 counterpart before and after compilation. It does not establish runtime compatibility, independently authenticate upstream provenance, or verify redistribution rights. See [ASSEMBLIES.md](ASSEMBLIES.md).

The optional quest build outputs to `Source/Quests/eridanus_quests/eridanus_quests/bin/Release/`. Never copy it to the active distribution until the quest system has been restored and tested.

## Repeatability

Run two full builds with unchanged inputs and compare hashes:

```bash
bash Source/build.sh --rebuild --include-legacy &&
find 1.7/Assemblies -maxdepth 1 -type f -iname '*.dll' -print0 | sort -z | xargs -0 sha256sum > /tmp/gw-before.sha256
```

```bash
bash Source/build.sh --rebuild --include-legacy &&
find 1.7/Assemblies -maxdepth 1 -type f -iname '*.dll' -print0 | sort -z | xargs -0 sha256sum > /tmp/gw-after.sha256

diff -u /tmp/gw-before.sha256 /tmp/gw-after.sha256
```

The December 14, 2026 audit passed with identical hashes for all 24 active DLLs using SDK 10.0.400. Cross-machine reproducibility and isolated quest DLL hash repeatability have not been independently verified.

## Known compiler warnings

The complete build succeeds with zero errors and seven warnings:

| Project | Diagnostic | Member |
| --- | --- | --- |
| GrimworldItemLimit | CS0414 | _cachedItemsCrafted |
| ColorPicker | CS0169 | _tempPreviewBG |
| ColorPicker | CS0169 | _pickAreaBG |
| ColorPicker | CS0169 | _hueSliderBG |
| ColorPicker | CS0169 | _alphaSliderBG |
| ColorPicker | CS0169 | _previewColorTex |
| ColorPicker | CS0067 | HSVChanged |

These unused-member warnings are retained rather than removing potentially relevant API or historical code without review.

## Development workflow

Build and review changes on a dedicated branch before integration into staging. Review Git diffs, ensure no unrelated binaries or generated obj/bin files are staged, and verify in-game behavior before promoting a build. Historical version directories are preserved; the current build targets RimWorld 1.7 only.

See [README.md](README.md), [ROADMAP.md](ROADMAP.md) and [NOTICE.md](NOTICE.md).
