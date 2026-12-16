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

Active output: `1.7/Assemblies/`. Expected inventory: 14 maintained DLLs produced through 11 top-level build targets, plus nine original binary-only DLLs (23 DLLs total). There are 14 XML documentation files and 13 dependency manifests, for 50 total files. XML documentation and dependency metadata are retained for the maintained projects. Debug information is embedded in the rebuilt assemblies. GarageDoors is distributed as GWGarageDoors.dll and .xml; ShieldApparel is distributed as ShieldApparelFix.dll, .xml and .deps.json. Internal assembly identities are preserved.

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

The December 15, 2026 post-commit rebuild reproduced all 50 accepted runtime files using SDK 10.0.400. The example above checks DLLs only; compare every distribution file for full artifact reproducibility. Cross-machine reproducibility and isolated quest DLL hash repeatability have not been independently verified.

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

Build and review changes on a dedicated branch before integration into staging. Review Git diffs, ensure no unrelated binaries or generated obj/bin files are staged, and verify in-game behavior before promoting a build. Historical version directories are preserved; the current build targets RimWorld 1.7 only. Keep source and distribution commits separate; combine publication and staging integration after successful validation. Preserve the accepted distribution before rebuilding and investigate differences only when they arise. The independent RuntimeTestRunner is development-only and not shipped with the mod.

Git currently stores ShieldApparel generated text with LF and checks it out with CRLF on the tested machine. Do not manually edit generated XML to remove whitespace-only lines. Standardize line endings during Phase 01 after reviewing the effects on reproducibility. See the [repository standard](ROADMAP.md#repository-and-file-structure-standard).

## Reusable runtime diagnostics

RuntimeTestRunner is independent development tooling and is not a player dependency or part of the mod distribution.

The accepted tooling staging baseline for Angels of Death is `e30c22796f30e82c8b6b7dc69fcbc4cc857d1508`.

| Profile | Specification |
| --- | --- |
| framework-core | core-imperialis.json |
| framework-core-angels | angels-of-death.json |

From the RuntimeTestRunner repository root:

```bash
bash run.sh --profile framework-core-angels --check angels-of-death --timeout 600
```

The Angels specification contains seven assembly assertions, 76 definition assertions and eight Harmony assertions. Its accepted runtime run passed 119/119 automated checks and 93/93 in-game assertions. A separate manual gameplay session passed 23/23 tester-reported checks.

Acceptance run: `10ba5dc491404116acce2bb3947610e0`.

Framework and Core distributions were unchanged throughout Angels acceptance. Manual gameplay logs were unavailable and no dedicated gameplay save was retained. Enabled Combat Extended and Vehicle Framework integrations and historical save compatibility remain unverified.

## Content integrity verification

| Method | Purpose |
| --- | --- |
| Raw SHA256 | Exact filesystem byte preservation |
| Git blob identity | Committed file content across checkouts |
| Git tree identity | Complete committed repository content |
| Explicit text normalization | Verified line-ending equivalence |

Git checkout operations may change text line endings without changing committed content. For example:

```bash
git rev-parse HEAD:About/About.xml
git hash-object --path=About/About.xml About/About.xml
git ls-files --eol -- About/About.xml
```

Do not automatically classify raw checksum mismatches as harmless. Verify committed blob identity, actual byte representation and repository attributes. Preserve original acceptance manifests and record separate checkout-specific manifests where justified.

Generate new diagnostic files using the repository's required line endings. Do not disable Git safety settings or mass-normalize historical distributions. Binary assets, accepted DLLs and protected historical content continue to require exact byte preservation.

## Documentation-only integration

Review Framework central documentation after every completed module update. Record accepted baselines, module status, shared ownership, validation scope and deferred limitations.

Use targeted Bash-based edits, preserve backups, review Git diffs and verify that runtime distributions remain unchanged. Commit documentation-only changes separately. Do not rebuild or repeat runtime testing solely because documentation changed.

## Development artifact retention

Automatic runtime artifact cleanup is the next agreed development tooling task. Until a retention mechanism is implemented and validated, preserve existing acceptance evidence and recovery backups. Never remove accepted distribution files, historical versions or required recovery evidence as part of temporary artifact cleanup.

See [README.md](README.md), [ROADMAP.md](ROADMAP.md) and [NOTICE.md](NOTICE.md).
