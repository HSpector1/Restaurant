# Camera Evaluation — V0 3D Restaurant Readability Sandbox

**Status:** V0 recommendation only. This document does **not** approve visual direction,
authorize M1, or decide anything. It records what the three camera candidates (§19) and the
four wall/roof modes (§20) actually do in the gray-box, and recommends a default for the Art
PM (Howard & Aaron) to decide on.

**Scope note:** V0 is a presentation-only gray-box experiment. It owns no gameplay truth and
is not integrated with `RestaurantSim.Core` (M0). All observations below come from the Godot
4.7.1 build on the `prototype/v0-3d-restaurant-sandbox` branch, captured at 1920x1080 on an
Apple M3 Max, and from `scripts/camera_rig.gd` / `scripts/restaurant.gd`.

---

## 1. What is being evaluated

Three cameras share one rig (`scripts/camera_rig.gd`, enum `Mode { ISO_A, ORBIT_B, HYBRID_C }`):

| ID | Name | Projection | Default framing | Interaction model |
|----|------|-----------|-----------------|-------------------|
| **A** | ISO | Orthographic | Fixed high 3/4: yaw 45°, pitch 35.264° (true isometric) | 90° step rotation; ortho-size zoom (7–44) |
| **B** | ORBIT | Perspective (fov 50) | Free orbit around a pivot | Orbit (pitch clamp 14–80°), pan (WASD), zoom (distance 6–48) |
| **C** | HYBRID | Perspective (fov 50) | Overview by default | Overview + `focus_on(target)` (0.6 s cubic ease-out tween to pitch 28°, dist ≈ 9 m) + `return_to_overview()` |

The rig's runtime default `mode` is `ORBIT_B`; that is an implementation default for the
capture harness, not a recommendation.

**Evidence — cameras:**
- `reports/visual/v0/screenshots/01-camera-A-isometric.png`
- `reports/visual/v0/screenshots/02-camera-B-orbit.png`
- `reports/visual/v0/screenshots/03-camera-C-hybrid-overview.png`
- `reports/visual/v0/screenshots/04-camera-C-hybrid-focus-grill.png`
- Recording: `reports/visual/v0/rec-03-camera-orbit.mp4`

All three camera screenshots above show the same scene (scenario 2, Kitchen bottleneck, FULL
overlays) so the only variable is the camera, which makes the read/orientation comparison fair.

---

## 2. Candidate A — ISO (orthographic isometric)

**Framing observed** (`01-camera-A-isometric.png`): fixed high 3/4 view, orthographic, so
parallel lines stay parallel and every table reads at the same size regardless of screen
position. Zones and gauges are legible edge-to-edge with no perspective distortion.

**Strengths**
- **Cleanest read.** Orthographic projection means no foreshortening: the grill gauge in the
  back-left reads at the same scale as the front-right host stand. Best zone-level legibility.
- **Stable orientation.** Yaw is locked to 90° steps, so the operator always knows which way is
  "up." This is the classic management-sim convention and lowest cognitive load.
- **Lowest interaction burden.** Rotate in fixed quarter-turns, zoom, done. Hard to get lost.

**Weaknesses**
- **Can feel distant / detached.** No perspective means no sense of depth or "being there";
  the space reads as a diagram more than a room.
- **No arbitrary inspection angle.** You cannot tip in to look between two cooks at the pass, or
  duck under an overhang. Detail inspection (Level-2/3) is limited to what the fixed angle shows.
- **Half-height dividers still matter.** The read depends on interior dividers being 1.30 m
  (`DIVIDER_H`) so the camera sees over them; that holds here, but ISO's fixed pitch gives no
  fallback if a future taller obstacle blocks a station.

**Readability:** Highest at management distance. **Interaction burden:** Lowest.

**Wall behaviour:** Works with all four wall modes. Because ISO is a fixed high angle, the
"camera-facing" near walls are consistent shot-to-shot, so AUTO_HIDE/CUTAWAY hide a predictable
set of walls every time — the most stable wall behaviour of the three.

