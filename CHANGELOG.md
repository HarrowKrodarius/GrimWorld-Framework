# Changelog

Player-facing changes to GrimWorld Framework (GrimWorld Unofficial). Versions follow the
[release standard](https://github.com/HarrowKrodarius/GrimWorld-Framework/blob/staging/RELEASING.md).

## 1.0.1 - tbd

First release of the unofficial continuation, for RimWorld 1.7. It continues the
original GrimWorld Team's last 1.6 version.


### Fixes

- Added a fallback in case there is no pallete assigned to pawns

### Not active

- The original parent-faction and Deathwatch quest system. Its source is kept for later.


## 1.0.0 - 2026-12-22

First release of the unofficial continuation, for RimWorld 1.7. It continues the
original GrimWorld Team's last 1.6 version.

### New

- Multi-apparel painter: colour all worn GrimWorld apparel in one window, with a live
  pawn preview, chapter and custom palettes, and per-item colours and patterns.
  Left-click the Color Apparel button for the new painter, right-click for the original one.
- A GrimWorld category in storage and bill filters. Shields from all modules sit in one group.

### Compatibility

- RimWorld 1.7, with Harmony as the only requirement.
- Coloured armour is drawn by a new shader made for RimWorld 1.7.
- With [FSF] Complex Jobs, work at the GrimWorld fabrication benches belongs to Fabricate.
- Weapon switching no longer needs Combat Extended files, and works with or without it.

### Fixes

- Apparel patterns: wrong or missing pattern choices and pattern thumbnails.
- Equipment restrictions by gene, xenotype and implant now also apply when pawns choose
  their own apparel.
- Shield parry: the parry state is saved, and one parry can no longer trigger itself again.
- Indoctrination Chamber: prisoner checks, transport, ejection and saving.
- Garage doors: opening, reservations and saving, for all six door types.
- Shields refresh when a pawn is drafted or undrafted instead of on a timer.

### Not active

- The original parent-faction and Deathwatch quest system. Its source is kept for later.
