# V0 — Current State (Living Handoff)

> **Living handoff (§34).** Single source of truth for where the V0 3D Restaurant
> Readability Sandbox stands right now. Update this file as state changes.
>
> **What V0 is:** a presentation-only gray-box experiment. It owns **no** gameplay truth,
> is **not** integrated with the C# `RestaurantSim.Core` (M0), and **recommends only.**
> V0 does not approve visual direction, authorize M1, integrate the simulation, or merge
> its own PR — those decisions belong to Howard & Aaron.

Last updated: 2026-07-29.

---

## 1. State at a glance

| Field | Value |
| --- | --- |
| Branch | `prototype/v0-3d-restaurant-sandbox` |
| Base commit | `06f0a7e` — "chore: establish base branch (license, gitignore, pointer)" (created from `origin/main`) |
| Current HEAD | advances with each commit — run `git log --oneline origin/main..HEAD` (do not trust a hash written here) |
| Engine | Godot 4.7.1-stable (`4.7.1.stable.official.a13da4feb`) |
| Renderer | Forward+, Metal 4.0 |
| Language | GDScript only (no C#) |
| Merged? | No. Nothing merged. The three M0 backend branches (PRs #1-3) are untouched. |
| PR | **Open: [#4](https://github.com/HSpector1/Restaurant/pull/4)** (unmerged, "do not merge, Art PM review"). |
| Verification | Independent 3-agent adversarial pass (boundary / evidence / definition-of-done): **non-blocking PASS**; findings addressed. |
| Latest Art PM decision | **None yet — awaiting review.** V0 recommends; it does not approve. |

**Repo isolation.** The branch was cut from `origin/main` at base-only commit `06f0a7e`.
The M0 backend branches (`foundation/m0-headless-service-lab`, `fix/m0-audit-corrections`,
`fix/m0-price-forecast-integrity`, plus the local economic-coherence branch) are present in
the repo but untouched by V0 work. No V0 change has been merged anywhere.

**Environment.** Apple M3 Max, macOS 26.5.1, arm64. Test resolution 1920x1080 on the
built-in Retina/ProMotion display. The Godot binary lives outside the repo
(`~/.local/opt/godot`) and is not committed.

**Reproduce evidence.** `tools/v0/capture.sh` (editor scan → screenshots → perf probe).

---

## 2. Completed

The full sandbox is built and captured. All items below are done and have evidence.

### Sandbox systems

- **Scale lab (§ scale lock).** 1 Godot unit = 1 metre. Source of truth is
  `scripts/v0_config.gd`. Every asset is compared against the scale-reference scene, never
  the reverse. Locked dimensions: adult 1.80 m; door 2.05 x 0.95 m; table 2-top 0.70x0.70,
  4-top 1.10x0.80; table height 0.75 m; chair seat 0.45 m; counter 0.92 m; appliance
  0.90x0.80; ceiling 3.0 m; aisles main 1.40 m / kitchen 1.10 m / intentional pinch 0.85 m.
  Evidence: `reports/visual/v0/screenshots/50-scale-reference.png`,
  `reports/visual/v0/screenshots/51-scale-reference-iso.png`.

- **Three cameras (`scripts/camera_rig.gd`).**
  - **A ISO** — orthographic, fixed high 3/4 (yaw 45, pitch 35.264 true iso), 90-deg step
    rotation, ortho-size zoom. Cleanest read; stable orientation; can feel distant.
  - **B ORBIT** — perspective free orbit/pan/zoom, pitch clamp 14..80, distance 6..48,
    fov 50. Best for inspection angles; can disorient / need adjustment.
  - **C HYBRID** — perspective overview by default; `focus_on(target)` with a 0.6s cubic
    tween and `return_to_overview`. Best balance: overview plus Level-2/3 inspection.

  Evidence: `01-camera-A-isometric.png`, `02-camera-B-orbit.png`,
  `03-camera-C-hybrid-overview.png`, `04-camera-C-hybrid-focus-grill.png`.

- **Wall/roof modes (`scripts/restaurant.gd`), camera-relative.** SOLID / AUTO_HIDE (hide
  walls between camera and interior) / CUTAWAY (dollhouse, roof off) / TRANSPARENT (near
  walls ~16% alpha). Roof hidden by default in management view; interior dividers are
  half-height (1.30 m) so the camera sees over them. Evidence: `30-walls-solid.png`,
  `31-walls-autohide.png`, `32-walls-cutaway.png`, `33-walls-transparent.png`,
  `34-roof-on.png`.

- **Gray-box restaurant (`scripts/restaurant.gd`).** One compact floor. 10 tables /
  32 seats. Zones: entrance + host stand + waiting (front-right); dining (centre-left);
  compact kitchen (back-left) with four distinct stations Grill / Fry / Range / Garde plus
  a pass line and a dishwashing zone; restrooms (back-right) reached by a deliberately
  narrow ~0.85 m corridor (the circulation-risk pinch), with the open main aisle as the
  obvious alternative; a staff/storage door. Evidence: `05-whole-restaurant.png`,
  `06-kitchen-closeup.png`, `07-dining-closeup.png`.

- **Four scripted scenarios (`scripts/mock_service.gd`, `scripts/service_view.gd`).**
  A pure, seekable Mock / Scripted / VisualOnly timeline. `snapshot(scenario, t)` returns an
  authored per-beat snapshot of FACTS; the renderer only decides HOW to show them (the
  visual-truth boundary). Peak visual signatures below; evidence:
  `10-scenario-healthy.png`, `11-scenario-kitchen-bottleneck.png`,
  `12-scenario-foh-bottleneck.png`, `13-scenario-host-bottleneck.png`.

  | # | Scenario | Length | Peak signature |
  | --- | --- | --- | --- |
  | 0 | Healthy | 150s | Mostly blue (eating) tables, short green kitchen gauges, no alerts. The baseline. |
  | 1 | Kitchen bottleneck | 165s | Tall RED grill gauge + many ORANGE (waiting-for-food) tables + servers massed idle at the pass (food not reaching them). |
  | 2 | FOH bottleneck | 180s | Calm GREEN/idle kitchen gauges + YELLOW (waiting to order) / CYAN (needs payment) / BROWN (dirty) tables + a RED overloaded-server ring + plates piled at the pass. Kitchen is visibly NOT the problem. |
  | 3 | Host & seating bottleneck | 90s | Entrance QUEUE with reddening patience pips + several DIRTY empty tables not reseated + IDLE green kitchen (spare capacity) + a customer leaving. |

- **Table & kitchen states.** Table states modelled: available, preparing, occupied,
  waiting-to-order, waiting-for-food, eating, needs-payment, dirty, being-cleaned. Kitchen
  states: normal, queue, congested, food-ready, idle, unavailable.

- **Overlays (§21-23).** OFF / MINIMAL (discs + station gauges + queue counts; default) /
  FULL (adds patience pips, workload rings, pass plates, path hint lines) / SELECTION.
  Evidence: `20-overlay-off.png`, `21-overlay-minimal.png`, `22-overlay-full.png`.

- **Readability language (§21-23).** Role = colour + a second non-colour signal so it
  never relies on colour alone: customer (tan / none), host (teal / clipboard), server
  (blue / tray), cook (white / toque), busser (green / bin), manager (purple / star).
  State colours: green=calm/available, blue=active/occupied/eating, amber=waiting(soft),
  orange=waiting-too-long/queue, red=alert/congested/overloaded, brown=dirty,
  cyan=ready/needs-payment, grey=idle. Table state = tinted tabletop + a floating disc;
  kitchen station pressure = a vertical gauge (colour = state, height = queue).

- **HUD (2D).** Scenario name, scripted clock, one-line headline, a role/state legend, and
  a persistent "MOCK / SCRIPTED — not a simulation" tag.

- **Two visual treatments (§27), same gray-box (`scripts/stage.gd`).**
  - **A "clean stylized management sim"** — brighter ambient (0.75), soft light, ACES
    tonemap, light SSAO. Most readable at management distance.
  - **B "grounded but readable"** — low ambient (0.22), stronger sun + shadows + SSAO,
    muted. Moodier / better for marketing stills but noticeably darker; costs readability.

  Evidence: `40-treatment-A-clean.png`, `41-treatment-B-grounded.png`.

### Captured evidence

- **24 screenshots** at 1920x1080 in `reports/visual/v0/screenshots/` (01–07, 10–13,
  20–22, 30–34, 40–41, 50–51, 60).
- **3 recordings** in `reports/visual/v0/recordings/`:
  `rec-01-kitchen-service.mp4`, `rec-02-foh-service.mp4`, `rec-03-camera-orbit.mp4`.
- **Performance probe** at `reports/visual/v0/performance/performance.csv` (see §5).

---

## 3. Partial / limited

These items exist but ship at a deliberately reduced scope for V0.

- **Recordings are a few short clips**, not a full guided tour. Three MP4s cover the
  kitchen-bottleneck service, the FOH-bottleneck service, and a camera orbit. They are
  short and illustrative; they are not a comprehensive walkthrough of every scenario, state,
  or overlay combination. The 24 stills carry the bulk of the evidence.

- **Treatment B is noticeably darker** and, per §27, costs readability at management
  distance. It reads better for marketing stills but is not the recommended default for
  the management read. This is a known tradeoff, not a defect — see
  `41-treatment-B-grounded.png` against `40-treatment-A-clean.png`.

- **Hybrid click-to-select is an F-cycle in V0.** Camera C's inspection focus is driven by
  a cycle key rather than a true point-and-click pick against scene geometry. The
  focus/return behaviour (`focus_on` / `return_to_overview`, 0.6s cubic tween) is fully
  working; only the *selection mechanism* is a stand-in. A production pick would ray-cast
  from the cursor. Evidence: `04-camera-C-hybrid-focus-grill.png`.

---

## 4. Unstarted / deferred

- **Human visual test (§30) — prepared, NOT run.** The materials and protocol are ready,
  but the test itself is Howard & Aaron's to conduct. No human readability results exist
  yet.

- **Production anything — out of scope by decision (§13 non-goals).** Confirmed absent and
  intentionally not built:
  - No `RestaurantSim.Core` integration.
  - No authoritative demand / economics / satisfaction.
  - No production customer / staff AI.
  - No real pathfinding / navmesh.
  - No construction / inventory / suppliers / recipes / menu / pricing UI / scheduling /
    hiring / saving.
  - No campaign / multi-restaurant / city sim / reviews / marketing / progression.
  - No final animation controller / audio / lighting / shaders / VFX / UI.
  - No multiplayer / mods / Steam.

---

## 5. Performance status

Source: `reports/visual/v0/performance/performance.csv`. M3 Max, vsync OFF, 1920x1080.

| config | actors | mesh_inst | draw_calls | primitives | avg_fps | worst_fps | avg_ms | worst_ms | vram_mb |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| empty_restaurant | 9 | 268 | 671 | 136,926 | 257 | 116 | 3.89 | 8.65 | 332.6 |
| healthy_service | 32 | 329 | 848 | 399,046 | 358 | 330 | 2.79 | 3.03 | 338.0 |
| peak_kitchen_full | 31 | 342 | 758 | 450,408 | 322 | 72 | 3.11 | 13.91 | 337.8 |
| peak_foh_all_diagnostics | 25 | 320 | 708 | 258,564 | 361 | 330 | 2.77 | 3.03 | 336.5 |
| max_zoom_out | 31 | 342 | 791 | 474,844 | 360 | 330 | 2.78 | 3.03 | 337.8 |

**Verdict.** Far exceeds the 60 FPS target. Typical frame ~3 ms (~330 FPS); worst single
frame 13.9 ms (72 FPS, a one-off hitch); ~335 MB VRAM; under 850 draw calls throughout.
These are **uncapped headroom** numbers — vsync-on would cap to display refresh.

**Targets (§28).** 1920x1080, 60 FPS target, 30 FPS minimum acceptable. All configs clear
the target and the minimum with large margin, even at worst-frame.

---

## 6. Known defects

- **Peak-kitchen one-off frame hitch.** `peak_kitchen_full` shows a single worst frame of
  13.91 ms (72 FPS). Still above the 60 FPS target; logged as a one-off, not a sustained
  regression.
- **Hybrid selection is a cycle, not a pick** (see §3). Functional for V0 evidence but not
  the intended production interaction.
- **Treatment B readability cost** (see §3). Expected per §27, recorded here so it is not
  mistaken for a bug.

No other defects observed. Values not listed here were **not measured in V0.**

---

## 7. Asset-license status

Full detail lives in `docs/art/ASSET-EVALUATION.md` (already written; not recreated here).
Summary:

| Asset | License | Status |
| --- | --- | --- |
| Downtown City MegaKit [Standard] (Quaternius) | CC0 | Cleared. Not committed (hygiene). |
| Universal Animation Library [Standard] (Quaternius) | CC0 (confirmed at quaternius.com 2026-07-29; bundled `License.txt` was empty) | Cleared, Godot-ready GLB. |
| `FBX-...zip` (loose props) | No license | Do-not-use. |
| `wintersets.zip` | Legacy game mod, presumed proprietary | Do-not-use. |

**Asset-assisted test.** `UAL1_Standard.glb` imported natively into Godot 4.7, measured
1.83 m tall (scale factor 0.984 to the 1.80 m standard → essentially 1:1, no rescale),
43 animations. Evidence: `60-asset-assisted-animation-lib.png`. Source binaries stay in
git-ignored `placeholders/_assetlab/` and `local-assets/`; nothing committed to the public
repo.

---

## 8. Scope status

- **Timebox (§33):** 12–20 focused builder hours. V0 stayed within this window.
- **Non-goals (§13):** confirmed absent (see §4). The absence is a decision, not an
  oversight.
- **Boundary held:** V0 owns no gameplay truth, is not integrated with M0, and touched none
  of the backend branches. The visual-truth boundary (authored FACTS in; render decides
  HOW) held across all four scenarios.

---

## 9. Latest Art PM decision

**None yet — awaiting review.**

V0 is complete as a gray-box readability experiment and produces a recommendation for
review. It does **not** approve visual direction, authorize M1, integrate the simulation,
or merge its own PR. Those calls are Howard & Aaron's. The prepared human visual test
(§30) is theirs to run before any direction is chosen.
