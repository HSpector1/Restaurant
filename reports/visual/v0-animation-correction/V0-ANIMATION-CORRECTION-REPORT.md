# V0 Animation-Led Visual Correction — Loops 1–3 Checkpoint Report

> **CHECKPOINT, NOT A SHIPPED PHASE.** 3 of a minimum 10 loops complete; target 12 **not**
> complete. Human testing **not** authorized. **Do not merge.** Backend / M1 **not** authorized.
> Manual deformation refinement still required.
>
> ```
> Verdict: Incomplete checkpoint
> Action:  Continue animation phase
> ```

## A. Repository
- Base `2ef1bb1` (reviewed PR #6 head). Branch `fix/v0-animation-led-visual-correction`,
  worktree `../Restaurant-AnimationCorrection`. Target: **DRAFT** PR → `fix/v0-visual-baseline-correction`.
- Commits: `iter 01 base` → `iter 02 locomotion` → `iter 03 task language + integration` (one per loop).
- PR #6, PR #4, and the M0 branches are untouched; nothing merged.

## B. Tools
Blender **5.2.0 LTS** (`/Applications/Blender.app/…`) · Godot **4.7.1-stable** (`~/.local/opt/godot/…`).
Pipeline: `tools/blender/build_rig.py` → rigged GLB (`export_skins`, `export_animations`,
`export_animation_mode=ACTIONS`) → Godot Skeleton3D + AnimationPlayer. Reproduce:
`blender --background --python tools/blender/build_rig.py -- --out visual/RestaurantVisualSandbox/assets/generated --clips Idle,Walk,WalkStop,Carry,Cook,Sit,Wipe`.

## C. What was proven (the review's Blocker resolved)
The PR #6 review's **Blocker** was `skins=0, animations=0` — no skeleton. **Resolved:**
`CHAR_Base_Average.glb` has `skins=1`, **19 joints**, `JOINTS_0 + WEIGHTS_0`, **7 clips**
(Idle/Walk/WalkStop/Carry/Cook/Sit/Wipe). Godot imports `Skeleton3D(19)` + `AnimationPlayer`;
**characters visibly deform** on playback (not rigid). 35 rigged actors animate simultaneously
in the restaurant.

## D. Loops completed (genuinely archived — see `iteration-01..03/`)
| Loop | Result | Self-scored weak point |
|---|---|---|
| 1 base | 19-bone skeleton, subsurf-smoothed skin, 3 body profiles, Idle | Deformation **3** (shoulder crease) |
| 2 locomotion | Walk + WalkStop, path-follow + facing + grounding at mgmt camera | mild foot slide; no blend |
| 3 task language | Carry/Cook/Sit/Wipe; animated actors in healthy + kitchen | Operational-storytelling **3**, Sit hip crease |

Each iteration folder has HYPOTHESIS/CRITIQUE/SCORES/DECISION + screenshots + (loops 2-3) recordings.
**No iteration evidence was reconstructed after the fact; no folders are empty.**

## E. Character base
Continuous cylinder body + Subdivision-Surface (applied pre-skin) + `ARMATURE_AUTO` weights;
19 bones (pelvis/spine/chest/neck/head, clavicle/upperarm/lowerarm/hand ×2, upperleg/lowerleg/foot ×2).
3 body profiles (slim/average/broad). **~11,800 tris/char** (subsurf-1) — needs a LOD/decimated variant.

## F. Animation library (7 clips)
Idle, Walk, WalkStop, Carry, Cook, Sit, Wipe — procedural keyframed, looped where appropriate.
Known: no AnimationTree blending yet (hard-switch); props child-offset, not bone-attached.

## G. Scenario results (motion)
Healthy and kitchen-bottleneck are **populated with animated actors** and recorded
(`recordings/loop03-*.mp4`). They differ by animated staffing (cook cluster at the congested
grill, walker count). **Honest:** reading the *specific* bottleneck at the default overview
through behaviour alone is **not yet proven** — that is the loop 7–10 choreography work; FOH and
host motion tells are not yet staged.

## H. Performance (honest; fixes the review's E1)
`performance/animated-performance.csv` — measured via `RenderingServer` (not `1/process_delta`):
**35 skeletons / 35 AnimationPlayers, 118 mesh instances, 475 draw calls, 541k primitives,
~291 MB VRAM, CPU render ~0.25 ms.** The `viewport_get_measured_render_time_gpu` returned **0.00**
in the offscreen capture context (a measurement-context limitation) — a true GPU-ms number needs
an interactive windowed session / GPU timer query. Draw-call & VRAM cost is low; the ~541k
primitives (11.8k-tri chars ×35) is the main increase → **LOD is the perf task**.

## I. Deformation ceiling (procedural vs manual — the core honesty)
| Joint / case | Current defect | Solvable procedurally? | Needs manual work |
|---|---|---|---|
| Shoulder → torso | creases/pinches | partial | **manual weight paint + corrective shape** |
| Hips under Sit | compression crease | no | **manual hip weights + Sit corrective** |
| Wrists / prop grip | approximate, no fingers | partial (mitten) | **manual for clean grip + BoneAttachment3D** |
| Elbows / knees | segment volume loss | partial (more loops) | corrective shapes for ≥4 |
**Estimated manual Blender hours to reach rubric Deformation ≥4:** ~**8–14 h** (shoulders ~3,
hips/sit ~3, wrists/hands ~2, correctives ~2–4) + ~2 h LOD. **Recommended next-session workflow:**
open the generated base in Blender, weight-paint shoulders/hips/wrists, add shoulder + sit
corrective shape keys, build a decimated LOD1 (~2–3k tris), then re-export and re-run loops 4+.

## J. Regression & isolation
PR #6 preserved; backend/`main`/M0 untouched; no M1; no production navigation (scripted paths
only); no authoritative gameplay (reuses the pure Mock snapshot); no restricted assets
(all original procedural). Confirmed by diff.

## K. Gate
```
Verdict: Incomplete checkpoint
Action:  Continue animation phase
```
Not Pass / Pass-with-notes. The authorized 12-loop phase is **not** shipped. This checkpoint
proves the rig pipeline and delivers 3 genuine loops; loops 4–12 (blending, bone-props, manual
deformation, LOD, FOH/host motion choreography, at-overview storytelling, full passes) remain.

## L. Required Art PM decision
> **Approve the ~8–14 h manual Blender deformation pass (shoulders/hips/wrists + correctives +
> LOD) as the start of Loop 4, before continuing loops 4–12** — since clean deformation is the
> gate on everything downstream and cannot be reached by procedural auto-weights alone. Keep the
> DRAFT PR open/unmerged; human test still deferred.
