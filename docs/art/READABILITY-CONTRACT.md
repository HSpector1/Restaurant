# V0 — Readability Contract (§21–§23)

**Track:** V0 — 3D Restaurant Readability Sandbox · **Status:** LOCKED for this experiment
**Branch:** `prototype/v0-3d-restaurant-sandbox` · **Baseline:** `origin/main` (`06f0a7e`)
**Companion:** `docs/art/V0-PROTOTYPE-CONTRACT.md` (the overall visual contract) ·
`docs/art/ASSET-EVALUATION.md` (asset licensing / suitability)

This document defines the **readability language** V0 uses to answer its one question
(V0-PROTOTYPE-CONTRACT §1): can a first-time viewer look at one small 3D restaurant
during an active service and quickly understand where customers are, what employees are
doing, where congestion is forming, and which part of the restaurant needs attention —
without narration?

Authority note: V0 **recommends** a readability language; it does not approve visual
direction, authorize M1, or integrate the C# `RestaurantSim.Core`. Those are the product
owners' calls (Howard & Aaron). Everything below is presentation-only vocabulary driven
by a Mock / Scripted / VisualOnly timeline; none of it owns gameplay truth (visual-truth
boundary, V0-PROTOTYPE-CONTRACT §6).

Authoritative source of the colours, roles, and states named here:
`visual/RestaurantVisualSandbox/scripts/v0_config.gd` (autoload `V0`). Nothing is
inlined "to look right"; every scene reads from that singleton.

---

## §21 Roles — colour **plus** a second signal

The core rule: **role is never carried by colour alone.** Each role has a base tint
**and** a second, non-colour signal (a prop, headwear, silhouette height, or marker), so
the role stays distinguishable if colour is lost, dimmed, or confused. This is the
sandbox's accessibility posture (see [Accessibility](#accessibility-posture) below).

