# V0 — 3D Restaurant Readability Sandbox — Final Report

**Track:** V0 — 3D Restaurant Readability Sandbox (gray-box, presentation-only)
**Report date:** 2026-07-29
**Author:** V0 visual-track builder
**Status of this document:** Final report and gate recommendation (contract §29 + §36)

> **Authority (contract §9).** V0 may **recommend** only. It does not declare the visual
> direction approved, begin M1, integrate the C# `RestaurantSim.Core` (M0) simulation, or
> merge its own pull request. Those are the product owners' calls (Howard & Aaron). This
> report ends in a recommendation, not an authorization.

> **What V0 is.** A pure, seekable, gray-box visual experiment answering one question
> (§1): *can a management-view 3D restaurant be made readable — its roles, states, and
> bottlenecks legible at a glance — before any real art or simulation exists?* It owns no
> gameplay truth (visual-truth boundary, §15). All state shown is driven by a
> **Mock / Scripted / VisualOnly** timeline, never a simulation.

---

## A. Repository setup

| Item | Value |
|---|---|
| Base commit (branched from) | `06f0a7e` — `chore: establish base branch (license, gitignore, pointer)` |
| Branch | `prototype/v0-3d-restaurant-sandbox` (created from `origin/main` @ `06f0a7e`) |
| Worktree | `../Restaurant-VisualSandbox` (isolated; primary repo worktree `~/Restaurant` untouched) |
| Merge base with `origin/main` | `06f0a7e` (branch has never diverged from base for any merge) |
| Tip at authoring | `36cb53c` — later commits (this report + verification follow-ups) advance HEAD; run `git log --oneline origin/main..HEAD` for the live tip |
| M0 backend branches | **Untouched.** Nothing from V0 is merged into `main` or any backend branch. |

> This report is a **point-in-time artifact**: the commit hashes and file counts below
> were current at authoring. The living-handoff docs (`docs/art/V0-CURRENT-STATE.md`,
> `V0-NEXT-ACTION.md`) and `git log` are the source of truth for the live HEAD.

### Commit history (branch, oldest → newest)

```
06f0a7e chore: establish base branch (license, gitignore, pointer)   [base only]
e1a20d6 chore: initialize isolated V0 visual sandbox
3093f12 docs: add V0 visual prototype contract
d2aa8ac chore: establish asset quarantine and provenance
bbe325f feat: add restaurant scale and camera laboratory
80eb795 feat: build gray-box restaurant shell
d6f8c45 feat: add scripted service readability scenario
36cb53c test: capture camera, scale, readability, and performance evidence
```

### Files (committed to the public repo)

88 tracked files (at authoring). The engine build itself is **not** committed (see §C). Notable groups:

- **Contract & docs:** `docs/art/V0-PROTOTYPE-CONTRACT.md`, `docs/art/ASSET-EVALUATION.md`,
  `README.md`, `LICENSE`, `local-assets/README.md`.
- **Godot project:** `visual/RestaurantVisualSandbox/` — `project.godot`, 13 GDScripts under
  `scripts/` (see §B), diagnostic + sandbox scenes under `scenes/`, `data/shots_evidence.json`.
- **Reproduction tool:** `tools/v0/capture.sh`.
- **Evidence (intentionally committed under `reports/visual/v0/`):** 24 screenshots + 3 `.mp4`
  recordings + `performance/performance.csv` + this report.

Asset-store binaries are **quarantined out** of the repo by `.gitignore` (`*.zip *.fbx *.glb
*.gltf *.blend *.wav …`) and never committed; only text provenance in `docs/art/ASSET-EVALUATION.md`
is tracked (contract §10). See §G.

---

## B. Sub-agent / build approach

The build was executed as a single focused builder pass within the contract timebox (§33:
12–20 focused builder hours), committed in small single-concern increments (one commit per
capability: base isolation → contract → asset quarantine → scale/camera lab → restaurant
shell → scripted service → evidence capture). The GDScript codebase is deliberately small
and readable so each contract term maps to source:

