# ADR-001: The simulation core is authoritative and engine-agnostic

Purpose: record the decision that one pure simulation core owns all game truth, and that every presentation surface is a read model over its output.

**Status:** Accepted. Embodied by `RestaurantSim.Core`, `ServiceResult`, and `TextReport` in the M0 build.

---

## Context

The master plan's anti-pillars explicitly reject "UI screens that independently recalculate engine truth," and its six-test standard requires that every mechanic have exactly one authoritative system that calculates the result (test 3, "Truth"). A management sim that shows the player a number, then lets a view recompute a slightly different number, has two truths and no way to say which is real. That defeats the whole premise — the player is supposed to reason about consequences, which is only possible if the consequences are stable and singular.

M0's product question ("do menu/pricing/staffing/capacity decisions create understandable, viable strategies with visible consequences?") can only be answered honestly if the consequences the player reacts to are the consequences the simulation actually produced — not a re-derivation in a report or UI.

The project also intends to add a rendering engine later (Godot is named in the determinism contract as an M1+ concern). If truth lived partly in the renderer, the headless harness and the future engine build could diverge, and cross-version determinism would be impossible.

## Decision

**The simulation core (`RestaurantSim.Core`) is the single owner of authoritative state, and it is engine-agnostic.**

Concretely, as built:

1. `ServiceSimulator.Run(world, scenario, plan, seed)` is a pure function. It produces one `ServiceResult` that contains every authoritative number for a service. Nothing outside the simulator computes a service outcome.
2. `ServiceResult` is an immutable record. Its doc comment states the rule directly: *"Every number here is derived from authoritative simulation state, not recomputed by a view."*
3. `RestaurantSim.Core` has **zero project references** — no renderer, no engine, no I/O framework. It cannot depend on presentation even by accident. The CLI and harness depend on Core, never the reverse.
4. Presentation is a read model. `TextReport` (whose doc comment reads *"This is a read-model view: it only reads ServiceResult / ForecastSnapshot and computes no new simulation truth"*) formats — it does not calculate. It renders the ledger, the funnel, the breakdowns, and the causal summary that the simulator already computed. See `ADR-004-PRESENTATION-BOUNDARY.md` for the presentation boundary in detail.

The `M0-SYSTEM-CONTRACTS.md` invariant for `ServiceResult` states the same rule from the object's side: *"every reported number is derived from authoritative state, not recomputed by a separate formula in the view."*

## Consequences

**Positive**

- One truth. The player, the CLI autopsy, the harness distribution report, and any future UI all read the same `ServiceResult`. There is no "which number is right?" ambiguity.
- Testability. Because the core is pure and self-contained, the entire determinism and balance evidence set (checksums, golden scenarios, distribution matrix) runs headless with no engine present.
- Portability. The same engine runs in the CLI REPL, in the batch harness, and — later — under a rendering engine, producing byte-identical results. This is the precondition for the save/replay and cross-OS determinism goals.
- Clean scope boundary. The repository boundary in `M0-PROTOTYPE-CONTRACT.md` §11 ("The core has zero dependency on any renderer") is enforceable and enforced by the project graph.

**Negative / costs**

- The core cannot take shortcuts through a UI. Anything the player needs to see must be a real field on `ServiceResult` (e.g. `BottleneckCause`, `MostProfitableRecipeId`), computed inside the sim. This is more work up front than letting a view "just compute it," and it is deliberate.
- Views are strictly downstream. A report can only show what the simulator chose to expose; adding a new reported quantity means adding it to the authoritative result, not to the formatter.

**Neutral**

- This ADR is about ownership of truth, not about numeric representation (see `ADR-002`), randomness (`ADR-003`), or the read-only presentation contract (`ADR-004`), which together make the authoritative core actually deterministic and actually isolated.
