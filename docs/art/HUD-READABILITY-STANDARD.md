# HUD & Readability Standard

The core correction to PR #4: the HUD must **stop explaining the scenario by default**, and
the physical scene must carry the story. Implemented in `corrected_view.gd`.

## Three modes (decoupled)
- **Presentation (default):** clock + an **aggregate 5-dot pressure meter** derived from the
  snapshot. **No scenario name, no debug labels, no giant gauges.** The player reads the
  problem from the world (props, actors, tickets, piled plates, queues).
- **Readability overlay:** adds **subtle** floating state pips over problem tables and busy
  stations (small emissive spheres) + small queue counts. A backup for the physical read, not
  a replacement.
- **Debug:** adds world-space labels — scenario title, per-station queue numbers, mode name.
  Developer-only.

## Decoupling the MOCK tag from the headline
The `MOCK / SCRIPTED` disclosure lives in a **corner**, always available, and is **independent**
of the scenario headline (the PR #4 review flagged that hiding the headline also hid the tag —
fixed by making them separate HUD elements).

## Physical-first storytelling (the point)
State is shown by **objects and behaviour** first: place settings vs plated food vs dirty
plates + bill folders on tables; cooks massed at the congested grill; servers empty-handed at
the pass (kitchen tell) vs plates piling under the heat lamp (FOH tell); a guest queue at the
host stand (host tell). Colour/pips are secondary.

## Known limit
At full overview the fine per-table state still benefits from the readability pips; the
physical tells read most clearly in the close-up / paused view. Evidence:
`reports/visual/v0-correction/screenshots/30-hud-presentation.png`, `31-hud-readability.png`,
`32-hud-debug.png`.
