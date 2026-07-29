# V0 — Next Authorized Action (Living Handoff, §34)

Re-confirm the repository's actual visual-sandbox state before trusting this document.
This file is a living handoff and can drift; the repository (branch, commits, evidence
files) is the source of truth. What follows describes state as recorded on 2026-07-29 and
should be re-verified against `git status`, `git log`, and the on-disk evidence before it
is acted on.

## What V0 is (and is not)

V0 is a **presentation-only, gray-box readability experiment** in Godot 4.7.1-stable
(Forward+, Metal). It owns **no gameplay truth** and is **not integrated** with the C#
`RestaurantSim.Core` (M0). Its scripted service timeline is a pure, seekable
`Mock / Scripted / VisualOnly` authoring of facts — the renderer only decides *how* to
show them, never *what* is true (the visual-truth boundary, §21-23).

V0 **RECOMMENDS only.** It does not approve visual direction, authorize M1, integrate the
simulation, or merge its own PR. Those decisions belong to Howard & Aaron.

## The ONE next authorized action

The V0 pull request is **now open — PR #4** (`prototype/v0-3d-restaurant-sandbox` → `main`,
unmerged, "do not merge"). So the single next authorized action is:

**Run the lightweight human visual test (§30) with Howard & Aaron against PR #4's evidence,
then make the one Art PM decision in the report (§K).**

That is the entire authorized scope of the next step. Nothing beyond it is authorized (see
"Explicitly NOT authorized" below).

### Current branch / PR state (re-verify before acting)

