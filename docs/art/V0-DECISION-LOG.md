# V0 — Decision Log (§34)

**Track:** V0 — 3D Restaurant Readability Sandbox
**Branch:** `prototype/v0-3d-restaurant-sandbox` (from `origin/main` `06f0a7e`, base only; nothing merged)
**Scope of this log:** the material decisions taken while building the V0 readability
sandbox. V0 is a presentation-only gray-box experiment. It owns no gameplay truth, is
not integrated with the C# `RestaurantSim.Core` (M0), and **recommends only** — it does
not approve the visual direction, authorize M1, integrate the simulation, or merge its
own PR. Those calls belong to the product owners (Howard & Aaron). See the V0 Prototype
Contract (`docs/art/V0-PROTOTYPE-CONTRACT.md`) for the governing rules.

## How to read this log

- **Status** is either **LOCKED** (fixed for the duration of the V0 experiment; changing
  it would invalidate V0's evidence and would be a new decision) or **PROVISIONAL** (a
  working choice V0 makes to gather evidence; explicitly open for the owners to overturn).
- **Owner** is who holds the decision. Where a row is marked *Owners*, it means the
  decision or its confirmation is reserved to Howard & Aaron; V0 records a recommendation
  only.
- **Revisit condition** states the concrete trigger that should reopen the row.
- All decisions below are dated **2026-07-29**.

---

## Decision table

| # | Date | Decision | Status | Owner | Revisit condition |
|---|---|---|---|---|---|
| D1 | 2026-07-29 | **Engine = Godot 4.7.1-stable**, Forward+ renderer, GDScript only, for V0. | **LOCKED** (V0) | V0 builder | If the owners select a different engine for M1, or if a Godot 4.7.x defect blocks capture. |
| D2 | 2026-07-29 | **Scale = 1 Godot unit = 1 metre**, metric throughout; `scripts/v0_config.gd` is the single source of truth. | **LOCKED** (V0) | V0 builder | Only by owner decision on final metric conventions for M1; not to be relaxed inside V0. |
| D3 | 2026-07-29 | **Procedural GDScript gray-box** (primitives + flat colour) rather than hand-authored scene files. | **PROVISIONAL** | V0 builder | When a real art/asset pipeline begins (M1); or if procedural layout blocks a needed readability test. |
| D4 | 2026-07-29 | **Pure, seekable Mock snapshot design** honouring the visual-truth boundary: `snapshot(scenario, t)` returns authored facts; the renderer only chooses how to show them. | **LOCKED principle** (permanent) | V0 builder / owners (principle) | Never relaxed. The boundary carries forward to M1; only the *mechanism* (scripted vs. real sim) changes. |
| D5 | 2026-07-29 | **Default overlay = MINIMAL** (discs + station gauges + queue counts). | **PROVISIONAL** | Owners (via human visual test) | After the §30 human visual test; if MINIMAL under- or over-informs first-time viewers. |
| D6 | 2026-07-29 | **Treatment A ("clean stylized") = readability baseline**; Treatment B ("grounded") offered as the moodier alternative. | **PROVISIONAL** | Owners (art direction) | After the human visual test; when a final art-direction decision is made. |
| D7 | 2026-07-29 | **Asset licensing:** two CC0 Quaternius packs cleared for local evaluation; the two unlicensed packs rejected (do-not-use). | **LOCKED** | V0 builder / owners | Only if the owner establishes provenance/rights for a rejected pack, or a cleared pack's license changes. |
| D8 | 2026-07-29 | **Roof off by default + camera-relative wall AUTO_HIDE** in the management view; interior dividers half-height (1.30 m). | **PROVISIONAL** | V0 builder | After the human visual test; if AUTO_HIDE flickers/obstructs, prefer CUTAWAY or TRANSPARENT. |
| D9 | 2026-07-29 | **Human visual test deferred to the owners** — prepared (§30) but not run by V0. | **LOCKED** (authority) | Owners (Howard & Aaron) | N/A — this is a standing authority boundary, not a revisitable technical choice. |

