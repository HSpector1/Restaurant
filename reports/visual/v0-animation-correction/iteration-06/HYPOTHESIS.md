# Loop 6 — Host & Busser Operational Language — HYPOTHESIS

**Loop purpose (PM framing):** from the DEFAULT MANAGEMENT OVERVIEW camera — scenario title, explanatory
sentence, and debug labels all hidden — a viewer can tell whether the entrance + table-turn process is
functioning normally or failing, **primarily through host / guest / busser / table behaviour, not a HUD.**
Still scripted visual choreography. No production AI / pathfinding / seating logic / authoritative table
availability.

## Hypotheses under test
1. **Host character** on the accepted hybrid foundation reads as a host (not server-minus-apron /
   customer-behind-podium / untouched-Quaternius / colour-only) via ≥2 identity cues.
2. **Busser character** reads as responsible for table turnover via ≥2 identity cues.
3. **Host animation language** (podium idle / check-list / greet / gesture-to-dining / lead / return /
   address-queue / apologetic / overloaded / spare) — each distinguishable from generic idle.
4. **Busser animation language** (carry tub / approach / collect / place-in-tub / wipe / reset / carry-away /
   wait / hurried / idle) — physically distinct.
5. **Physical table-state language** — Available / Occupied / Dirty / Being-cleaned / Reset conveyed by
   physical cues (dishes, chairs, busser+tub, settings) that survive greyscale and read at overview.
6. **Choreography** — healthy vs overloaded entrance + table-turn sequences that read at overview.
7. **Props** — clipboard, bus tub, cloth, dirty/clean table sets attach credibly (hands contact, no float).
8. **Regression** — no damage to accepted Loop 5 work (server tray, cook tool, customer sit/eat/seek, LOD1,
   healthy-service).

## Method
Blender 5.2 headless authors host/busser derivative GLBs (`build_hybrid.py`: garment identity + authored
clips via sample-base-pose→hold-all-bones→overlay-delta, and `author_pinned_walk` bakes for two-handed
carry). Godot 4.7 renders: `host_turnover.gd` (integrated healthy/overload scene + presentation/readability
HUD), `table_states.gd` (state lineup + greyscale), review-scene reel/family/bodyline modes, `mini_perf`
extended to the Loop-6 cast. Four independent reviews (character-art / animation-readability /
gameplay-readability / technical-art) judge the result. Raw UAL stays git-ignored; only derivatives commit.
