# Art Direction Hypotheses — V0 Readability Sandbox

**Track:** V0 — 3D Restaurant Readability Sandbox
**Scope:** the two visual-style treatments tested on the same gray-box (§27)
**Status:** hypothesis for the Art PM — **not** a locked visual direction

> V0 is a presentation-only gray-box experiment. It owns no gameplay truth, is not
> integrated with `RestaurantSim.Core` (M0), and cannot approve visual direction,
> authorize M1, or merge its own PR. Everything below is a **recommendation** for
> Howard & Aaron and the Art PM to weigh; nothing here is a decision. See
> `docs/art/V0-PROTOTYPE-CONTRACT.md` §9.

---

## 1. What was tested

Two lighting/tone treatments were applied to the **identical** gray-box scene
(`scripts/stage.gd`) — same geometry, same scale lock (§4), same camera, same
scripted service, same overlays. Only the render mood changed. This isolates
"treatment" from every other variable, so any difference in readability or appeal
is attributable to the treatment alone.

| | Treatment A | Treatment B |
|---|---|---|
| Label (§27) | "clean stylized management sim" | "grounded but readable" |
| Ambient | 0.75 (bright) | 0.22 (low) |
| Key light | soft light | stronger sun + shadows |
| Tonemap | ACES | ACES |
| SSAO | light | stronger |
| Palette | brighter, higher-key | muted, darker |
| Evidence | `reports/visual/v0/screenshots/40-treatment-A-clean.png` | `reports/visual/v0/screenshots/41-treatment-B-grounded.png` |

Both images show the same restaurant floor from the same angle. In `40` the floor,
walls, and role/state colours read as separated, high-contrast blocks. In `41` the
same scene sits in deeper shadow: the mood reads richer, but darker regions
(back-left kitchen, near-wall interiors) lose colour separation and the state
signals sit closer together in value.

---

## 2. Comparison

Scored on the criteria that matter for a management sim seen at management distance.
"Management distance" here means the default readable overview the game will actually
be played from — the ISO / hybrid-overview framings (§ cameras;
`reports/visual/v0/screenshots/01-camera-A-isometric.png`,
`03-camera-C-hybrid-overview.png`), not a close-up marketing crop.

| Criterion | Treatment A (clean) | Treatment B (grounded) | Edge |
|---|---|---|---|
| **Readability at management distance** | High. Brighter ambient (0.75) keeps role colours (§21) and table-state tints (§22) separated in value across the whole floor. | Lower. Low ambient (0.22) + strong shadow compress darker zones; state tints crowd together where the sun doesn't reach. | **A** |
| **Distinctiveness** | Clean, "management sim" look; risk of reading generic if under-detailed. | Moodier, more cinematic; feels more like a "place." | **B** |
| **Asset compatibility** | Both treatments run on the same gray-box; the cleared CC0 Downtown MegaKit and the 1:1 Universal Animation Library import (see `ASSET-EVALUATION.md`) are neutral to lighting choice. A's soft light is more forgiving of flat/placeholder albedo. | Same assets; stronger shadow rewards higher-detail meshes and better materials — a heavier art bar to look intentional rather than just dark. | **A** (lower asset bar) |
| **Production feasibility** | Fewer lighting variables to tune; soft light + light SSAO is cheap to author and stable across scenes. | More to balance (sun angle, shadow bias, SSAO strength, exposure) so darkness stays *readable* and not just dim. | **A** |
| **Animation / lighting burden** | Lighter. Soft, mostly-ambient light hides interpolation seams and idle-motion imperfections. | Higher. Hard shadows and contrast expose animation pops, foot-slide, and popping, and demand tighter shadow tuning per camera angle. | **A** |
| **Screenshot / marketing appeal** | Clear and legible but flatter; less dramatic as a hero still. | More atmospheric; better contrast and depth for a marketing still or trailer frame. | **B** |
| **Risk of looking generic** | Real risk: bright + clean can read as "any Unity/Godot management asset flip" if not backed by strong shape language. | Lower risk of generic; mood gives identity — but higher risk of reading as "murky" or hard to parse. | split |