---

## Decision detail

Each entry records rationale, the alternatives considered, and the consequences of the
choice, so the reasoning is recoverable later.

### D1 — Engine = Godot 4.7.1-stable (LOCKED for V0)

- **Decision.** Build V0 in Godot `4.7.1.stable.official.a13da4feb`, Forward+ renderer
  (Metal 4.0 on Apple Silicon), GDScript only. The binary lives outside the repo
  (`~/.local/opt/godot`) and is not committed.
- **Rationale.** The assignment fixes the engine (§7). Forward+ is Godot's high-fidelity
  path and runs natively on the M3 Max test machine. GDScript keeps the sandbox
  engine-independent from the C# `RestaurantSim.Core`, which is the whole point of the
  visual-truth boundary (§15).
- **Alternatives.** A C#/.NET Godot setup (rejected: would blur the sim/render boundary
  and add a build dependency V0 does not need); the Mobile/Compatibility renderers
  (rejected: no fidelity benefit here, and Forward+ already clears the perf target by a
  wide margin — see performance below); a different engine entirely (out of scope for
  V0; an owner decision for M1).
- **Consequences.** V0's evidence is Godot-specific. Renderer feature availability
  (SSAO, ACES tonemap) is what shipped with 4.7.1. Because the binary is not committed,
  reproduction requires the same Godot version locally; `tools/v0/capture.sh` documents
  the flow.
- **Evidence.** All screenshots under `reports/visual/v0/screenshots/`; capture flow in
  `tools/v0/capture.sh`.

### D2 — Scale = 1u = 1 metre (LOCKED for V0)

- **Decision.** One Godot unit equals one metre, metric everywhere. The authoritative
  dimensions live in `scripts/v0_config.gd` and are consumed by every scene. Every
  asset is compared *against* the scale-reference scene, never the reverse.
- **Rationale.** A single, explicit metric standard is a precondition for judging
  readability at "management distance" and for testing whether imported assets are the
  right size. Locking it prevents per-scene "scaled to look right" drift, which would
  make cross-scene comparison meaningless.
- **Alternatives.** Per-scene arbitrary units (rejected: destroys comparability);
  imperial units (rejected: the reference dimensions are metric — adult 1.80 m, door
  2.05 × 0.95 m, table height 0.75 m, counter 0.92 m, ceiling 3.0 m, aisles 1.40 / 1.10
  / 0.85 m).
- **Consequences.** The asset-assisted animation test validated cleanly against this
  lock: `UAL1_Standard.glb` measured 1.83 m against the 1.80 m standard (scale factor
  0.984 — essentially 1:1, no rescale needed). These starting dimensions are for
  visual testing, not final architecture; final metric conventions for M1 are an owner
  decision.
- **Evidence.** `reports/visual/v0/screenshots/50-scale-reference.png`,
  `51-scale-reference-iso.png`, `60-asset-assisted-animation-lib.png`.

### D3 — Procedural GDScript gray-box over hand-authored scenes (PROVISIONAL)

- **Decision.** Generate the restaurant, actors, and diagnostic overlays procedurally in
  GDScript (`scripts/restaurant.gd`, etc.) using primitives and flat colours, rather
  than hand-authoring `.tscn` scene files or importing an environment pack.
- **Rationale.** The placeholder-first policy (§11) requires proving scale → camera →
  layout → readability → performance *before* any art pack. Procedural layout makes the
  gray-box cheap to iterate, keeps dimensions bound to the scale config, and keeps the
  sandbox asset-agnostic within the 12–20 hour timebox (§33).
- **Alternatives.** Hand-authored scenes (rejected for V0: slower to iterate, more prone
  to silent scale drift, and premature before layout is settled); importing the CC0
  environment pack up front (rejected: violates placeholder-first; the packs are
  evaluated *against* the sandbox, they do not define it).