**Recommendation:** Strong candidate for the **default management view** if the product wants a
pure top-down-diagram feel. Its ceiling is inspection: it cannot get close on its own.

---

## 3. Candidate B — ORBIT (perspective free orbit)

**Framing observed** (`02-camera-B-orbit.png`): perspective, orbited to a lower, more raking
angle than ISO. The near dining tables read large and the far kitchen recedes — good depth cue,
but the far stations are smaller and the far exterior wall eats some screen area.

**Strengths**
- **Best inspection angles.** Free orbit (pitch 14–80°) + pan (WASD) + zoom (distance 6–48)
  reaches any angle within bounds. Ideal for looking *at* a specific problem — between the pass
  and the servers, or down the 0.85 m restroom pinch.
- **Depth and presence.** Perspective sells the room as a space, useful for marketing framing.
- **One camera covers overview-to-close.** Zoom out to ~48 m for the whole floor, in to ~6 m for
  a station.

**Weaknesses**
- **Can disorient.** Free yaw with no snap means the operator can end up facing an unexpected
  direction and lose the "which zone is which" anchor. This is the classic free-orbit cost.
- **Highest interaction burden.** To get a clean read the operator must actively frame the shot
  (orbit + pan + zoom). Left alone at a bad angle, near geometry occludes the interior.
- **Perspective unevenness.** Foreshortening means far tables/gauges read smaller than near ones,
  so at-a-glance state comparison across the floor is slightly harder than ISO.

**Readability:** High *once framed well*; variable if left at an arbitrary angle.
**Interaction burden:** Highest.

**Wall behaviour:** Works with all four modes, but because the camera can face any direction the
set of "camera-facing" walls that AUTO_HIDE/CUTAWAY remove changes continuously as you orbit.
That is correct behaviour (`set_wall_mode` recomputes per camera position) but means the visible
walls shift under the operator during a drag, which can add to the disorientation cost.

**Recommendation:** Keep as the **inspection / detail camera**, not the default. It is the best
tool for "go look at that specific thing," and the worst for "glance and know."

---

## 4. Candidate C — HYBRID (perspective overview + focus)

**Framing observed:**
- Overview (`03-camera-C-hybrid-overview.png`): a calmer, higher perspective overview than ORBIT
  — closer to ISO's read but with gentle perspective. The whole floor and all zone labels are
  legible; gauges and discs read across the space.
- Focus (`04-camera-C-hybrid-focus-grill.png`): after `focus_on(grill)`, the camera has tweened
  in on the kitchen — the four station gauges (queue 5 / KITCH.. / queue 1 / Range) and the
  massed servers at the pass fill the frame and read clearly. This is the Level-2/3 inspection
  the ISO camera cannot reach on its own.

