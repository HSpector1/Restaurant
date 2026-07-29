# V0 Visual Baseline Correction — Contract

**Track:** V0 Visual Baseline Correction (Blender + Godot art pass)
**Branch:** `fix/v0-visual-baseline-correction` (from frozen V0 `a9a4230`)
**Target PR:** #6 → `prototype/v0-3d-restaurant-sandbox` (not `main`) · **unmerged, review-only**
(the assignment predicted #5; that number was taken by an M0 backend PR)

## The ruling this answers

The V0 technical scaffold passed (isolation, project structure, cameras, scale, scenario
scripting, mock/sim separation, evidence capture, readability instrumentation). The
**player-facing visual baseline failed**: it read as a debug diagram — primitive furniture,
capsule people, floating labels, oversized gauges, dead floor, HUD explaining the answer.

**This correction replaces the presentation while preserving the scaffold.** It does **not**
start M1, integrate `RestaurantSim.Core`, or make final production art.

## The question (§1)

> Can an early but coherent 3D restaurant scene look and move enough like a real game that a
> viewer becomes interested, understands operational problems primarily through **physical
> behavior**, and can imagine the finished product without excusing it as a debug prototype?

## Visual direction (§2)

A **stylized, warm, handcrafted restaurant diorama**: softened chunky silhouettes, restrained
detail, warm dining / cooler kitchen light, expressive activity, strong management-distance
clarity. Not hyperrealism, not a generic asset-pack look, not a copy of any commercial game.

## Pipeline (§5–§7)

```
tools/blender/*.py  (procedural source of truth)
  → Blender 5.2 headless  → deterministic GLB  (visual/…/assets/generated/)
  → Godot 4.7.1 scene assembly + warm lighting + visual-only scripted snapshot
```
1 Blender metre = 1 Godot unit = 1 real metre. Transforms applied; intentional origins
(furniture at floor, doors at hinge, characters between feet); GLB interchange; naming
prefixes `ENV_ FURN_ KIT_ PROP_ CHAR_ MAT_ COL_ SOCKET_`. **`.blend` files are not
committed** (regenerable from the scripts); the **generated GLBs are committed** (the scene
needs them; they are our original assets).

## HUD policy (§13) — the core correction

Decouple the scenario **headline** from the **MOCK tag**. Three modes:
- **Presentation** (default): minimal HUD, time/pause, small pressure summary, selection info.
  **No scenario answer, no debug labels, no giant gauges.**
- **Readability overlay:** subtle table-state / station-pressure / workload / queue cues.
- **Debug:** full labels, scenario title, mock timeline, queue numbers.
The `MOCK / SCRIPTED` disclosure may sit in a corner during testing, independent of the headline.

## Bottlenecks must read physically (§14)

Kitchen vs FOH vs host must differ through **behavior and accumulation** (tickets piling,
plates under heat lamps, servers empty-handed at the pass, dirty tables stacking, entrance
queue) — **before** any overlay, not via a tall red bar or a headline.

## Non-goals (§26) — deliberately absent

No backend integration / authoritative sim / production AI / navigation / construction /
inventory / suppliers / menu / pricing / hiring / progression / save / multi-restaurant /
campaign / reviews / marketing / final sound / music / VFX / shaders / customization /
accessibility impl / Steam / final optimization / complete production asset library.

## Iteration & gate

Every major visual component runs **≥5 genuine iterations** (render → score → revise →
re-render) against the §18 rubric; independent adversarial reviewers (art / readability /
tech-art) critique each batch. Gate verdict lives in
`reports/visual/v0-correction/V0-VISUAL-CORRECTION-REPORT.md` using the exact
`Verdict / Action` block. **Continue** = recommend independent visual review; it does NOT
authorize human testing, merging, backend integration, M1, or final art.

## Stop rule (§31)

Stop after the correction, iteration loops, evidence, the focused PR, and the report. Do not
merge, run the 5-person human test, integrate the backend, begin M1, or begin final art.