- **Consequences.** V0 looks deliberately gray-box; it is not a visual-fidelity artifact.
  When a real art pipeline begins at M1, the procedural approach is expected to give way
  to authored/imported assets. Provisional precisely because that hand-off is coming.
- **Evidence.** `reports/visual/v0/screenshots/05-whole-restaurant.png`,
  `06-kitchen-closeup.png`, `07-dining-closeup.png`.

### D4 — Pure, seekable Mock snapshot design honouring the visual-truth boundary (LOCKED principle)

- **Decision.** The scripted service is a **pure, seekable** timeline: `snapshot(scenario, t)`
  (in `scripts/mock_service.gd` / `scripts/service_view.gd`) returns an authored per-beat
  snapshot of *facts*, and the renderer decides only *how* to show them. The output is
  named `Mock` / `Scripted` / `VisualOnly` and carries a persistent
  "MOCK / SCRIPTED — not a simulation" HUD tag; nothing is named `SimulationResult`.
- **Rationale.** This is the visual-truth boundary (§15) made concrete. The renderer may
  choose interpolation, icon placement, camera framing, cosmetic timing — but it may
  never decide whether a customer was served, money earned, a station truly overloaded,
  or a table available. Making the timeline pure and seekable lets any moment be captured
  deterministically and forces the boundary to be honoured in code, not just documented.
- **Alternatives.** An ad-hoc stateful animation driver (rejected: not seekable, and it
  tempts the renderer to invent facts); a mini real simulation (rejected outright — V0
  owns no gameplay truth and does not integrate `RestaurantSim.Core`).
- **Consequences.** Deterministic, reproducible captures for all four scenarios. The
  boundary carries forward permanently: at M1 the *mechanism* changes (real sim
  snapshots replace the scripted ones) but the contract — renderer reads facts, never
  authors them — does not. This is why the row is LOCKED as a principle.
- **Scenarios (peak signatures).** Healthy (150 s) — mostly blue eating tables, short
  green kitchen gauges, no alerts; Kitchen bottleneck (165 s) — tall red grill gauge,
  many orange waiting-for-food tables, servers massed idle at the pass; FOH bottleneck
  (180 s) — calm green kitchen but yellow/cyan/brown tables and a red overloaded-server
  ring (kitchen visibly not the problem); Host bottleneck (90 s) — reddening entrance
  queue, dirty un-reseated tables, idle green kitchen, a customer leaving.
- **Evidence.** `reports/visual/v0/screenshots/10-scenario-healthy.png`,
  `11-scenario-kitchen-bottleneck.png`, `12-scenario-foh-bottleneck.png`,
  `13-scenario-host-bottleneck.png`; recordings `rec-01-kitchen-service.mp4`,
  `rec-02-foh-service.mp4`.

### D5 — Default overlay = MINIMAL (PROVISIONAL)

- **Decision.** Ship MINIMAL as the default overlay level: table-state discs, kitchen
  station gauges, and queue counts. OFF, FULL (adds patience pips, workload rings, pass
  plates, path-hint lines), and SELECTION are also implemented and switchable.
- **Rationale.** MINIMAL is the hypothesised sweet spot: enough non-diegetic help for a
  first-time viewer to locate congestion without burying the scene in HUD clutter. It
  pairs the always-on second signals (discs, gauges) with the readability colour
  language (§21–23).
- **Alternatives.** OFF by default (rejected as a default: relies too heavily on the
  viewer reading raw geometry/colour); FULL by default (rejected as a default: risks
  over-cluttering and masking whether the *scene itself* is readable — the actual V0
  question).
- **Consequences.** The default is a working hypothesis, not a verdict. Whether MINIMAL
  is the right resting state is exactly what the human visual test (§30) should decide;
  hence PROVISIONAL, owned by the owners via that test.
