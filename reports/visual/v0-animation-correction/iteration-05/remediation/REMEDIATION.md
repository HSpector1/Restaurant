# Loop 5 — Targeted Remediation (interaction + style gates)

Follow-up to the Loop-5 Conditional-Pass (commit 89aed1f). Three gates were below bar and were
remediated here. Verdict from an independent adversarial re-review: **all three now pass.**

## Scope (exactly the three authorized items)
1. **Server-tray contact and intentional grip**
2. **Eating action with a visible food/utensil prop**
3. **Chest-garment silhouette and fit**

## What changed
- **Garment (style):** the flat floating chest panel is replaced by a **body-hugging t-shirt** —
  tapered torso that extends down to the trouser waist (no bare midriff), **rounded shoulder caps +
  short skinned sleeves** (deform with the arms), and a **collar/neckline**. Applied to server, cook,
  and all six customers. (`build_hybrid.py` garment block.)
- **Server tray (prop):** serve forearm lowered to a natural carry height; tray now rests **level on
  the supporting hand** (`prop_socket.gd` tray default `rx=-20`, forward on the palm) instead of
  clipping the wrist. Cook keeps the closed-fist grip **wrapped around a tool handle**.
- **Continuous carry (prop):** new **WalkCarry** clip — legs keep the Walk motion while the right arm
  is pinned in the carry pose, so the tray stays gripped through a full walk cycle
  (`author_walkcarry` in `build_hybrid.py`; recording via `carry_rec.gd`).
- **Eating (action readability):** a **fork with a visible food morsel** is socketed to the eating
  hand (`prop_socket.gd` `_food()`), raised to the mouth — eating now reads unambiguously.

## Updated scores (independent adversarial re-review)

| Gate | Bar | Before (89aed1f) | After remediation | Result |
|---|---|---|---|---|
| **Prop interaction** | ≥ 4.0 | 3.5 | **4.3** | ✅ PASS |
| **Customer action readability** | ≥ 4.0 | 3.5 | **4.2** | ✅ PASS |
| **Style compatibility** | ≥ 4.2 | 3.5 | **4.4** | ✅ PASS |

Independent findings (verbatim substance): tray underside sits flat on the hand with no gap;
cook's fist genuinely wraps the tool handle; the tray stays held through all 3 walk-cycle frames;
eat now shows a fork + orange morsel at the mouth; impatient (two-arm shrug) is distinct from seek
(single overhead raise); garment reads as a real fitted shirt with sleeves/collar, floating-panel
defect gone. Remaining items are cosmetic polish (slightly tilted tray, small morsel, mildly puffy
shoulder caps), not gate failures.

## Regression — previously-accepted work verified unchanged

| Dimension | Bar | Result | Evidence |
|---|---|---|---|
| Sitting (no float/sink/collapse) | ≥4 | ✅ feet flat, grounded shadows, clean seat | regression-sit.png, regression-lod-sit.png |
| Overall deformation | ≥4 | ✅ clean thigh_l weight gradient, no tearing | regression-weights-thigh_l.png, regression-skeleton.png |
| LOD integrity | ≥4 | ✅ LOD1 matches LOD0 in sit+seek | regression-lod-sit.png, regression-lod-seek.png |
| Godot reliability | ≥4 | ✅ no script/parse errors across all captures | (clean capture logs) |
| Pipeline reproducibility | ≥4 | ✅ deterministic from seed params, no Math.random | VALIDATOR.txt |

**No regression found.**

## Performance (real, render-independent geometry cost — final assets)
Garment adds geometry, so absolute tris rose vs 89aed1f, but the LOD saving holds:

| Metric | LOD0 | LOD1 |
|---|---|---|
| Scene tris (server+cook+4 customers) | 99,552 | 72,064 (**−27.6% scene**) |
| Customer tris each | 16,543 | 9,671 (**−41.5%**, still in 7–10k target) |
| Draw calls | 350 | 342 |

(gpu_ms unavailable/0 offscreen as before; this run did report fps 84/69 but that is not a reliable
GPU benchmark on this headless session — geometry counts are the authoritative figure.)

## Evidence in this folder
Before/after prop: `tray-contact-before.png` → `tray-contact-after.png`, `cook-tool-grip.png`.
Continuous carry: `tray-carry.mp4`, `tray-carry.gif`, `tray-carry-filmstrip.png`.
Eating with prop: `eating-before.png` → `eating-with-prop.png`.
Before/after garment: `garment-before.png` → `garment-after.png`, `garment-clay-before.png` →
`garment-clay-after.png`.
Regression: `regression-sit.png`, `regression-lod-sit.png`, `regression-lod-seek.png`,
`regression-skeleton.png`, `regression-weights-thigh_l.png`.
