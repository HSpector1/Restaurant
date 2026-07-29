# V0 — Scale Standard (§17)

**Track:** V0 — 3D Restaurant Readability Sandbox
**Status:** **LOCKED for V0** · provisional beyond V0
**Source of truth:** `visual/RestaurantVisualSandbox/scripts/v0_config.gd`
**Contract:** see §17 (scale lock) and §18 (circulation) in
`docs/art/V0-PROTOTYPE-CONTRACT.md`

This document records the single locked scale standard used by the V0 sandbox. It is a
presentation-only reference. V0 owns no gameplay truth and is not integrated with the
C# `RestaurantSim.Core` (M0); these numbers are visual-testing starting points, not
final architectural rules. V0 **recommends** a working scale — it does not approve
visual direction or authorize any downstream milestone.

---

## 1. The unit rule

> **1 Godot unit = 1 metre.** Metric throughout.

Every distance in the sandbox is expressed in metres and consumed directly from the
config constant `SCALE_UNIT_M := 1.0`. Nothing in any scene is scaled per-scene "to
look right"; every mesh, camera, and layout reads its numbers from the same source so
the whole sandbox stays internally consistent.

---

## 2. Dimensions table (locked)

The full locked set of reference dimensions. Ranges, where given, are the visual-testing
tolerance recorded in the config; the single value is what V0 renders.

| Element | Locked value | Config constant | Tolerance / note |
|---|---|---|---|
| Adult height | 1.80 m | `HUMAN_HEIGHT_M` | 1.75–1.85 m |
| Adult capsule radius | 0.25 m | `HUMAN_RADIUS_M` | shoulder half-width proxy |
| Door | 2.05 m × 0.95 m (H × W) | `DOOR_HEIGHT_M`, `DOOR_WIDTH_M` | H 2.0–2.1, W 0.85–1.0 |
| Table 2-top | 0.70 × 0.70 m | `TABLE_2TOP` | footprint |
| Table 4-top | 1.10 × 0.80 m | `TABLE_4TOP` | footprint |
| Table height | 0.75 m | `TABLE_HEIGHT_M` | 0.74–0.78 m |
| Chair seat height | 0.45 m | `CHAIR_SEAT_H_M` | 0.43–0.48 m |
| Chair footprint | 0.48 m | `CHAIR_FOOTPRINT_M` | — |
| Counter | 0.92 m | `COUNTER_HEIGHT_M` | 0.88–0.95 m |
| Appliance block | 0.90 m (H) × 0.80 m (W) | `APPLIANCE_H_M`, `APPLIANCE_W_M` | major appliance proxy |
| Ceiling / wall height | 3.00 m | `WALL_HEIGHT_M` | interior |
| Wall thickness | 0.15 m | `WALL_THICK_M` | — |
| Main dining aisle | 1.40 m | `AISLE_MAIN_M` | comfortable circulation (§18) |
| Kitchen working aisle | 1.10 m | `AISLE_KITCHEN_M` | working width (§18) |
| Intentional pinch | 0.85 m | `AISLE_PINCH_M` | deliberate narrow-risk choke point (§18) |

Interior dividers are half-height (1.30 m) so the management camera reads over them;
that value lives in the layout script (`scripts/restaurant.gd`), not in the scale
config, and is a layout choice rather than a scale primitive.

---

## 3. The matching rule

> **Every asset is compared against the scale-reference scene, never the reverse.**

The scale-reference scene is the fixed ruler. When an imported model does not match, the
**model** is adjusted (or rejected), and the reference standard is left untouched. The
sandbox is never re-scaled to flatter an asset. This keeps a single, stable metric frame
that all evidence and every scene share.

---

## 4. Enforcement in code

`scripts/v0_config.gd` is the **single source of truth** and is loaded as the `V0`
autoload singleton. Its header states the intent directly:

> Single source of truth for the LOCKED scale standard (§17) […] Everything in the
> sandbox reads its numbers and colours from here so nothing is scaled "to look right"
> per-scene.

Enforcement is by construction rather than by assertion:

- Scene and placeholder geometry pull dimensions from the `V0.*` constants (e.g.
  `V0.HUMAN_HEIGHT_M`, `V0.DOOR_HEIGHT_M`, `V0.TABLE_4TOP`, `V0.AISLE_PINCH_M`) instead
  of inlining magic numbers.
- The scale-reference scene (`scripts/scale_reference.gd`) builds its labelled lineup
  and its metre grid from those same constants, so the reference and the working scenes
  cannot drift apart.
- Because the constants are `const` in one autoloaded file, changing the standard is a
  one-line, one-place edit — and it propagates everywhere at once.

Full config path:
`visual/RestaurantVisualSandbox/scripts/v0_config.gd`.

---

## 5. The scale-reference scene

`scripts/scale_reference.gd` renders a labelled lineup of known human-scale primitives
on a floor marked with a 1 m grid, so scale is legible even without reading every label.
The lineup places, left to right: a 1 m cube, an adult, a door frame, a 2-top table, a
4-top table, a chair, a counter, and an appliance block — each captioned with its title
and metric dimension pulled live from `V0.*`. Three floor swatches show the main-aisle
(1.40 m), kitchen-aisle (1.10 m), and pinch (0.85 m) widths for direct comparison.

Its comment states the matching rule at the point of use:

> the scene is NOT re-scaled to look right; assets are scaled to match this.

### Screenshots (evidence)

| View | File |
|---|---|
| Scale reference (perspective) | `reports/visual/v0/screenshots/50-scale-reference.png` |
| Scale reference (isometric) | `reports/visual/v0/screenshots/51-scale-reference-iso.png` |

These are the two authoritative images of the locked standard. All other V0 evidence
(cameras, scenarios, overlays, treatments) shares this same metric frame.

---

## 6. Asset-assisted scale finding

A live import was used to check the human-height standard against a real, Godot-ready
asset (see `docs/art/ASSET-EVALUATION.md` for the full asset review; it is not
reproduced here).

- **Asset:** `UAL1_Standard.glb`, from the Universal Animation Library [Standard]
  (Quaternius, CC0 — confirmed at quaternius.com on 2026-07-29).
- **Method:** imported natively into Godot 4.7 and measured.
- **Result:** **1.83 m tall.** Against the 1.80 m standard that is a scale factor of
  **0.984 — essentially 1:1, requiring no rescale.** The GLB carried 43 animations.
- **Evidence:** `reports/visual/v0/screenshots/60-asset-assisted-animation-lib.png`.

This is an independent confirmation that the 1.80 m adult standard is compatible with a
production-grade humanoid asset with no rescaling. Source binaries stay in git-ignored
placeholders (`placeholders/_assetlab/`, `local-assets/`); nothing is committed to the
public repo.

---

## 7. Lock status

- **LOCKED for V0.** These values are fixed for the duration of this experiment and are
  used by every scene, script, and captured image.
- **Provisional beyond V0.** The dimensions are visual-testing starting points, not
  final architectural rules. V0 recommends this standard; it does not approve it for any
  later milestone. Confirming or revising it beyond V0 is Howard & Aaron's decision.
- Any value not listed here or in `v0_config.gd` was **not measured in V0**.