Performance is **not** a differentiator: both treatments render the same gray-box and
the sandbox far exceeds target on the documented machine — typical frame ~3 ms
(~330 FPS), worst single frame 13.9 ms (72 FPS, a one-off hitch), ~335 MB VRAM,
< 850 draw calls, against a 60 FPS target / 30 FPS floor (§28;
`reports/visual/v0/performance/performance.csv`). SSAO/shadow cost was not isolated
per treatment; treatment-level GPU deltas were **not measured in V0**.

---

## 3. Finding

**A is more readable at management distance. B is moodier but darker, and the
darkness costs readability.**

The single question V0 exists to answer (§1) is whether a first-time viewer can read
where customers are, what staff are doing, and where congestion is forming, without
narration. Readability is the primary axis; mood is secondary. On the primary axis,
A wins: at 0.75 ambient the role/state colour language (§21–23) stays separated in
value across the entire floor, including the back-left kitchen and near-wall seating
that B pushes into shadow. B's atmosphere is genuinely more attractive as a still,
but it compresses exactly the value separation the readability language depends on —
most visibly in the darker kitchen zone where the vertical station gauges (§22) and
table discs need to pop.

This finding is drawn from the two-image A/B comparison
(`40-treatment-A-clean.png` vs `41-treatment-B-grounded.png`) under identical
geometry and camera. The **human visual test (§30) is prepared but was not run** —
that is Howard & Aaron's to conduct — so this is a builder-side read of the evidence,
not a validated user finding.

---

## 4. Recommendation (hypothesis, not a decision)

1. **Adopt A ("clean stylized") as the readability baseline** — the default look the
   game is designed and tuned against, and the tone under which the readability
   language (§21–23) is validated.

2. **Reserve B ("grounded") for marketing stills and non-gameplay presentation** —
   hero shots, trailer frames, key art — where a fixed, art-directed camera and
   crop can compensate for the lost floor-wide legibility, and where mood earns its
   keep.

3. **Treat this as a hypothesis for the Art PM, not a locked direction.** The right
   next step is the §30 human visual test on both treatments before anything is
   committed. A viable outcome is a *tuned middle*: A's ambient floor with a
   controlled amount of B's shadow/SSAO for depth — kept only as far as it does not
   compress the state palette. V0 recommends; it does not approve (§9).

### Open questions for the Art PM

- Does A hold up once real (non-placeholder) materials replace flat gray-box albedo,
  or does its "generic" risk grow? (Not testable in V0 — placeholder-first, §7.)
- How dark can B go before state colours stop being distinguishable in the §30 test?
  The crossover point was not measured here.
- Is there a single tuned treatment that keeps A's floor-wide readability while
  borrowing enough of B's depth to lower the "generic" risk?
- Per-treatment GPU cost of the heavier shadow/SSAO in B — not isolated in V0.

---

## 5. Evidence index

| File | Shows |
|---|---|
| `reports/visual/v0/screenshots/40-treatment-A-clean.png` | Treatment A, clean stylized (ambient 0.75) |
| `reports/visual/v0/screenshots/41-treatment-B-grounded.png` | Treatment B, grounded (ambient 0.22) |
| `reports/visual/v0/screenshots/01-camera-A-isometric.png` | ISO framing — a management-distance read |
| `reports/visual/v0/screenshots/03-camera-C-hybrid-overview.png` | Hybrid overview — the default play framing |
| `reports/visual/v0/screenshots/20-overlay-off.png` … `22-overlay-full.png` | Readability overlays that both treatments must carry |
| `reports/visual/v0/performance/performance.csv` | Perf headroom (not a treatment differentiator) |
| `docs/art/ASSET-EVALUATION.md` | Asset licensing/scale that both treatments inherit |
| `docs/art/V0-PROTOTYPE-CONTRACT.md` | The shared visual contract (§ references above) |
