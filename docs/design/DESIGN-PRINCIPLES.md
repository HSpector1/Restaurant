# Design Principles

Purpose: distill the master plan's design philosophy (its pillars, anti-pillars, and six-test standard for every mechanic) into a working principles document, and show concretely how the built M0 "Headless Service Lab" embodies each — with references to real code.

**Status:** Working principles for the project, derived from `docs/archive/2026-07-28/restaurant-empire-successor-master-plan-v1.md` §2. The "how M0 embodies this" notes describe code that exists and is tested; forward pillars are flagged where M0 deliberately does not implement them (they are on the non-goals list).

---

## The pillars

The master plan §2 states eight design pillars. M0's authorized scope covers the first two fully, touches the third partially, and defers the rest. They are all listed so the principle is complete; each says honestly what M0 does and does not do.

### Pillar 1 — The menu is the strategy
A menu determines what customers consider, which segments the restaurant attracts, kitchen-station demand, prep/holding times, average check and margin, and the room's ability to absorb peaks. A recipe earns its place only if it creates decisions in several of these areas.

**How M0 embodies it.** The menu is literally the primary command. `ServicePlan.Menu` (recipe + price) drives everything downstream: `DemandModel.ConversionBp` turns menu fit and pricing into how many attempted visits convert; each dish routes to a `StationId`, so menu composition *is* station load; `Tuning.ComplexityBp` taxes broad, prep-heavy menus with real ticket-work and mistake overhead; and dish choice per cover (`ServiceSimulator.OrderDishes` / `PickBest`) spreads diners across dishes by appeal × price-fit. The 12 fixtures in `M0Content` are deliberate archetypes (value burger vs. premium ribeye vs. craft risotto) with no single dominant dish — the recipe invariant in `M0-SYSTEM-CONTRACTS.md`.

### Pillar 2 — Service is a readable flow problem
The restaurant is a flow network (demand → arrival → seating → ordering → ticket → preparation → coordination → delivery → eating → payment). The game must show *where flow failed*; "service was bad" is not acceptable feedback.

**How M0 embodies it.** The simulator advances that exact flow as a per-minute party state machine (`Waiting → Browsing → Cooking → Eating → Paid`, with `WalkedSeat`, `WalkedFood`, `NoOrder` exits — see `ARCHITECTURE-OVERVIEW.md` §4). The `ServiceResult` exposes the funnel (`DemandGenerated`, `PartiesServed`, `LostToCapacity`, `LostToWait`, `LostToMenuFit`) and per-station utilization/peak-queue. And `DiagnoseBottleneck` names the single binding constraint in words — seating, service, a specific station, weak demand, or menu complexity — which the autopsy prints as `BottleneckCause`. The player is told *where* flow failed, not just that it did.

### Pillar 3 — People are both capacity and characters
Employees are not interchangeable multipliers; they have skills, specialties, reliability, wages, and limited availability. Character depth exists only to make staffing/development/retention meaningful.

**How M0 embodies it (partially, by design).** M0 models the *capacity* half: `EmployeeDef` has wage, speed, quality skill, reliability, per-station fit, and FOH skill, and assignment matters (`StationFit` multiplies effective skill and speed; low-skill cooks on hard dishes fail more via the `Incident` roll). M0 deliberately does **not** model the *character* half — goals, stamina, learning, relationships, hiring/firing/progression are all on the `M0-PROTOTYPE-CONTRACT.md` §4 non-goals list and are absent, not stubbed.

### Pillars 4–8 (deferred in M0)
- **Pillar 4 — Growth means leverage, not more clicking.** Multiple restaurants, managers, delegation: non-goals in M0.
- **Pillar 5 — Thin margins create pressure; the game creates recovery.** M0 embodies the *pressure and recovery loop within a single service* (see Risk/Recovery below) but not the long-horizon capital economy.
- **Pillar 6 — Awareness and satisfaction are different truths.** M0 keeps satisfaction as a first-class, multi-dimensional truth (food/wait/service/value, never one global score) but does not model awareness/marketing/reputation — those are non-goals.
- **Pillar 7 — Upgrades unlock capabilities.** No upgrades in M0.
- **Pillar 8 — The simulation creates stories.** M0's causal autopsy is the seed of this (systemic outcomes explained by cause), but persistent world stories/events are out of scope.