**Strengths**
- **Best balance.** Defaults to a legible overview (like ISO's intent, with perspective depth)
  **and** offers scripted, controlled close-ups via `focus_on(target)` / `focus_next()`.
- **Guided, low-burden inspection.** The 0.6 s cubic ease-out tween (`_do_tween`) moves the
  camera *for* the operator to a known good framing (pitch 28°, dist ≈ 9 m). No manual orbiting
  to get a clean detail shot; `return_to_overview()` snaps back to the saved overview.
- **Never lost.** Because focus always returns to one canonical overview, the operator has a
  stable "home" — it avoids ORBIT's disorientation while keeping perspective's depth.

**Weaknesses**
- **Perspective in the overview.** Slight foreshortening remains vs. ISO's perfectly even read;
  far-side state is marginally smaller than near-side.
- **Focus targets must be authored.** `focus_on` needs registered targets (`register_focus_targets`);
  ad-hoc "look at *this* random spot" still wants ORBIT. In V0 the focus target set is scripted.
- **Two modes to learn.** Slightly more concept than ISO's single fixed view (overview vs. focus),
  though far less than ORBIT's full free control.

**Readability:** High in overview; **highest of all** for guided close inspection (the tween
lands a framed shot every time). **Interaction burden:** Low — one button to focus, one to return.

**Wall behaviour:** Works with all four modes. In the overview it behaves like a high perspective
camera (predictable near-wall set); during a focus tween the camera-facing wall set updates as it
moves, but because the motion is authored and short (0.6 s) the wall changes are smooth rather
than operator-driven jitter.

**Recommendation:** Best default. Combines ISO-grade glance-readability at overview with ORBIT-
grade inspection, minus ORBIT's disorientation and manual-framing burden.

---

## 5. Camera comparison table

| Criterion | A — ISO | B — ORBIT | C — HYBRID |
|---|---|---|---|
| Projection | Orthographic | Perspective (fov 50) | Perspective (fov 50) |
| Glance readability (overview) | **Best** (even, no foreshortening) | Variable (depends on angle) | High (slight perspective) |
| Close inspection (Level 2/3) | Limited (fixed angle) | **Best** (free) but manual | **Best guided** (authored focus tween) |
| Orientation stability | **Best** (90° snaps) | Weak (free yaw) | Strong (canonical overview home) |
| Interaction burden | **Lowest** | Highest | Low |
| Disorientation risk | Very low | High | Low |
| Depth / presence | Low (diagram feel) | High | High |
| Wall-mode stability | **Most stable** (fixed near-walls) | Least stable (near-walls shift on drag) | Stable overview; smooth during focus |
| Best role | Default *if* pure diagram wanted | Detail / inspection camera | **Default management view** |
| Evidence | `01-camera-A-isometric.png` | `02-camera-B-orbit.png` | `03-` / `04-camera-C-*.png` |

---

## 6. Wall and roof handling (§20)

Exterior walls are camera-relative (`restaurant.gd::set_wall_mode`, enum
`WallMode { SOLID, AUTO_HIDE, CUTAWAY, TRANSPARENT }`). A wall is "camera-facing" when it sits
between the camera and the interior (`inward.dot(cam_pos - center) < 0.0`). Interior dividers are
half-height (`DIVIDER_H = 1.30 m`) so the camera sees over them regardless of wall mode, and the
**roof is hidden by default** in the management view (`roof.visible = false`).

| Mode | Camera-facing exterior walls | Roof | Interior read | Evidence |
|---|---|---|---|---|
| **SOLID** | Shown | (off by default) | Perimeter walls fully present; near wall can occlude front zones | `30-walls-solid.png` |
| **AUTO_HIDE** | Hidden | (off by default) | Near walls drop away → clean dollhouse read of the interior | `31-walls-autohide.png` |
| **CUTAWAY** | Hidden | Forced **off** | Explicit dollhouse: near walls hidden **and** roof guaranteed off | `32-walls-cutaway.png` |
| **TRANSPARENT** | ~16% alpha (`0.16`) | (off by default) | Near walls ghosted, not gone — interior visible through them, perimeter still legible | `33-walls-transparent.png` |
| **ROOF ON** | (per current wall mode) | **On** | Exterior-only view; interior hidden. Marketing / establishing shot, not a working view | `34-roof-on.png` |

**Observed in the captures:**
- `30-walls-solid.png` — all four perimeter walls present, including the near (camera-side) wall.
  The interior still reads here because the roof is off and dividers are half-height, but the near
  wall crops the front-right entrance/waiting zone. This is the most "enclosed" look.
- `31-walls-autohide.png`, `32-walls-cutaway.png`, `33-walls-transparent.png` — all three give an
  open dollhouse read of the full interior (dining tables, kitchen stations, host stand). In these
  captures they look **nearly identical**, which is expected and worth flagging:
  - The roof is already off by default, so CUTAWAY's extra "force roof off" is a no-op here — it
    looks the same as AUTO_HIDE from this angle. CUTAWAY's value is the *guarantee* (it cannot be
    left with the roof on), not a different look in this shot.
  - TRANSPARENT's near walls are only ~16% alpha, so at this angle they read as effectively hidden
    too. The difference (a faint ghosted wall vs. a fully removed one) is subtle at overview
    distance and would show more when the camera is low/near a wall.