- **Evidence.** `reports/visual/v0/screenshots/20-overlay-off.png`,
  `21-overlay-minimal.png`, `22-overlay-full.png`.

### D6 — Treatment A as readability baseline (PROVISIONAL)

- **Decision.** Use Treatment A ("clean stylized management sim" — brighter ambient
  0.75, soft light, ACES tonemap, light SSAO) as the readability baseline. Treatment B
  ("grounded but readable" — low ambient 0.22, stronger sun + shadows + SSAO, muted) is
  provided as the alternative. Both render the same gray-box (`scripts/stage.gd`).
- **Rationale.** A is the most readable at management distance, which is the priority for
  the V0 question. B is moodier and likely better for marketing stills but is noticeably
  darker and costs readability — a real trade-off the owners should see side by side
  rather than have V0 pre-decide.
- **Alternatives.** Adopt B as the baseline (rejected for V0's readability purpose,
  though noted as the stronger marketing look); ship only one treatment (rejected: the
  owners need the comparison to make an art-direction call).
- **Consequences.** V0 recommends A for readability but explicitly defers the final
  art-direction choice. PROVISIONAL, owned by the owners.
- **Evidence.** `reports/visual/v0/screenshots/40-treatment-A-clean.png`,
  `41-treatment-B-grounded.png`.

### D7 — CC0 Quaternius packs cleared; other two packs rejected (LOCKED)

- **Decision.** Clear the two Quaternius CC0 packs for **local evaluation only**
  (Downtown City MegaKit [Standard]; Universal Animation Library [Standard]); reject the
  two unlicensed packs as do-not-use (`FBX-…zip` loose props — no license; `wintersets.zip`
  — legacy game mod, presumed proprietary). No source binary is committed to the public
  repo.
- **Rationale.** License hygiene (§10). CC0 was confirmed twice for the cleared packs
  (bundled license file and the live source page — the UAL bundled `License.txt` was
  empty, so CC0 was verified at quaternius.com on 2026-07-29). "Unclear or missing
  license is rejected by default." Ownership of a pack is not permission to upload it to
  a public repo, so even cleared packs stay out of git (large-binary hygiene).
- **Alternatives.** Commit cleared packs into the repo (rejected: hygiene / size, not
  needed for a gray-box); use the loose FBX props because they are the most
  restaurant-relevant (rejected: no provenance); use `wintersets` (rejected: presumed
  proprietary).
- **Consequences.** The asset-assisted animation test used UAL from a git-ignored local
  extract only. Source binaries live in `placeholders/_assetlab/` and `local-assets/`
  (both git-ignored). The rejections stand unless the owner establishes rights.
- **Evidence.** `docs/art/ASSET-EVALUATION.md` (full provenance table);
  `reports/visual/v0/screenshots/60-asset-assisted-animation-lib.png`.

### D8 — Roof-off + camera-relative wall AUTO_HIDE (PROVISIONAL)

- **Decision.** In the management view, hide the roof by default and use camera-relative
  wall **AUTO_HIDE** (hide the walls between the camera and the interior). Interior
  dividers are modelled half-height (1.30 m) so the camera reads over them. SOLID,
  CUTAWAY (dollhouse, roof off), and TRANSPARENT (near walls ~16% alpha) are also
  implemented (`scripts/restaurant.gd`).
- **Rationale.** The pass criterion (§31) requires walls/roof that do not routinely
  obstruct. Roof-off plus AUTO_HIDE keeps the interior legible from the default camera
  while preserving enough structure to read zones, versus a fully open dollhouse.
- **Alternatives.** SOLID walls (rejected as default: obstructs the interior — the whole
  problem); CUTAWAY/TRANSPARENT as default (viable fallbacks, kept available; AUTO_HIDE
  chosen first as the least visually disruptive of the interior read).
