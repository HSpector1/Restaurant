# M0 Gate — Builder's Recommendation

**Author:** Builder / Technical Lead. **Date:** 2026-07-28. The Builder recommends; **the owners decide.**
The Builder is NOT authorized to declare the project ready for M1.

## Repository summary
- **Branch:** `foundation/m0-headless-service-lab`, delivered as a pull request into `main`.
- **Solution:** `Restaurant.sln` — `RestaurantSim.Core` (pure sim), `.Cli`, `.Harness`, and three test projects.
- **Major architecture decisions:** authoritative engine-agnostic core; renderer owns no truth; integer-only
  numerics (cents / basis points / milli / fixed-point), no float in authoritative state; named seeded RNG
  streams; FNV-1a state checksum; forecasts as immutable snapshots. See `docs/architecture/ADR-00{1..4}`.

## M0 implementation
- **Exists:** demand/arrivals, weighted dish choice, seating/queue, a per-minute service tick, kitchen
  station queues with per-cook concurrency, front-of-house capacity effects, quality/mistakes/comps,
  holding loss, satisfaction (food/wait/service/value with salient-moment weighting), integer economy,
  a pre-service forecast, a post-service causal autopsy, revise-and-run-again, deterministic seeds, a
  strategy/distribution harness, and state checksums. A CLI plays the full loop.
- **Intentionally omitted (M0 non-goals):** graphics, engine, pathfinding/spatial movement, inventory/
  suppliers/spoilage, recipe editor, reviews/critics as world systems, hiring/firing, managers/delegation,
  competitors, city, campaign, tutorials, localization, multiplayer, mods, save system, assets, audio.
- **How to run:** see `README.md` (`dotnet test`; `dotnet run --project src/RestaurantSim.Cli`;
  `dotnet run -c Release --project src/RestaurantSim.Harness -- --seeds 200 --out reports`).

## Evidence
- **Tests:** 74 passing (Core 36, Determinism 30, Scenario 8) — invariants, determinism, golden checksums,
  balance properties.
- **Determinism:** same seed + commands ⇒ identical checksum across the sampled matrix (`reports/determinism/
  checksums.md`); enforced by tests including a reflection scan (no float/double/decimal in authoritative
  fields) and a source scan (no wall-clock, no `System.Random`). Example: `Focused Value` / `lunch-rush` /
  seed 700042 ⇒ checksum `F07AA46F729A0A8F` (golden-locked).
- **Distribution (200 seeds/cell, `reports/balance/distribution.md`):** winners are **lunch → Focused Value**,
  **enthusiast → Premium Craft**, **social → contested**; **2 of 3 distinct winners → no single dominant
  strategy**; every deliberately-poor strategy posts a negative median and is legibly diagnosed.
- **Forecast vs actual:** `reports/m0/example-forecast-vs-actual.txt` (Balanced Competent / social-dinner)
  shows the immutable forecast, a sampled service log, and the causal autopsy side by side.
- **Playtest status:** plan, script, and consent are ready (`docs/playtests/`); **human sessions are NOT yet
  run — they are the owners' to gather, and the Builder will not fabricate them.**

## Findings
- **Promising:** the causal autopsy is genuinely legible (it names the binding constraint, e.g. "Kitchen
  bottleneck at the Grill station: 91% utilized, peak queue 46"); menu/price/staffing/capacity choices
  produce clearly different, context-dependent outcomes; the loop invites "change one thing and re-run."
- **Weak / honest limitation:** in a single service with no repeat visits, **throughput dominates profit and
  quality has limited economic teeth** (only via comped failures). This is expected for M0 and is the key
  signal for M1: repeat visits + reputation are what make identity/quality pay off over time. See
  `docs/design/M0-BALANCE-HYPOTHESES.md` and DECISION-LOG D-012.
- **Dominance:** none. No strategy wins every market; premium/biggest-menu/max-capacity/highest-price/
  cheapest-labor are each *not* always best (enforced as tests).
- **Fun vs understandable:** the Builder can only attest that the loop is **understandable, legible, and
  non-degenerate**, and that it *invites* revision. Whether it is **fun** is a human judgment that requires
  the owner-run playtests. That half of the gate is deliberately left open.

## Scope audit
**Clean.** No item from the M0 hard non-goals list was built. Asset packages remain quarantined and
uncommitted. No presentation/engine code exists. No unauthorized system was added.

## Gate recommendation
- **Verdict: Conditional-Pass.** The *technical* M0 is proven — deterministic, reconciling, in-scope, with a
  legible causal loop and no dominant strategy. It is "Conditional" only because the fun/comprehension/replay
  half depends on human playtests that the Builder cannot run or fake, not because of any defect.
- **Action: Defer** the Continue / Rewrite / Abandon decision to the owners, pending (a) an independent
  reviewer's verification and (b) the five-tester human playtest. **Do not begin M1.**

## Required owner decision
Run the independent review and the five uncoached human playtests (comprehension, voluntary replay, and
**fun/affect** per the test script), then decide the M0 verdict and whether to authorize M1. Record it in
`docs/DECISION-LOG.md` and `docs/CURRENT-STATE.md`.
