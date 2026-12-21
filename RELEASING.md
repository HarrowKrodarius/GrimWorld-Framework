# Versioning and Release Standard

This document defines how GrimWorld Unofficial modules are versioned, packaged and released. It applies to Framework, Core Imperialis and every content module. Task: GW-022.

Only the maintainer (Harrow Krodarius) merges to `main`, creates tags and uploads to the Steam Workshop.

## Versions

- Every module has its own version. Modules do not have to share a number.
- The only authoritative version is `<modVersion>` in `About/About.xml`. There is no Version.txt.
- `<supportedVersions>` names the RimWorld versions a module supports. It is not the module's own version.
- The first public release of every module is `1.0.0`.
- Modules never require an exact or minimum version of another GrimWorld module.

| Part | Raise it for | Example |
| --- | --- | --- |
| Patch | Fixes only | `1.0.0` to `1.0.1` |
| Minor | New content that keeps saves working | `1.0.1` to `1.1.0` |
| Major | Changes that can break saves (renamed or removed defs, changed package ID) or a new required RimWorld version | `1.1.0` to `2.0.0` |

A test build that is not a public release adds a suffix, for example `1.1.0-beta.1`.

## Tags

Each release is an annotated tag `vX.Y.Z` on the `main` commit it was built from, in that module's repository. A tag is never moved or reused. The tag, `<modVersion>`, the top entry of `CHANGELOG.md` and the uploaded package must show the same version.

## Release package

Uploads are made from a clean export of the tag, never from a development checkout.

| Included | Left out |
| --- | --- |
| `About/` | `Source/`, `.git*`, IDE and build files |
| `LoadFolders.xml` | Folders of RimWorld versions the module does not list as supported |
| `Common/` | `Dormant/` folders |
| `1.7/` | Backup and debug files (`*.bak`, `*.pdb`) |
| Other folders that `LoadFolders.xml` or an optional mod reads (`Royalty/`, `Languages/`, `WeaponTweakData/`) | Artwork templates (`CustomArmyCreator/`) |
| `LICENSE`, `NOTICE.md`, `CHANGELOG.md` | Developer documentation |

Everything left out stays available in the GitHub repository.

Before upload:

- `About/Preview.png` must be smaller than 1 MB, otherwise Steam refuses the whole upload.
- `About/PublishedFileId.txt` must hold this continuation's own Workshop ID, or be absent for a first upload. It must never hold an ID of the original GrimWorld Team.

## Release order

Framework, Core Imperialis, Hammer of the Imperium, then the other content modules. Regiments of Renown and Dead Men need Hammer.

## Release steps

1. Freeze `staging`: only release fixes go in.
2. Set `<modVersion>` and finish `CHANGELOG.md`.
3. Fast-forward `main` to `staging`.
4. Tag the commit on `main`.
5. Build the package from the tag and test it as a clean installation.
6. Upload, and check the uploaded files once through a Workshop subscription.
7. Publish the GitHub release with the same notes, then lift the freeze.

### First upload

Workshop IDs do not exist before the first upload, so the first release has one extra round:

1. Upload every module once while its Workshop page stays private.
2. Commit each module's `About/PublishedFileId.txt`, and add the new Workshop links to the dependency lists of the modules that need it.
3. Follow the release steps above and update the private items.
4. Set the Required Items on every Workshop page. Steam does not read them from `About.xml`.
5. Make the pages public in the release order.

## Release notes

Release notes list new content, fixes, compatibility changes, save-breaking changes with what players must do, and known issues. The same text is used in `CHANGELOG.md`, the GitHub release and the Workshop change notes.

## Urgent fixes

An urgent fix for a published version starts from `main`, raises the patch number, is released with the steps above, and is merged back into `staging` the same day.