| Item | Recorded state (2026-07-29) |
| --- | --- |
| Branch | `prototype/v0-3d-restaurant-sandbox` (from `origin/main` @ `06f0a7e`, base only) |
| Commits | several commits ahead of `origin/main` (run `git log --oneline origin/main..HEAD`); working tree clean |
| PR | **Open: [#4](https://github.com/HSpector1/Restaurant/pull/4)** — unmerged, "do not merge, Art PM review" |
| M0 backend branches | Untouched. Nothing merged. |
| Remote | `origin` → `github.com/HSpector1/Restaurant.git` |

The three M0 backend branches are untouched and nothing is merged; the V0 branch is fully
isolated (§13).

### Step 1 — Open the PR for Art PM review

- Push the branch and open a PR from `prototype/v0-3d-restaurant-sandbox` into the base it
  branched from (`origin/main` @ `06f0a7e`).
- The PR is a **review artifact, not a merge request.** Merge authority is Howard &
  Aaron's. Do not self-merge.
- Point reviewers at the standing evidence so review does not require a local build:
  - `docs/art/V0-PROTOTYPE-CONTRACT.md` (scope, §-numbered)
  - `docs/art/ASSET-EVALUATION.md` (asset provenance / licensing — already written)
  - `reports/visual/v0/screenshots/` (24 committed stills)
  - `reports/visual/v0/performance/performance.csv` (perf probe results)

### Step 2 — Run the lightweight human visual test (§30)

The human visual test is **prepared but NOT run.** Running it is Howard & Aaron's to
conduct; V0 does not score its own readability. The test compares the four scripted peak
scenarios and asks whether each bottleneck is legible *at management distance without the
HUD headline* — i.e. can a viewer name the problem from the floor alone.

Suggested viewing order and what each scenario should read as:

| Scenario | Peak signature to confirm is legible | Evidence still |
| --- | --- | --- |
| 0 Healthy (150s) | mostly blue (eating) tables, short green kitchen gauges, no alerts — the baseline | `reports/visual/v0/screenshots/10-scenario-healthy.png` |
| 1 Kitchen bottleneck (165s) | tall RED grill gauge + many ORANGE (waiting-for-food) tables + servers massed idle at the pass | `reports/visual/v0/screenshots/11-scenario-kitchen-bottleneck.png` |
| 2 FOH bottleneck (180s) | calm GREEN kitchen + YELLOW/CYAN/BROWN tables + a RED overloaded-server ring + plates piled at the pass; kitchen visibly NOT the problem | `reports/visual/v0/screenshots/12-scenario-foh-bottleneck.png` |
| 3 Host bottleneck (90s) | entrance QUEUE with reddening patience pips + DIRTY unreseated tables + IDLE green kitchen + a customer leaving | `reports/visual/v0/screenshots/13-scenario-host-bottleneck.png` |

Secondary A/B decisions the test can also surface a **recommendation** on (not an
approval): camera candidate (A ISO / B ORBIT / C HYBRID), wall mode (SOLID / AUTO_HIDE /
CUTAWAY / TRANSPARENT), overlay level (OFF / MINIMAL / FULL), and visual treatment
(A clean vs B grounded). Relevant stills: `01-camera-A-isometric.png`,
`02-camera-B-orbit.png`, `03-camera-C-hybrid-overview.png`,
`04-camera-C-hybrid-focus-grill.png`, `30-walls-solid.png`, `31-walls-autohide.png`,
`32-walls-cutaway.png`, `33-walls-transparent.png`, `20-overlay-off.png`,
`21-overlay-minimal.png`, `22-overlay-full.png`, `40-treatment-A-clean.png`,
`41-treatment-B-grounded.png` (all under `reports/visual/v0/screenshots/`).

## How to reproduce the evidence

Regenerate all committed screenshots and the performance CSV with one command. The Godot
binary lives outside the repo (`~/.local/opt/godot`) and is not committed; override the
path with `GODOT=...` if it differs.

```
tools/v0/capture.sh
# or, with an explicit engine path:
GODOT=/path/to/Godot tools/v0/capture.sh
```

The script runs an editor class-name scan, renders the committed shot list to
`reports/visual/v0/screenshots/`, then runs the performance probe into
`reports/visual/v0/performance/performance.csv` — no manual steps.

## How to open it interactively

To explore live (drive cameras, switch scenarios, toggle overlays and wall modes):

```
Godot --path visual/RestaurantVisualSandbox
```

Substitute the actual Godot 4.7.1-stable binary path if `Godot` is not on `PATH` (the same
binary `capture.sh` uses, e.g. `~/.local/opt/godot/Godot.app/Contents/MacOS/Godot`).

## Grounding facts for the reviewer (verified in V0)

- **Scale lock:** 1 Godot unit = 1 metre; source of truth `scripts/v0_config.gd`. Every
  asset is compared against the scale-reference scene, never the reverse
  (`50-scale-reference.png`, `51-scale-reference-iso.png`).
- **Restaurant:** one compact floor, 10 tables / 32 seats, four distinct kitchen stations
  (Grill/Fry/Range/Garde) + pass line + dishwashing, and a deliberate ~0.85 m
  restroom-corridor pinch (the circulation-risk case) with the open main aisle as the
  obvious alternative (`05-whole-restaurant.png`, `06-kitchen-closeup.png`,
  `07-dining-closeup.png`).
- **Readability language (§21-23):** role = colour + a second non-colour signal (e.g.
  cook = white + toque, busser = green + bin) so it never relies on colour alone.
- **Performance (§28):** far exceeds the 60 FPS target. On M3 Max, vsync OFF, 1920x1080,
  typical frame ~3 ms (~330 FPS); worst single frame 13.9 ms (72 FPS, a one-off hitch);
  ~335 MB VRAM; <850 draw calls. These are uncapped headroom numbers; vsync-on would cap
  to display refresh. Full table: `reports/visual/v0/performance/performance.csv`.
- **Asset-assisted check:** the CC0 Universal Animation Library GLB imported natively into
  Godot 4.7 measured 1.83 m tall (scale factor 0.984 to the 1.80 m standard — essentially
  1:1, no rescale), 43 animations (`60-asset-assisted-animation-lib.png`). Source
  binaries stay in git-ignored placeholders; nothing asset-binary is committed to the
  public repo. Details in `docs/art/ASSET-EVALUATION.md`.
- **Timebox (§33):** 12-20 focused builder hours.

Any value not listed above or in the contract is **not measured in V0.**

## Explicitly NOT authorized

The following are out of scope and must **not** begin as a result of this handoff:

- **M1** — do not authorize or begin.
- **Simulation integration** — no wiring to `RestaurantSim.Core` (M0); the visual-truth
  boundary stays intact.
- **Final art** — no final animation controller, audio, lighting, shaders, VFX, or UI;
  V0 stays gray-box (§13).
- **Self-approval / self-merge** — V0 recommends; Howard & Aaron approve the visual
  direction and merge the PR.
- Anything else on the §13 non-goals list (production AI, real pathfinding/navmesh,
  economics/demand/satisfaction, construction/inventory/menus, campaign/progression,
  multiplayer/mods/Steam).

If phases-1-4-equivalent V0 work reads as complete, say so and stop. Do not begin the next
phase until the repo owners explicitly authorize it.