| Script | Responsibility |
|---|---|
| `scripts/v0_config.gd` (autoload `V0`) | **Single source of truth** for the locked scale standard (§17), role palette (§21), state colours (§22), naming (§14). Nothing is scaled "to look right" per scene. |
| `scripts/camera_rig.gd` | The three camera candidates A/B/C + wall/roof modes helper. |
| `scripts/restaurant.gd` | Gray-box floor plan, zones, half-height dividers, wall/roof camera-relative modes. |
| `scripts/mock_service.gd` | Pure, seekable `snapshot(scenario, t)` authored timeline (FACTS only). |
| `scripts/service_view.gd` | Renders a snapshot into discs / gauges / overlays (decides HOW, not WHAT). |
| `scripts/stage.gd` | Visual treatments A (clean) / B (grounded) — lighting/tonemap only. |
| `scripts/scale_reference.gd`, `scripts/placeholder_factory.gd`, `scripts/mat_lib.gd` | Scale-reference scene, gray-box mesh factory, material library. |
| `scripts/asset_compare.gd` | Asset-assisted comparison harness (CC0 GLB vs scale reference). |
| `scripts/capture_runner.gd`, `scripts/perf_probe.gd`, `scripts/sandbox_root.gd` | Headless shot-list capture, performance probe, sandbox entry. |

---

## C. Engine setup