- `34-roof-on.png` — closed box with only the HOST door visible. Confirms roof toggles correctly;
  useful only for exterior/establishing framing, never for management play.

**Wall-mode recommendation:** Default to **AUTO_HIDE** for the working management view (clean
interior, roof off, camera-facing walls drop away as needed). Offer **CUTAWAY** as the explicit
"dollhouse, roof guaranteed off" preset for screenshots/onboarding, and **TRANSPARENT** as an
option for operators who want spatial context (keep the perimeter visible while seeing in). Keep
**SOLID** + **ROOF ON** for exterior/marketing framing only. This pairs naturally with HYBRID-C:
overview + AUTO_HIDE is the everyday read; focus-in still respects the same wall logic.

---

## 7. Recommended default (for the Art PM to decide)

**Recommended default camera: Candidate C (HYBRID) — perspective overview by default, with
`focus_on` / `return_to_overview` for inspection — paired with AUTO_HIDE walls and roof off.**

Rationale, grounded in the evidence:

1. **It wins the "glance and know" test at overview** (`03-camera-C-hybrid-overview.png`) while
   also being the only camera that delivers a *framed* close-up without manual work
   (`04-camera-C-hybrid-focus-grill.png`). ISO can glance but cannot inspect; ORBIT can inspect
   but must be manually framed and risks disorientation. HYBRID does both.
2. **Lowest disorientation for the depth it provides.** The canonical overview is a stable home
   the operator always returns to (`return_to_overview` restores the saved overview), so the
   perspective depth comes without ORBIT's "which way am I facing" cost.
3. **Low interaction burden.** The 0.6 s authored tween does the framing; the operator presses
   focus / return rather than orbiting.

**Should orbit be available too?** Yes — expose **ORBIT-B as an opt-in inspection mode** for
free-look at anything the authored focus targets don't cover. HYBRID is the default; ORBIT is the
"I want to look at that myself" escape hatch. This matches the brief's "Hybrid-C default overview
with orbit controls" framing.

**When ISO-A would be the better default instead:** if the human visual test (§30, prepared but
**not yet run** — that is Howard & Aaron's to conduct) shows that testers value perfectly even,
diagram-grade legibility over depth/presence, ISO-A becomes the stronger default. ISO is the
lowest-risk, lowest-burden option and the most wall-mode-stable; its only real cost is inspection
reach, which the product could cover by adding an ISO "zoom-to-station" preset. The evidence here
favours HYBRID, but this is a taste/read-priority call the visual test should settle.

---

## 8. Caveats and limits

- **Performance is not a differentiator between cameras.** All configs far exceed the 60 FPS
  target (typical frame ~3 ms / ~330 FPS uncapped; worst single frame 13.9 ms / 72 FPS, a one-off
  hitch; ~335 MB VRAM; <850 draw calls — `reports/visual/v0/performance/performance.csv`, §28).
  Camera choice can be made purely on readability/UX, not cost. (vsync-on would cap to display
  refresh; these are uncapped headroom numbers.)
- **The human visual test has not been run.** This recommendation is builder judgement from the
  captures and code, not tester data.
- **Subtle wall-mode differences at overview.** As noted, AUTO_HIDE / CUTAWAY / TRANSPARENT read
  very similarly at overview distance because the roof is already off and TRANSPARENT's alpha is
  low; their distinctions matter more at low/near-wall angles, which are not the default framing.
- **Everything here is VisualOnly.** No sim integration, no navmesh, no gameplay truth. V0
  recommends; Howard & Aaron decide.
