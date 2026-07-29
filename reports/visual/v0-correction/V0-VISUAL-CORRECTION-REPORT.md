# V0 Visual Baseline Correction — Report

**Date:** 2026-07-29/30 · **Branch:** `fix/v0-visual-baseline-correction` (from frozen V0
`a9a4230`) · **Target PR:** #5 → `prototype/v0-3d-restaurant-sandbox`, **unmerged**.

> V0 correction **recommends** only. It does not merge, authorize the human test, integrate
> the backend, begin M1, or produce final art. This report ends in a recommendation.

## A. Repository state
- Base `a9a4230` (frozen V0). Worktree `../Restaurant-VisualCorrection`. Run `git log --oneline a9a4230..HEAD` for the live tip.
- Changed only: `.gitignore`, `docs/art/`, `reports/`, `tools/`, `visual/RestaurantVisualSandbox/`. **PR #4 and the M0 branches untouched; nothing merged.**
- Commits (one concern each): authorize → pipeline+furniture → kitchen → characters → env+props → integrate → HUD+choreography → evidence → docs+report.

## B. Tools
Blender **5.2.0 LTS** (`/Applications/Blender.app/...`) · Godot **4.7.1-stable** (`~/.local/opt/godot/...`), both outside the repo. Pipeline: `tools/blender/*.py → GLB → Godot`. See `docs/art/BLENDER-PIPELINE.md`. Reproduce: `blender --background --python tools/blender/export_all.py -- --out visual/RestaurantVisualSandbox/assets/generated`.

## C. Sub-agent usage
The production was lead-driven (procedural generation is tightly coupled to render-review, which is serial on one GPU). The planned **independent 3-reviewer critique (art / readability / tech-art) FAILED on an API outage (529) and produced no output**; §J therefore carries a **lead self-assessment**, and true independent review is the recommended next gate (Action: Continue). This is disclosed rather than papered over.

## D. Iteration history — honest
**Depth was 2–3 real render→inspect→revise cycles per component, below the mandated 5 (§16).** Genuine iterations performed and kept as evidence include: furniture (gate table→full kit), kitchen silhouettes, character role/pose set, and the layout/camera/lighting integration (overview framing tuned from dist 16.5→12.8; lighting warmed; overlay triptych). Five-deep-per-loop iteration is **not** claimed and is listed as remaining work. No iteration logs were fabricated to reach five.

## E. Layout
A **rear open-kitchen** plan (~13×10 m) was built and selected: stainless line + pass across the back, dining + booths in front, host/waiting at the entrance. It **fills the frame** with front and back of house visible together — directly fixing PR #4's dead floor. *A formal 3-candidate Loop-A comparison (side-kitchen, L-shape) was not built — deferred.* Before/after: `reports/visual/v0-correction/before-after/`.

## F. Environment & kitchen kit
45 low-tri GLBs (8 FURN, 12 KIT, 9 CHAR, 8 ENV, 8 PROP), one coherent warm kit, shared palette, joined meshes → ~600 draw calls for the whole scene. Inventory + standard: `docs/art/ENVIRONMENT-KIT-STANDARD.md`. Lineups: `screenshots/40-furniture-kit.png`, `41-kitchen-kit.png`.

## G. Characters & animation
Stylized posed people; roles read by colour **+** a second signal (toque/tray/clipboard/bin/posture). Lineup `screenshots/42-character-lineup.png`. **Known defect / #1 gap:** static posed variants, **no skeletal rig or animation** — motion is not demonstrated (only a camera-orbit clip). See `docs/art/CHARACTER-STYLE-GUIDE.md`, `ANIMATION-STANDARD.md`.

## H. Lighting & art direction
Warm dining (pendant OmniLights + warm key) vs cooler kitchen task spot; ACES + SSAO + soft shadows. A distinctive warm diorama, not a generic asset demo. Remaining generic/rough: flat-ish steel shading; no true exterior shot. `docs/art/VISUAL-STYLE-GUIDE.md`.