| Item | Value |
|---|---|
| Engine | **Godot 4.7.1-stable** (`4.7.1.stable.official.a13da4feb`) |
| Language | **GDScript only** (no C#) |
| Renderer | **Forward+** |
| Graphics API | **Metal 4.0** |
| Machine | **Apple M3 Max**, macOS 26.5.1, arm64 |
| Display | Built-in Retina / ProMotion |
| Test resolution | **1920×1080** |
| Engine binary location | `~/.local/opt/godot` — **outside the repo, not committed** |

### Reproduce the evidence

```bash
# From the repo root; override the engine path if needed:
GODOT=/path/to/Godot tools/v0/capture.sh
```

`tools/v0/capture.sh` runs three headless stages against
`visual/RestaurantVisualSandbox`: (1) an editor scan to register `class_name`s, (2) the
committed shot-list `data/shots_evidence.json` → `reports/visual/v0/screenshots/`, (3) the
performance probe → `reports/visual/v0/performance/performance.csv`. No manual steps.

---

## D. Scale findings

Scale is **locked** at **1 Godot unit = 1 metre**; the single source of truth is
`scripts/v0_config.gd` (§17). Every asset is compared *against* the scale-reference scene,
never the other way around.

| Element | Locked value |
|---|---|
| Adult height | 1.80 m |
| Interior door | 2.05 × 0.95 m |
| Table, 2-top / 4-top | 0.70 × 0.70 m / 1.10 × 0.80 m |
| Table height | 0.75 m |
| Chair seat height | 0.45 m |
| Kitchen counter | 0.92 m |
| Major appliance block | 0.90 × 0.80 m |
| Ceiling height | 3.00 m |
| Aisle — main / kitchen / pinch | 1.40 m / 1.10 m / 0.85 m |

**Finding.** The metric standard holds up under both camera projections: human, furniture,
and appliance proxies read at plausible relative sizes with no per-scene fudging. Interior
dividers are modelled **half-height (1.30 m)** so the management camera reads over them
without a wall-hiding mode engaged. The intentional **0.85 m pinch** (the restroom corridor)
is visibly the tightest passage in the plan, with the open main aisle as the obvious
alternative — the circulation-risk read is legible at management distance.

**Evidence:** `reports/visual/v0/screenshots/50-scale-reference.png`,
`reports/visual/v0/screenshots/51-scale-reference-iso.png`.

> Caveat: these are visual-testing starting points, not final architectural rules.

---

## E. Camera findings

Three candidates live in `scripts/camera_rig.gd`.

| Candidate | Type | Behaviour | Read verdict |
|---|---|---|---|
| **A — ISO** | Orthographic | Fixed high 3/4 (true iso: yaw 45°, pitch 35.264°), 90° step rotation, ortho-size zoom | Cleanest, most stable read; can feel distant/detached. |
| **B — ORBIT** | Perspective | Free orbit / pan / zoom; pitch clamp 14°–80°, distance 6–48, fov 50 | Best for close inspection angles; can disorient and needs manual re-framing. |
| **C — HYBRID** | Perspective | Perspective overview by default; `focus_on(target)` with a 0.6 s cubic tween, plus `return_to_overview` | **Best balance:** overview by default, one-tap Level-2/3 inspection, always returns to a known frame. |

**Finding.** Candidate **C (Hybrid)** is the recommended default. It keeps the whole floor
readable at rest (like A) while allowing perspective inspection dives (like B) without the
user getting lost, because the tween and `return_to_overview` guarantee a canonical frame.
A remains the strongest *pure-readability* fallback; B is an inspection tool, not a default.

**Evidence:** `01-camera-A-isometric.png`, `02-camera-B-orbit.png`,
`03-camera-C-hybrid-overview.png`, `04-camera-C-hybrid-focus-grill.png` (all under
`reports/visual/v0/screenshots/`), plus recording `rec-03-camera-orbit.mp4`.

### Walls / roof (camera-relative, `scripts/restaurant.gd`)

Four modes, roof hidden by default in the management view:

| Mode | Behaviour | Read verdict |
|---|---|---|
| **SOLID** | All walls drawn | Interior often occluded; not viable as a default. |
| **AUTO_HIDE** | Hides walls between camera and interior | Interior stays visible while walls give context; strong default candidate. |
| **CUTAWAY** | Dollhouse, roof off | Clean top-down-ish read of the whole floor. |
| **TRANSPARENT** | Near walls ~16% alpha | Keeps wall context while seeing through; good compromise. |

**Finding.** With half-height interior dividers plus AUTO_HIDE / CUTAWAY / TRANSPARENT
available, walls **do not routinely obstruct** the management view. SOLID confirms the
problem the other modes solve.

**Evidence:** `30-walls-solid.png`, `31-walls-autohide.png`, `32-walls-cutaway.png`,
`33-walls-transparent.png`, `34-roof-on.png` (all under `reports/visual/v0/screenshots/`).

---

## F. Restaurant readability (per state)

The restaurant (`scripts/restaurant.gd`) is one compact floor: **10 tables / 32 seats**,
with entrance + host stand + waiting (front-right), dining (centre-left), a compact kitchen
(back-left) with four distinct stations **Grill / Fry / Range / Garde** plus a pass line and
a dishwashing zone, restrooms (back-right) via the deliberate ~0.85 m corridor, and a
staff/storage door. State is driven by the pure `snapshot(scenario, t)` timeline
(`scripts/mock_service.gd`); the renderer only decides *how* to show it (§15).

Readability language (§21–§23): **role = colour + a second non-colour signal** (customer
tan/none, host teal/clipboard, server blue/tray, cook white/toque, busser green/bin,
manager purple/star), so identity never relies on colour alone. **State colours:**
green=calm/available, blue=active/eating, amber=waiting(soft), orange=waiting-too-long/queue,
red=alert/congested, brown=dirty, cyan=ready/needs-payment, grey=idle. Table state = tinted
tabletop + floating disc; kitchen station pressure = a vertical gauge (colour=state,
height=queue). Overlays: OFF / **MINIMAL (default)** / FULL / SELECTION.

| Scenario (peak) | Distinct visual signature | Identifiable? | Evidence |
|---|---|---|---|
| **0 — Healthy** (150 s) — the baseline | Mostly **blue** (eating) tables, **short green** kitchen gauges, **no alerts** | **Yes** | `10-scenario-healthy.png` |
| **1 — Kitchen bottleneck** (165 s) | **Tall red** grill gauge + many **orange** (waiting-for-food) tables + servers **massed idle at the pass** (food not reaching them) | **Yes — and clearly distinct from FOH** | `11-scenario-kitchen-bottleneck.png`; `rec-01-kitchen-service.mp4` |
| **2 — FOH bottleneck** (180 s) | **Calm green/idle** kitchen gauges + **yellow** (waiting to order) / **cyan** (needs payment) / **brown** (dirty) tables + an **overloaded-server workload ring** + plates piled at the pass. Kitchen visibly **not** the problem | **Yes — kitchen legibly ruled out** | `12-scenario-foh-bottleneck.png`; `rec-02-foh-service.mp4` |
| **3 — Host & seating bottleneck** (90 s) | Entrance **queue with reddening patience pips** + several **dirty empty tables not reseated** + **idle green** kitchen (spare capacity) + a customer **leaving** | **Yes** | `13-scenario-host-bottleneck.png` |

(Screenshots under `reports/visual/v0/screenshots/`; recordings under
`reports/visual/v0/recordings/`.)

**The critical read (§31 pass criterion).** The **kitchen bottleneck is visually distinct
from the front-of-house bottleneck**: scenario 1 shows a hot kitchen (tall red gauge) with
starved dining; scenario 2 shows a cool/idle kitchen with the pressure entirely in the FOH
loop (order → pay → bus). The two failure modes do not look alike.

**Table states modelled:** available, preparing, occupied, waiting-to-order, waiting-for-food,
eating, needs-payment, dirty, being-cleaned. **Kitchen states:** normal, queue, congested,
food-ready, idle, unavailable.

**Any unclear?** No state was found unreadable in the gray-box at MINIMAL overlays. The
honest limits are that (a) discrimination has been assessed by the builder only — the human
visual test (§30) is prepared but **not yet run** (Howard & Aaron's to conduct); (b) some
fine distinctions (e.g. waiting-to-order amber vs waiting-for-food orange) sit close on the
warm ramp and are the kind of thing a human test should confirm; and (c) the
**overloaded-server ring is red by design but reads subtly at full-overview distance**
(the more prominent ring in `12-...png` is an *active* server at a table) — enlarging or
pulsing the overloaded marker is a concrete refinement-pass item. Overlay evidence
(controlled off/minimal/full triptych, HUD hidden): `20-overlay-off.png`,
`21-overlay-minimal.png`, `22-overlay-full.png`.

---

## G. Asset evaluation

Full detail and provenance table: **`docs/art/ASSET-EVALUATION.md`** (verified 2026-07-29;
each archive inspected read-only from the owner's Desktop; **no binary extracted into the
repo**). Summary:

| Package | Author | License | Import / animation | Public-repo status | Recommended future use (M1+) |
|---|---|---|---|---|---|
| **Downtown City MegaKit [Standard]** | Quaternius | **CC0 1.0** (bundled `License_Standard.txt` + source page) | FBX via Godot 4.7 built-in `ufbx`; expect ×0.01 Unity scale + axis fix | **Cleared**, but **not committed** (repo hygiene: 235 MB, exterior kit) | Exterior/street **context blocks only**; scale-compat check |
| **Universal Animation Library [Standard]** | Quaternius | **CC0 1.0** (bundled `License.txt` empty; **confirmed CC0 at quaternius.com 2026-07-29**) | **Native Godot 4 GLB.** Asset-assisted test: `UAL1_Standard.glb` imported natively into Godot 4.7, measured **1.83 m** tall (scale factor **0.984** to the 1.80 m standard → essentially 1:1, no rescale), **43 animations** | **Cleared**, but **not committed** (hygiene) | **Prime candidate** for character/animation (pending a proper retarget eval) |
| **FBX-…zip** (loose props) | **Unknown** | **None found** | Not attempted | Excluded | **Do not use** (no provenance) |
| **wintersets.zip** | Unknown legacy game mod | **None** (presumed proprietary) | Not attempted | Excluded | **Do not use** |

**Finding.** Asset suitability is **documented, not assumed** (§31). The one asset-assisted
comparison used only a CC0 pack, extracted to git-ignored `local-assets/` /
`placeholders/_assetlab/`, and is documented as a *comparison*, never the sandbox's identity.
The Universal Animation Library measuring ~1:1 against the locked 1.80 m standard is a
positive signal that the metric scale lock (§D) is realistic for real character assets.

> **Reproducibility caveat.** The precise figures (1.83 m, scale factor 0.984, 43
> animations) are **builder-attested from one local run**: the CC0 source binary is
> git-ignored (license hygiene, §10), so `60-asset-assisted-animation-lib.png` and the
> capture log are the surviving artifacts. A reviewer reproduces by extracting the pack
> into `placeholders/_assetlab/` and re-running `AssetCompare.tscn`.

**Hard rule enforced (§10).** Ownership of an asset-store package is not permission to
upload its source to a public repo. **No supplied package's source is committed.** Even for
CC0, a Git-LFS-vs-external-store delivery decision is deferred to M1+.

**Evidence:** `60-asset-assisted-animation-lib.png`.

---

## H. Performance

Source: `reports/visual/v0/performance/performance.csv` — M3 Max, **vsync OFF**, 1920×1080.

| config | actors | mesh_inst | draw_calls | primitives | avg_fps | worst_fps | avg_ms | worst_ms | vram_mb |
|---|--:|--:|--:|--:|--:|--:|--:|--:|--:|
| empty_restaurant | 9 | 268 | 671 | 136,926 | 257 | 116 | 3.89 | 8.65 | 332.6 |
| healthy_service | 32 | 329 | 848 | 399,046 | 358 | 330 | 2.79 | 3.03 | 338.0 |
| peak_kitchen_full | 31 | 342 | 758 | 450,408 | 322 | **72** | 3.11 | **13.91** | 337.8 |
| peak_foh_all_diagnostics | 25 | 320 | 708 | 258,564 | 361 | 330 | 2.77 | 3.03 | 336.5 |
| max_zoom_out | 31 | 342 | 791 | 474,844 | 360 | 330 | 2.78 | 3.03 | 337.8 |

**Interpretation.** Performance **far exceeds** the §28 targets (1920×1080, 60 FPS target,
30 FPS minimum acceptable). Typical frame is **~3 ms (~330 FPS)**; the single worst frame is
**13.91 ms (72 FPS)** in `peak_kitchen_full` — a one-off hitch that still clears the 60 FPS
target and is well above the 30 FPS floor. VRAM sits at **~335 MB** across all configs; draw
calls stay **<850**. There is substantial frame-time headroom **on this gray-box** — but
read it as "no red flags yet," not "performance is solved" (final art will consume it; see
risks below).

**Risks / honesty on the numbers.**
- These are **uncapped** (vsync OFF) headroom figures. With vsync on, frame rate caps to the
  display refresh; the meaningful signal here is *frame-time headroom*, not the FPS ceiling.
- This is a **gray-box**: no final meshes, materials, animation, VFX, shadows-at-scale, or UI
  (§13). Real art and animation will consume the headroom; today's numbers are a **floor of
  confidence**, not a guarantee for the shipped look.
- **One machine only** (M3 Max). No low-end / integrated-GPU / Windows / different-resolution
  data exists. That is the single largest performance unknown.

---

## I. Scope audit (§13 non-goals — confirm each absent)

Each contract §13 non-goal was checked against the codebase. All confirmed **absent**.

| §13 non-goal | Present? |
|---|---|
| `RestaurantSim.Core` (M0) integration | Absent — no C#; GDScript-only; visual-truth boundary enforced (§15) |
| Authoritative demand / economics | Absent — all state is Mock/Scripted/VisualOnly |
| Authoritative satisfaction / reviews | Absent |
| Production customer/staff AI | Absent — actors follow an authored timeline, not AI |
| Real pathfinding / navmesh | Absent |
| Construction / inventory / suppliers / recipes | Absent |
| Menu / pricing UI | Absent |
| Scheduling / hiring | Absent |
| Saving / persistence | Absent |
| Campaign / multi-restaurant / city sim | Absent — one compact floor only |
| Marketing / progression | Absent |
| Final animation controller / audio | Absent — no animation state machine, no audio |
| Final lighting / shaders / VFX / UI | Absent — gray-box + diagnostic HUD only |
| Multiplayer / mods / Steam | Absent |

The naming rule (§14) is enforced in `v0_config.gd` (`DATA_KIND = "Mock / Scripted /
VisualOnly"`, never "SimulationResult") and by the persistent **"MOCK / SCRIPTED — not a
simulation"** HUD tag.

---

## J. Gate recommendation

```
Verdict: Fail / Conditional-Pass / Pass-with-notes / Pass
Action: Continue / Defer / Rewrite / Abandon
```

**Verdict: Pass-with-notes**
**Action: Continue**

**Meaning of "Continue" (scoped).** Continue = recommend an **Art PM review and a limited
visual refinement pass** on V0. It does **NOT** authorize M1, backend/simulation integration,
or final art. Those remain the product owners' calls (§9).

**Why Pass-with-notes and not clean Pass.** Every functional pass criterion is met in the
gray-box, but two honest limits keep it from an unqualified Pass: (1) the **human visual
test (§30) is prepared but not yet run** — readability is builder-assessed only; and (2)
performance is validated on **one machine** with no final art loaded. These are notes for the
refinement pass, not blockers.

### §31 pass criteria → evidence

| # | §31 criterion | Result | Evidence |
|--:|---|:--:|---|
| 1 | One working scale standard | **Met** | `50-scale-reference.png`, `51-scale-reference-iso.png` |
| 2 | A default camera that keeps the restaurant readable | **Met** | `03-camera-C-hybrid-overview.png`, `05-whole-restaurant.png` |
| 3 | Distinguishable roles | **Met** (color + 2nd signal; human test pending → **partial** on human confirmation) | `07-dining-closeup.png`, `06-kitchen-closeup.png` |
| 4 | Distinguishable table / customer / employee / kitchen states | **Met** (design-distinct; at-a-glance discrimination pending human test → **partial**) | `21-overlay-minimal.png`, `22-overlay-full.png` |
| 5 | Kitchen bottleneck visually distinct from FOH bottleneck | **Met** | `11-scenario-kitchen-bottleneck.png` vs `12-scenario-foh-bottleneck.png` |
| 6 | Walls/roof don't routinely obstruct | **Met** | `31-walls-autohide.png`, `32-walls-cutaway.png`, `33-walls-transparent.png` |
| 7 | A scripted service understandable without backend | **Met** | `rec-01-kitchen-service.mp4`, `rec-02-foh-service.mp4`, `13-scenario-host-bottleneck.png` |
| 8 | Performance holds on the documented machine | **Met** (M3 Max only; one-machine caveat) | `performance/performance.csv` (§H) |
| 9 | Documented (not assumed) asset suitability | **Met** | `docs/art/ASSET-EVALUATION.md`, `60-asset-assisted-animation-lib.png` |
| 10 | Restricted assets kept out of the public repo | **Met** | `.gitignore` quarantine; `git ls-files` shows no binaries; §G |
| 11 | Visual layer owns no gameplay truth | **Met** | §15 boundary in `mock_service.gd`/`service_view.gd`; "MOCK / SCRIPTED" HUD tag; §I |
| 12 | Enough evidence for the Art PM to make a concrete camera/scale/direction decision | **Met** | This report + 24 screenshots + 3 recordings + CSV (§K decision) |

Overall: **10 fully met, 2 partial** (criteria 3 and 4 pending the human visual test's
confirmation of at-a-glance role/state discrimination — the very thing §1 exists to test).
No criterion failed.

---

## K. Required Art PM decision

**The single concrete decision Howard (with Aaron) must make:**

> **Adopt the V0 defaults — Hybrid-C camera + 1 u = 1 m scale + treatment-A readability
> baseline — and authorize a limited V0 refinement pass. Do NOT begin M1.**

Recommended defaults, with the evidence each rests on:

- **Camera:** Hybrid-C as default (overview + focus dive + guaranteed return) — §E,
  `03-camera-C-hybrid-overview.png`, `04-camera-C-hybrid-focus-grill.png`.
- **Scale:** 1 Godot unit = 1 metre, per `scripts/v0_config.gd` — §D, `50-scale-reference.png`;
  corroborated by the CC0 animation asset measuring ~1:1 (§G).
- **Readability baseline:** **Visual Treatment A ("clean stylized management sim")** — brighter
  ambient (0.75), soft light, ACES, light SSAO — most readable at management distance.
  Treatment B ("grounded") is moodier and better for marketing stills but noticeably darker
  and costs readability. Evidence: `40-treatment-A-clean.png`, `41-treatment-B-grounded.png`.

Authorizing the refinement pass explicitly does **not** authorize M1, backend integration,
or final art.

### Honest limits (read before deciding)

- **Mock data only.** Every state shown is authored, not simulated. V0 proves the *visual
  language is legible*, not that the game *plays* well.
- **One machine.** All performance is M3 Max / macOS / Metal / 1920×1080. No low-end or
  cross-platform data.
- **Gray-box only.** No final meshes, materials, animation, audio, VFX, or UI (§13). Real art
  will consume the measured headroom.
- **Human visual test not yet run.** §30 test is prepared; the readability verdicts here are
  the builder's, pending Howard & Aaron's own test.

---

### Evidence index — 24 screenshots

All under `reports/visual/v0/screenshots/`.

| # | File | Shows |
|---|---|---|
| 01 | `01-camera-A-isometric.png` | Camera A (orthographic isometric) |
| 02 | `02-camera-B-orbit.png` | Camera B (perspective free orbit) |
| 03 | `03-camera-C-hybrid-overview.png` | Camera C hybrid — overview default |
| 04 | `04-camera-C-hybrid-focus-grill.png` | Camera C hybrid — focus dive on the grill |
| 05 | `05-whole-restaurant.png` | Whole restaurant, management view |
| 06 | `06-kitchen-closeup.png` | Kitchen close-up (Grill/Fry/Range/Garde + pass) |
| 07 | `07-dining-closeup.png` | Dining close-up (tables, roles) |
| 10 | `10-scenario-healthy.png` | Scenario 0 — Healthy (baseline) |
| 11 | `11-scenario-kitchen-bottleneck.png` | Scenario 1 — Kitchen bottleneck |
| 12 | `12-scenario-foh-bottleneck.png` | Scenario 2 — FOH bottleneck |
| 13 | `13-scenario-host-bottleneck.png` | Scenario 3 — Host & seating bottleneck |
| 20 | `20-overlay-off.png` | Overlays OFF |
| 21 | `21-overlay-minimal.png` | Overlays MINIMAL (default) |
| 22 | `22-overlay-full.png` | Overlays FULL (diagnostics) |
| 30 | `30-walls-solid.png` | Walls SOLID |
| 31 | `31-walls-autohide.png` | Walls AUTO_HIDE |
| 32 | `32-walls-cutaway.png` | Walls CUTAWAY (dollhouse, roof off) |
| 33 | `33-walls-transparent.png` | Walls TRANSPARENT (~16% alpha) |
| 34 | `34-roof-on.png` | Roof ON (for comparison) |
| 40 | `40-treatment-A-clean.png` | Treatment A — clean stylized |
| 41 | `41-treatment-B-grounded.png` | Treatment B — grounded/moody |
| 50 | `50-scale-reference.png` | Scale reference (perspective) |
| 51 | `51-scale-reference-iso.png` | Scale reference (isometric) |
| 60 | `60-asset-assisted-animation-lib.png` | Asset-assisted: CC0 Universal Animation Library vs scale ref |

### Evidence index — 3 recordings

All under `reports/visual/v0/recordings/`.

| # | File | Shows |
|---|---|---|
| 1 | `rec-01-kitchen-service.mp4` | Scripted kitchen-bottleneck service over time |
| 2 | `rec-02-foh-service.mp4` | Scripted FOH-bottleneck service over time |
| 3 | `rec-03-camera-orbit.mp4` | Camera orbit / hybrid behaviour |

---

*End of V0 final report. V0 recommends; it does not approve, authorize M1, integrate the
simulation, or merge its own PR (§9).*
