# V0 Visual Correction — Current State (living handoff)

Re-confirm the repository's actual state (`git log`, on-disk assets) before trusting this.

| Field | Value |
|---|---|
| Branch | `fix/v0-visual-baseline-correction` (from frozen V0 `a9a4230`) |
| Tip | advances per commit — run `git log --oneline a9a4230..HEAD` for the live tip |
| Engine / tools | Godot 4.7.1-stable · Blender 5.2.0 LTS (both outside the repo, not committed) |
| PR | target **#6 → `prototype/v0-3d-restaurant-sandbox`**, unmerged, review-only |
| Merged? | No. PR #4 and the M0 backend branches are untouched. |
| Latest Art PM decision | **None yet — awaiting independent visual review.** |

## Complete
Reproducible Blender→GLB→Godot pipeline; **45-piece kit** (FURN/KIT/CHAR/ENV/PROP);
integrated warm, frame-filling restaurant (`Corrected.tscn`); 4 scenarios via the frozen
MockService; **3 decoupled HUD modes**; physical bottleneck choreography; 14 screenshots +
3 before/after montages + a camera-orbit recording + `performance.csv`; the correction doc set.

## Partial / limited
- **Iteration depth = 2–3 real render-review cycles per component, not the mandated 5** (§16) —
  compressed to a single session; reported honestly.
- Steel/material shading reads a bit flat; some role/state nuance leans on the readability pips
  at full overview.

## Unstarted / deferred
- **Skeletal character animation** (Loop D) — characters are static posed variants; #1 gap.
- Full 5×-per-loop iteration; a true exterior/storefront camera; the 8 animated recordings.
- The independent 3-reviewer sub-agent critique (attempted; failed on an API outage) — folded
  into a lead self-assessment in the report; **true independent review is the recommended next gate.**

## Status flags
Performance: **above target** (worst ~8.5 ms / ~120 FPS on M3 Max). Asset licensing: all
original Blender-generated (CC0-equivalent); no restricted binaries; `.blend` not committed.
Scope: all §26 non-goals absent; no backend/M1.