The forward pillars are recorded to keep the principle honest; **do not build them into M0** (see `CLAUDE.md` and the prototype contract).

---

## The anti-pillars

The master plan rejects, among others: hidden production times; unexplained global ratings; false choices where one option always dominates; random events with no preparation or recovery; simulation detail the player cannot perceive; AI agents with magical knowledge; and **UI screens that independently recalculate engine truth.**

**How M0 respects them.**
- *No hidden production times / no unexplained ratings:* ticket time, station utilization, per-dish quality, and the bottleneck cause are all reported from authoritative state; there is no opaque "quality score."
- *No false choices:* the balance harness and `BalancePropertyTests` prove no single strategy wins every market and that deliberately-bad strategies never win — dominance is a tested failure condition, not an aspiration.
- *No unrecoverable randomness:* variance comes from seeded streams within a plan the player controls; a bad service is answered by revising the plan and running again, not by an unpreventable event.
- *No imperceptible detail:* the fixtures are hand-authored round numbers; every modelled quantity surfaces in the autopsy.
- *No recalculating views:* `TextReport` reads `ServiceResult`/`ForecastSnapshot` and computes no simulation truth — the anti-pillar this project cares most about, enforced by `ADR-001` and `ADR-004`.

---

## The six-test standard

The master plan §2 requires every mechanic to pass six tests. Below, each test is stated, then shown against the M0 build with a concrete, checkable referent.

| # | Test | Question | How M0 satisfies it (concretely) |
|---|---|---|---|
| 1 | **Fantasy** | Does it reinforce the player's role? | The player plays the operator: choose the menu and prices, assign the crew to stations and front-of-house, set seats and door acceptance, forecast, commit, then read the autopsy and revise. The CLI loop (`RestaurantSim.Cli`) *is* the restaurateur's decision cycle, with no non-restaurant busywork. |
| 2 | **Choice** | Are ≥2 options rational in different contexts? | Proven, not asserted. `BalancePropertyTests.No_single_strategy_wins_every_market` and the harness's dominance check show different strategies win different markets; per-cover **weighted dish choice** (`PickBest`) means no single dish dominates, so menus have genuinely different, context-dependent payoffs. `Premium_is_not_always_best_it_loses_the_value_lunch` locks this in. |
| 3 | **Truth** | Does one authoritative system calculate the result? | Yes — `ServiceSimulator` produces one `ServiceResult`; every reported number is a field of it, not a view re-computation (`ADR-001`, `M0-SYSTEM-CONTRACTS.md` `ServiceResult` invariant). Determinism/reconciliation tests confirm the one truth is stable and closes to the cent. |
| 4 | **Clarity** | Can a fresh player explain the consequence? | The causal autopsy names the bottleneck in a sentence (`DiagnoseBottleneck` → `BottleneckCause`), reports the funnel and the forecast-vs-actual gap, and flags the most-profitable and least-useful dish. The intent is that a player can say *why* the service went the way it did — the explicit target reaction in `M0-PROTOTYPE-CONTRACT.md` §2. |
| 5 | **Risk** | Can poor judgment produce a meaningful cost? | Yes. Overpricing, understaffing, an over-broad menu, or a one-station menu produce walkouts, comped failures (a botched dish costs ingredients and earns nothing — `ServiceResult` / `EconomyReconciliationTests`), and real losses. `Deliberately_bad_strategies_lose_money_in_the_high_volume_lunch` asserts the downside is real. |
| 6 | **Recovery** | Can the player respond without restarting? | Yes — the loop *is* revise-and-run-again. After the autopsy the player edits the same draft plan (menu, prices, assignments, seats, acceptance) and runs another service against the same market; nothing forces a restart. This is the "voluntarily wants to run another service" behaviour M0 is trying to produce. |

---

## Using this document

These principles are the "why" behind the architecture decisions in `docs/architecture/` and the object contracts in `M0-SYSTEM-CONTRACTS.md`. When evaluating any proposed M0 change, run it through the six-test standard and check it against the anti-pillars — and remember the hard scope boundary: a feature is not justified merely because the architecture could support it (`M0-PROTOTYPE-CONTRACT.md` §4).
