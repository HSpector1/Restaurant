# Restaurant (working codename: **"Mise"**)

A single-player, desktop-first **restaurant-management simulation** — a spiritual successor to a 2003-era
restaurant tycoon, rebuilt on a deterministic, engine-agnostic core. **Pre-production; currently at
milestone M0.** This is not a finished game, and it will not ship under the "Restaurant Empire" name.

> **Core fantasy:** *I build one distinctive restaurant whose menu, people, layout, and service work as a
> coherent machine, and then turn that hard-won operating model into a culinary empire.*
>
> **Design spine:** **the menu is the strategy.** A menu determines demand, expectations, ingredient cost,
> kitchen-station load, prep complexity, chef needs, service speed, waste, pricing power, identity, and
> profitability.

## Status: M0 — Headless Service Lab
M0 answers one question, headless, before any graphics:

> *Can menu, pricing, staffing, and capacity decisions create multiple understandable and viable restaurant
> strategies, with visible consequences that make players want to revise their plan and run another service?*

Built: a deterministic simulation core, a playable CLI loop, an automated strategy/distribution/determinism
harness, 74 passing tests, and committed evidence. See [`docs/CURRENT-STATE.md`](docs/CURRENT-STATE.md).

## Repository structure
```
docs/         plans, design & architecture contracts, risks, commercial & playtest docs, archive
src/          RestaurantSim.Core (pure sim) · .Cli (player loop) · .Harness (evidence)
tests/        Core / Determinism / Scenario test projects (74 tests)
fixtures/     (reserved for external fixture data; M0 fixtures are code in Core/M0Content.cs)
reports/      generated evidence: balance/ determinism/ m0/
tools/        (reserved)
```

## Build and run
Requires the **.NET 8 SDK** (pinned in `global.json`).

```bash
dotnet build Restaurant.sln            # build everything
dotnet test  Restaurant.sln            # run all 74 tests

# play the M0 loop (interactive): inspect -> plan -> forecast -> commit -> autopsy -> revise -> run again
dotnet run --project src/RestaurantSim.Cli
#   e.g. inside:  preset "Balanced Competent"   ->  forecast  ->  log on  ->  run
# or run one strategy non-interactively:
dotnet run --project src/RestaurantSim.Cli -- strategy "Focused Value" lunch-rush 700042

# regenerate the evidence reports (distribution, determinism, example autopsy):
dotnet run -c Release --project src/RestaurantSim.Harness -- --seeds 200 --out reports
```

Generated reports appear under [`reports/`](reports/): `balance/distribution.md`,
`determinism/checksums.md`, `m0/example-forecast-vs-actual.txt`.

## What is explicitly NOT being built yet
No graphics, engine, pathfinding, inventory/suppliers, recipe editor, competitors, campaign, managers,
multiple restaurants, save system, audio, or asset integration. These are on the M0 non-goals list and the
deferred backlog by decision, not oversight. See
[`docs/design/DEFERRED-FEATURES.md`](docs/design/DEFERRED-FEATURES.md). Only M0 is authorized.

## Read next
- [`docs/MASTER-PLAN.md`](docs/MASTER-PLAN.md) — the active plan (and the change record over the archived v1).
- [`docs/CURRENT-STATE.md`](docs/CURRENT-STATE.md) — what's true right now.
- [`docs/NEXT-ACTION.md`](docs/NEXT-ACTION.md) — the single next authorized action (re-verify reality first).
- [`docs/design/M0-PROTOTYPE-CONTRACT.md`](docs/design/M0-PROTOTYPE-CONTRACT.md) — the M0 scope and gate.
- [`docs/architecture/DETERMINISM-CONTRACT.md`](docs/architecture/DETERMINISM-CONTRACT.md) — the numeric/RNG rules.

## License
Proprietary; all rights reserved. Commercial game in pre-production. See [`LICENSE`](LICENSE). Third-party
asset packages are recorded in [`docs/assets/`](docs/assets/) and deliberately not committed here.