| Role | Colour (`v0_config.gd`) | Second signal | Silhouette height |
|---|---|---|---|
| Customer | tan `#d9c7a3` | *none* (plain body — the absence of a prop is itself the tell) | 1.78 m |
| Host | teal `#2ec4b6` | podium / clipboard | 1.82 m |
| Server | blue `#3a86ff` | tray | 1.80 m |
| Cook | white `#f4f4f4` | toque (chef's hat) | 1.80 m |
| Busser | green `#52b788` | bin | 1.79 m |
| Manager | purple `#9b5de5` | clipboard **and** a star marker | 1.83 m |

Notes:
- The HUD legend renders the role prop in text (`"Host (clipboard)"`, `"Server (tray)"`,
  `"Cook (toque)"`, `"Busser (bin)"`) so a viewer can learn the second signal without a
  tutorial (`service_view.gd::_build_legend`).
- Manager is the only role carrying two secondary signals (prop + star); it does not
  appear in the four scripted scenarios but is defined for completeness.
- Heights are within the locked human range 1.75–1.85 m (V0-PROTOTYPE-CONTRACT §4); the
  spread is a deliberate, minor silhouette cue, not a scale violation.

---

## §22 States — the state → colour language

State colour is a **single vocabulary shared across tables, kitchen stations, customer
patience, and staff workload**, so a viewer learns it once and re-reads it everywhere.
The ramp is designed so *calm reads cool/green* and *pressure reads warm/red* at a
glance.

### State palette (base)

| Token (`v0_config.gd`) | Colour | Hex | Meaning |
|---|---|---|---|
| `C_CALM` | green | `#52b788` | available / normal / healthy |
| `C_ACTIVE` | blue | `#3a86ff` | occupied / working / eating / in-progress |
| `C_WAIT_SOFT` | amber | `#ffd166` | waiting, still patient (soft) |
| `C_WAIT_HARD` | orange | `#f77f00` | waiting too long / growing queue |
| `C_ALERT` | red | `#e63946` | unhappy / congested / overloaded / alert |
| `C_DIRTY` | brown | `#8d6b4b` | needs cleaning |
| `C_READY` | cyan | `#00b4d8` | food ready / needs payment |
| `C_IDLE` | grey | `#9aa0a6` | idle / spare capacity / unavailable |

### Table state → colour

Nine modelled lifecycle states (`enum TableState`). Each maps into the shared palette;
several states intentionally **share** a colour where they share a meaning (e.g. seated
and eating both read as blue "active"; being-cleaned reads green because the table is
almost back in service).

| Table state | Colour token | Reads as |
|---|---|---|
| Available | `C_CALM` green | open / ready to seat |
| Preparing | `C_IDLE` grey | not yet in service |
| Seated (occupied) | `C_ACTIVE` blue | active |
| Waiting to order | `C_WAIT_SOFT` amber | soft wait |
| Waiting for food | `C_WAIT_HARD` orange | hard wait |
| Eating | `C_ACTIVE` blue | active |
| Needs payment | `C_READY` cyan | ready to close out |
| Dirty | `C_DIRTY` brown | needs bussing |
| Being cleaned | `C_CALM` green | almost available |

### Kitchen station state → colour

Six modelled station states (`enum StationState`).

| Station state | Colour token | Reads as |
|---|---|---|
| Normal | `C_CALM` green | keeping pace |
| Queue | `C_WAIT_SOFT` amber | orders backing up |
| Congested | `C_ALERT` red | overwhelmed |
| Food ready | `C_READY` cyan | plates up, awaiting pickup |
| Idle | `C_IDLE` grey | spare capacity |
| Unavailable | `#4a4e54` dark grey | station off |

### Customer patience ramp

Patience is a continuous value in `[0,1]` (1 = fresh, 0 = out of patience) mapped through
`V0.patience_color(p)`: green → amber for `p > 0.5`, amber → red for `p ≤ 0.5`. It reuses
the same three anchor colours (`C_CALM`, `C_WAIT_SOFT`, `C_ALERT`) so a reddening pip
means the same thing as a reddening station bar.

---

## §23 Three-level visual hierarchy

The language is layered so the viewer can read at three altitudes without switching
tools. The **same state colour** appears at every level; only the *carrier* changes.

### Level 1 — Whole restaurant (management view)

The default read. From the fixed high 3/4 view (Camera A ISO, or Camera C HYBRID
overview) the roof is hidden and interior dividers are half-height (1.30 m) so the camera
sees the whole floor at once (V0-PROTOTYPE-CONTRACT; `restaurant.gd`). At this altitude
the viewer scans **fields of colour**: a wash of blue tables = healthy; a cluster of
orange = a food problem; a tall red kitchen gauge = a station in trouble. No single
marker needs to be legible; the *distribution* is the signal.

- Evidence: `reports/visual/v0/screenshots/05-whole-restaurant.png`,
  `10-scenario-healthy.png`.

### Level 2 — Operational area (zone)

Reading one zone — the kitchen, the dining floor, the entrance/host stand. Carriers:
the **vertical station gauges** at each of the four kitchen stations (Grill / Fry / Range
/ Garde), the **queue-count labels** above them, the **entrance queue** of waiting
parties, and the **pass line** of ready plates. This is the altitude at which "is the
kitchen the problem, or the floor?" is answered.

- Evidence: `reports/visual/v0/screenshots/06-kitchen-closeup.png`,
  `07-dining-closeup.png`.

### Level 3 — Individual (inspection)

Reading one table, one cook, one waiting party. Carriers: the **floating status disc**
over each table, per-customer **patience pips**, per-staff **workload rings**, individual
**pass plates**, and **path-hint lines** from a server to the table it is serving.
Reached via Camera C's `focus_on(target)` (0.6 s cubic tween) or Camera B free orbit,
and surfaced by turning overlays up to FULL or using SELECTION.

- Evidence: `reports/visual/v0/screenshots/04-camera-C-hybrid-focus-grill.png`,
  `22-overlay-full.png`.

---

## How each state is shown (carriers)

| Carrier | What it shows | Level | Source |
|---|---|---|---|
| **Tinted tabletop + floating disc** | table state | 1 (disc reads from management view) / 3 (tabletop) | `service_view.gd::_apply_tables` |
| **Vertical station gauge** | kitchen station: colour = state, **height = queue depth** | 1 (colour) / 2 (height) | `service_view.gd::_apply_stations` |
| **Queue-count label** | integer order queue at a station (`"queue N"`, hidden at 0) | 2 | `service_view.gd::_apply_stations` |
| **Patience pips** | one floating pip per customer, coloured by the patience ramp; reddens as patience drops | 3 | `service_view.gd::_set_pip` |
| **Workload rings** | torus under a staff member: red = overloaded, blue = active, grey = idle | 3 | `service_view.gd::_set_ring` |
| **Pass plates** | ready plates queued at the pass; the pile shifts orange → red as it ages / backs up | 2–3 | `service_view.gd::_apply_pass` |
| **Path-hint lines** | thin translucent line from a server to its target table | 3 | `service_view.gd::_path_line` |
| **HUD (2D)** | scenario name, scripted clock, one-line headline, role/state legend, and a persistent `MOCK / SCRIPTED — not a simulation` tag | all | `service_view.gd::_build_hud` |

Table detail: an available table also greys its physical top (`#6b7078`) so an empty
table is unmistakable from the management view even before the disc is read.

---

## Overlay modes

Overlays trade **legibility of individual markers** against **clutter**. Four modes cycle
(`enum Overlay { OFF, MINIMAL, FULL, SELECTION }`, `service_view.gd`). The HUD always
shows the active mode (`overlays: <MODE>`).

| Mode | What is drawn | Purpose |
|---|---|---|
| **OFF** | no overlays — bare gray-box + actors | see the space itself; art/lighting review |
| **MINIMAL** *(default)* | table discs + station gauges + queue counts | the everyday management read; least clutter that still answers "where's the problem?" |
| **FULL** | MINIMAL **plus** patience pips, workload rings, pass plates, path-hint lines | inspection — every individual signal on; densest |
| **SELECTION** | MINIMAL, with the selected table's disc lightened (+0.35) to single it out | focus on one table without the FULL clutter |

**MINIMAL is the default and the clutter-reducing mode**: it carries the baseline
signal (discs + gauges + counts) and nothing else, which is enough to distinguish all
four scenarios at Level 1. **FULL is for inspection**, when a reviewer wants per-customer
and per-staff detail and accepts the added density. OFF removes the language entirely for
looking at the space; SELECTION isolates one table.

- Evidence: `reports/visual/v0/screenshots/20-overlay-off.png`,
  `21-overlay-minimal.png`, `22-overlay-full.png`. (The 21/22 pair captures the same
  kitchen-bottleneck scene at MINIMAL vs FULL, so the added pips/rings/plates/paths are
  the visible difference.)

---

## Kitchen vs front-of-house: the bottleneck contrast is distinguishable

The load-bearing test of the language (V0-PROTOTYPE-CONTRACT §8 pass criteria) is that a
**kitchen bottleneck is visually distinct from a front-of-house bottleneck**. The
scripted service (`mock_service.gd`) authors four peak-time scenarios with deliberately
different signatures. Because `snapshot(scenario, t)` is a pure, seekable function, each
peak beat is reproducible.

| Scenario | Peak | Kitchen reads as | Floor reads as | The tell |
|---|---|---|---|---|
| 0 Healthy | 150 s | short **green** gauges | mostly **blue** (eating) tables, no alerts | the baseline; no warm colour dominates |
| 1 Kitchen bottleneck | 165 s | **tall red** grill gauge (`CONGESTED`, queue 5) | many **orange** waiting-for-food tables; servers massed idle at the pass | pressure is **in the kitchen**; food isn't reaching the floor |
| 2 FOH bottleneck | 180 s | calm **green / grey idle** gauges | **cyan** needs-payment + **amber** waiting-to-order + **brown** dirty tables; a **red** overloaded-server ring; plates piled at the pass | kitchen is visibly **NOT** the problem |
| 3 Host bottleneck | 90 s | **idle grey** gauges (spare capacity) | entrance **queue** with reddening patience pips; several **dirty** tables unreseated; a customer leaving | seating/host is the choke; kitchen has slack |

The contrast between scenario 1 and scenario 2 is the crux: in **1** the warm colour and
the tall gauge are concentrated at the grill while the floor waits (orange); in **2** the
kitchen is cool/green/idle while the warm colour (cyan/amber/brown) and the red overload
ring are all on the floor. The two failure modes therefore have **opposite colour
centres of mass** at Level 1, before any individual marker is read.

- Evidence (cited per instruction): `reports/visual/v0/screenshots/11-scenario-kitchen-bottleneck.png`,
  `reports/visual/v0/screenshots/12-scenario-foh-bottleneck.png`,
  `reports/visual/v0/screenshots/13-scenario-host-bottleneck.png`. Baseline:
  `10-scenario-healthy.png`. Recordings: `reports/visual/v0/recordings/rec-01-kitchen-service.mp4`,
  `rec-02-foh-service.mp4`.

Verification status: the **human visual test** that would confirm a *first-time* viewer
reads these distinctions unaided is prepared but **not run** — that is Howard & Aaron's to
conduct (V0-PROTOTYPE-CONTRACT §8; human test §30). V0 asserts the language is *designed*
to make the contrast distinguishable and provides the evidence; it does not assert the
viewer test passed.

---

## Accessibility posture

- **Two signals, never colour alone.** Every role carries a prop / headwear / marker in
  addition to its tint (§21); every state signal also has a non-colour carrier — table
  discs *and* tabletop greying, station gauges whose **height** encodes queue depth
  independently of colour, numeric queue-count labels, ring shape/position, and a text
  legend in the HUD. A viewer with reduced colour discrimination still has a second
  channel at every level.
- **Full accessibility work is deferred** (V0-PROTOTYPE-CONTRACT §7 non-goals; §13). V0
  does not ship a final UI, a colour-blind palette mode, contrast tuning, scalable text,
  or any formal a11y conformance pass. The two-signal rule is the posture; a complete
  accessibility treatment is out of scope for this presentation-only experiment and is
  left for a later milestone.

Treatment caveat: state colours were tuned against the "clean stylized" treatment
(brighter ambient 0.75, ACES). The "grounded" treatment (low ambient 0.22, muted) is
noticeably darker and **costs readability**; if it is ever chosen, the state palette will
need re-checking against it (`reports/visual/v0/screenshots/40-treatment-A-clean.png`,
`41-treatment-B-grounded.png`).

---

## What this contract does not decide

Per the non-goals (V0-PROTOTYPE-CONTRACT §7 / §13), the readability language here is a
**recommendation** expressed in a gray-box. It does not define the final animation
controller, VFX, shaders, UI, or icon art; it does not integrate `RestaurantSim.Core` or
consume authoritative state; and it does not approve any of the above. A gap in this
contract is **reported, not filled**.
