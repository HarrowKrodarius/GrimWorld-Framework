# GrimWorld 40,000 — Mod Compatibility

This document tracks confirmed third-party mod compatibility with the
GrimWorld 40,000 Unofficial Continuation for RimWorld 1.7.

Compatibility is assessed per module and functionality. Unlisted mods
are considered untested, not necessarily incompatible.

## Compatibility Status

- 🟢 **Compatible:** Tested and working within the specified scope.
- 🟡 **Semi-Compatible:** Working with known issues or limitations.
- 🔴 **Incompatible:** Causes significant functionality issues.
- 🔵 **Patch Required:** Requires an additional compatibility patch.

## Compatibility List

| Mod | Status | GrimWorld Module | Functionality | Notes |
| --- | --- | --- | --- | --- |
| [Vault-Tec - Handy things for your vault!](https://steamcommunity.com/sharedfiles/filedetails/?id=1888778429) | 🟡 Semi-Compatible | Core Imperialis | Wall construction and research | Vault-Tec declares a duplicate `Name="Wall"` XML inheritance name, which can cause Imperial walls to inherit the Vault-Tec Blueprints research requirement. This is a pre-existing third-party conflict. |

## Reporting Issues

Report compatibility issues through the affected GrimWorld module's
GitHub issue tracker, including the modlist, relevant logs and steps
to reproduce the issue.

Compatibility with untested functionality or future mod versions
is not guaranteed.