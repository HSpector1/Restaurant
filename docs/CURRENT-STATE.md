# Current State

**As of:** 2026-07-28 · **Branch:** `foundation/m0-headless-service-lab` (delivered as a PR into `main`)
**Milestone:** M0 — Headless Service Lab. **Most recent gate decision:** none yet (awaiting owner review).

## What is complete
- Repository initialized; full structure; license; determinism/architecture/design/product/risk/commercial/
  playtest/asset docs; the original v1 charter preserved immutably in `docs/archive/2026-07-28/`.
- **M0 simulation core** (`src/RestaurantSim.Core`): deterministic, integer-only, seeded streams, no wall
  clock — service simulator, demand/choice model, quality/satisfaction, economy, causal autopsy, forecast,
  FNV-1a state checksum. Fixtures: 3 segments, 12 recipes, 8 employees, 3 market scenarios, 9 named strategies.
- **CLI** (`src/RestaurantSim.Cli`): inspect → plan → forecast → commit → autopsy → revise → run again.
- **Harness** (`src/RestaurantSim.Harness`): distribution/dominance/determinism analysis → `reports/`.
- **Tests:** 74 passing across 3 projects (invariants, determinism, golden scenarios, balance properties).
- **Evidence** (200 seeds/cell) committed under `reports/`.

## Latest test status
`dotnet test` → **74 passed, 0 failed** (Core 36, Determinism 30, Scenario 8). Re-run to confirm.

## Latest determinism status
Harness determinism check: **PASS** for the sampled matrix (same seed ⇒ identical checksum). Golden
checksums locked in `tests/RestaurantSim.Scenario.Tests`. Cross-OS CI comparison is an OPEN item.

## Balance status
Distinct winning strategies across 3 markets: **2 of 3** → no single dominant strategy. Poor strategies all
post negative medians and are legibly diagnosed. See `reports/balance/distribution.md` and
`docs/design/M0-BALANCE-HYPOTHESES.md`.

## What is partially complete / not started
- **Human playtests:** NOT gathered. The Builder cannot fabricate them. Plan/script/consent are ready in
  `docs/playtests/`. This is the owners' step; the fun/comprehension/replay half of the M0 gate is pending.
- **Cross-OS determinism CI:** not wired (local double-run + golden checksums are active).
- Everything M1+ (spatial, persistence, identity, delegation, city, campaign, content, presentation): **not
  started, not authorized.**

## Known defects / caveats
- None blocking. Known limitation (by design, not a defect): in a single service with no repeat visits,
  throughput dominates profit and quality has limited economic teeth — see DECISION-LOG D-012. This is a
  finding for M1, not a bug.

## Scope audit
Clean. No item from the M0 hard non-goals list was built (no graphics/engine/pathfinding/inventory/
suppliers/recipe-editor/competitors/campaign/managers/save-system/assets). Asset packages remain quarantined
and uncommitted.

## How to run
See `README.md`. `dotnet test` for tests; `dotnet run --project src/RestaurantSim.Harness` for evidence;
`dotnet run --project src/RestaurantSim.Cli` for the playable loop.
