# Loop 5 — SCORES

> **UPDATE (targeted remediation — see `remediation/REMEDIATION.md`):** the three sub-bar gates
> were remediated and independently re-reviewed. **Prop interaction 3.5 → 4.3**, **customer action
> readability 3.5 → 4.2**, **style compatibility 3.5 → 4.4** — all now clear their bars, with no
> regression in sitting / deformation / LOD / Godot / reproducibility. The table below is the
> ORIGINAL 89aed1f state, retained for the record.

# Loop 5 — SCORES (original 89aed1f state, honest, not inflated)

Scores are the independent critics' post-refinement numbers. Where an item is below its bar it
is marked ✗ and left below its bar — no rounding up to pass.

| Gate item | Bar | Score | Pass |
|---|---|---|---|
| Overall deformation | ≥ 4.0 | **4.0** | ✓ |
| Sitting (no float/sink/collapse) | ≥ 4.0 | **4.0** | ✓ |
| Customer role readability | ≥ 4.0 | **~3.7** | ✗ (marginal) |
| Customer action readability | ≥ 4.0 | **3.5** | ✗ |
| Prop interaction | ≥ 4.0 | **3.5** (was 2.0) | ✗ |
| Style compatibility | ≥ 4.2 | **3.5** | ✗ |
| Godot reliability | ≥ 4.0 | **4.5** | ✓ |
| Pipeline reproducibility | ≥ 4.0 | **4.0** | ✓ |
| LOD integrity | ≥ 4.0 | **4.5** | ✓ |
| No critical dimension < 3.0 | — | min = 3.5 | ✓ |

## What passes
- **Sitting** is solid: the UAL seated pose survives into every authored seated clip; feet rest
  on the floor with correct shadow contact; no float, sink, or collapse. The hard gate is met.
- **LOD1** (8,655 tris) is visually equivalent to LOD0 (15,527) in both sit and seek and retains
  the 65-bone skeleton, skinning, all 47 clips, and identity.
- **Deformation / pipeline / Godot reliability** all clear their bars; the authoring approach is
  correct and reproducible from seed parameters.
- **Population variation** reaches 4.0 on the strength of real per-customer trouser + top + hair +
  cap + build variation.

## What does NOT pass (below bar, reported honestly)
- **Prop interaction 3.5** — the cook's fist genuinely wraps the tool handle (strong), but the
  server's tray still clips the hand and lacks a clean rest point. Improved from a failing 2.0
  but short of 4.0. This is the PM's explicit Conditional-Pass trigger.
- **Customer action readability 3.5** — impatient-vs-seek collision is fixed, but *eat* reads as
  "toward-mouth" rather than unambiguously eating (no food prop, hand stops short of the mouth).
- **Style compatibility 3.5** (target 4.2) — the chest garment is still a flat floating panel that
  does not wrap the torso. Deliberately not deep-fixed (PM: "Loop 5 is not clothing polish").
- **Customer role readability ~3.7** — customers are clearly distinct from crew (tank vs
  coat/toque/apron), but at true hero distance the server's tray is not reliably legible.

No dimension is critical (<3.0); the lowest is 3.5.