## I. HUD & readability
Decoupled 3-mode HUD (`docs/art/HUD-READABILITY-STANDARD.md`): **Presentation** (clock + aggregate pressure dots, no scenario answer) / **Readability** (subtle pips) / **Debug** (labels + queue numbers). MOCK tag independent of the headline. Physical-first storytelling. Evidence `screenshots/30/31/32`.

## J. Scenario evidence + self-assessment
Physical tells per scenario (evidence `screenshots/11–13`, `20/21/23`, before/after):
- **Kitchen bottleneck** — cook cluster at the grill, servers empty-handed at the pass, tickets piled on the rail.
- **FOH bottleneck** — plates piled under the heat lamp, dirty tables, a calmer kitchen. **Visibly distinct** from the kitchen case (clearest in close-up).
- **Host** — guest queue at the stand, dirty empty tables, idle kitchen. **Healthy** — balanced.

**Lead self-assessment (§18 rubric, 1–5; NOT independent — see §C):**

| Dimension | Score | Dimension | Score |
|---|---|---|---|
| Restaurant fantasy | **4** | Character readability | 4 |
| Visual coherence | 4 | State readability | 3 |
| Management readability | **4** | Art identity | 4 |
| Operational storytelling | **3** | Screenshot appeal | 4 |
| Composition | 4 | Technical viability | 5 |

Average ≈ **3.9**; no dimension below 3. **Operational storytelling scores 3, not the ≥4 the §18 final-integration bar wants** — the honest weak spot: at full overview the problem reads partly via the readability pips / close-up rather than pure at-a-glance "acting", because characters are static-posed. This is exactly why the verdict is *Pass-with-notes*, not *Pass*.

## K. Performance (`performance/performance.csv`, M3 Max, vsync off, 1920×1080)
| scenario | mesh_inst | draw_calls | primitives | avg_fps | worst_fps | worst_ms | vram_mb |
|---|--:|--:|--:|--:|--:|--:|--:|
| healthy | 157 | 632 | 479,134 | 279 | 120 | 8.33 | 305.4 |
| kitchen | 158 | 601 | 462,212 | 341 | 117 | 8.56 | 305.5 |
| foh | 149 | 624 | 403,174 | 466 | 123 | 8.13 | 305.4 |
| host | 131 | 599 | 318,016 | 469 | 123 | 8.12 | 305.3 |

Worst frame ~8.5 ms (~120 FPS) — **well above the 60 FPS target / 30 FPS floor**, on a far richer scene than PR #4 and with *fewer* draw calls (joined meshes). Caveats: one high-end machine, kit-not-final-art, uncapped vsync, no skeletal animation cost yet.

## L. Scope audit (§26 non-goals — all absent)
No backend/`RestaurantSim.Core` integration, no authoritative sim/AI/navigation, no
construction/inventory/menu/pricing/hiring/progression/save/multi-restaurant/campaign,
no final sound/VFX/shaders/customization/accessibility impl/Steam. Reuses the frozen,
pure MockService snapshot (owns no gameplay truth). Confirmed by diff + grep.

## M. Gate recommendation
```
Verdict: Pass-with-notes
Action: Continue
```
**Continue** = recommend **independent visual review** of PR #5. It does **not** authorize the
five-person human test, merging, backend integration, M1, or final art.

**Why Pass-with-notes (not Pass):** the correction decisively achieves the primary goal — the
scene now clearly reads as an early restaurant-management game (see before/after) — but three
honest notes hold it short of a clean Pass: (1) operational storytelling at overview scores 3
(static poses limit "acting"); (2) no skeletal animation; (3) iteration depth was 2–3, not 5.
None are blockers for a review; all are the obvious next-round work.

## N. Required Art PM decision
> **Authorize an independent visual review of PR #5, and decide whether the next art round
> prioritizes (a) skeletal character animation, (b) deeper 5× iteration on layout/lighting/
> materials, or (c) both — while keeping PR #5 unmerged and M1/backend/final-art deferred.**
