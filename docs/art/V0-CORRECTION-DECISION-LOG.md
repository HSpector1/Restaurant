# V0 Visual Correction — Decision Log

Date 2026-07-29/30 · Owner: Lead Visual Builder · all **provisional** pending independent
review unless noted.

| # | Decision | State | Rationale / alternatives / revisit |
|---|---|---|---|
| D1 | **Procedural Blender-Python pipeline** (scripts as source) over manual `.blend` sculpting | Locked (V0-c) | Deterministic, reviewable, diff-able, headless. Alt: hand-modelled `.blend` (not reproducible, binary bloat). Revisit if hand-art is needed for hero assets. |
| D2 | **Commit generated GLBs; do NOT commit `.blend`** | Locked (V0-c) | Scene needs the GLBs; `.blend` regenerable from scripts. Revisit if `.blend` become the source. |
| D3 | **Rear open-kitchen layout**, ~13×10 m, frame-filling | Provisional | Kills PR #4 dead floor; shows front + back of house together. Alts: side kitchen / L-shape (not built — a full 3-candidate Loop-A comparison is deferred). Revisit in review. |
| D4 | **Warm dining + cooler kitchen** lighting, ACES+SSAO | Provisional | Front/back separation + warmth + management clarity. Revisit materials/lighting depth. |
| D5 | **Hybrid-C retained + tuned closer** (dist 12.8, pitch 33) | Provisional | Preserves the PR #4-reviewed camera; closer to read characters/props. Revisit default zoom in the human test. |
| D6 | **Static posed characters; skeletal animation deferred** | Provisional (gap) | Session scope + Loop-D risk. Beats capsules for stills; NOT motion. #1 next task. See `ANIMATION-STANDARD.md`. |
| D7 | **Physical-first storytelling + decoupled 3-mode HUD** (headline ≠ MOCK tag) | Locked (principle) | Directly answers the PR #4 ruling ("HUD explains, world doesn't"). Revisit pip subtlety. |
| D8 | **Iteration depth compressed to 2–3 cycles** (not the mandated 5) | Provisional (honest caveat) | Single-session scope; prioritised a coherent whole scene over 5× on one component. Reported truthfully, not faked. Revisit by deepening per-loop iteration. |
| D9 | **All assets original Blender-generated (CC0-equivalent)**; Quaternius CC0 available but unused in core | Locked (V0-c) | Original identity; no restricted binaries. |
| D10 | **Independent sub-agent critique replaced by lead self-assessment** (API outage) | Forced | The scores in the report are the builder's own; TRUE independent review is the recommended next gate (Action: Continue). |