- **Consequences.** AUTO_HIDE depends on camera position; if it flickers or obstructs at
  certain angles during the human visual test, CUTAWAY or TRANSPARENT are the ready
  fallbacks. PROVISIONAL pending that test.
- **Evidence.** `reports/visual/v0/screenshots/30-walls-solid.png`,
  `31-walls-autohide.png`, `32-walls-cutaway.png`, `33-walls-transparent.png`,
  `34-roof-on.png`.

### D9 — Human visual test deferred to owners (LOCKED authority boundary)

- **Decision.** V0 prepares the §30 human visual test but does **not** run it. Conducting
  it — and drawing the readability verdict from it — is reserved to Howard & Aaron.
- **Rationale.** V0's authority is to recommend, not to approve the visual direction,
  authorize M1, integrate the simulation, or merge its own PR (§9 of the contract). The
  human readability judgement is precisely the decision V0 must not make for the owners.
- **Alternatives.** Have the V0 builder self-assess readability and declare a pass
  (rejected: exceeds V0's authority and would not be an independent first-time-viewer
  test — the very thing the test measures).
- **Consequences.** V0 delivers the sandbox, the captured evidence, and a recommendation
  in `reports/visual/v0/V0-REPORT.md`; the pass/fail readability call awaits the owners'
  test. This is a standing authority boundary, not a revisitable technical choice.

---

## Supporting evidence: performance (context for D1)

Measured on the M3 Max, vsync OFF, 1920×1080 (`reports/visual/v0/performance/performance.csv`).
Recorded here because it is why the engine/renderer lock (D1) carried no performance
cost. Targets (§28): 60 FPS target, 30 FPS minimum acceptable.

| Config | Actors | Draw calls | Avg FPS | Worst FPS | Avg frame (ms) | Worst frame (ms) | VRAM (MB) |
|---|---|---|---|---|---|---|---|
| empty_restaurant | 9 | 671 | 257 | 116 | 3.89 | 8.65 | 332.6 |
| healthy_service | 32 | 848 | 358 | 330 | 2.79 | 3.03 | 338.0 |
| peak_kitchen_full | 31 | 758 | 322 | 72 | 3.11 | 13.91 | 337.8 |
| peak_foh_all_diagnostics | 25 | 708 | 361 | 330 | 2.77 | 3.03 | 336.5 |
| max_zoom_out | 31 | 791 | 360 | 330 | 2.78 | 3.03 | 337.8 |

**Verdict.** Far exceeds the 60 FPS target; typical frame ~3 ms (~330 FPS); worst single
frame 13.9 ms (72 FPS — a one-off hitch); ~335 MB VRAM; under 850 draw calls. These are
uncapped headroom numbers; vsync-on would cap to display refresh.

---

## Cameras (context, not a locked default)

Three camera candidates are implemented (`scripts/camera_rig.gd`); V0 does **not** lock a
default camera as a numbered decision — the choice is part of what the owners' test should
settle. Recorded for completeness:

- **A — ISO** (orthographic, true iso yaw 45 / pitch 35.264, 90° step rotation): cleanest
  read, stable orientation, can feel distant. `01-camera-A-isometric.png`.
- **B — ORBIT** (perspective free orbit/pan/zoom, pitch 14–80, distance 6–48, fov 50):
  best for inspection angles, can disorient. `02-camera-B-orbit.png`.
- **C — HYBRID** (perspective overview + `focus_on(target)` 0.6 s cubic tween +
  `return_to_overview`): best balance of overview and Level-2/3 inspection.
  `03-camera-C-hybrid-overview.png`, `04-camera-C-hybrid-focus-grill.png`.

---

## Standing constraints (not decisions — boundaries these decisions respect)

- V0 owns no gameplay truth and is not integrated with `RestaurantSim.Core` (M0).
- Non-goals (§13) are deliberately absent and were not built.
- Nothing is merged; the three M0 backend branches are untouched.
- V0 recommends; the owners approve.
