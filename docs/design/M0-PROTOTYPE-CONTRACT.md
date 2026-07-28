# M0 Prototype Contract — Headless Service Lab

**Status:** Locked. This is the authorization boundary for M0. Only M0 is authorized.
**Owner decision at the end:** whether the loop is fun enough (owner-run playtests) to continue.

## 1. Product question
> Can menu, pricing, staffing, and capacity decisions create multiple understandable and viable
> restaurant strategies, with visible consequences that make players want to revise their plan and
> run another service?

## 2. Target player reaction (fun is required, not just comprehension)
A successful M0 player:
- understands the menu changes how the kitchen operates,
- forms a plan before simulating,
- predicts at least one likely consequence,
- reacts to the service results,
- identifies at least one cause of success or failure,
- changes the next plan for a reason,
- **voluntarily wants to run another service**, and
- describes at least one decision as satisfying, tense, clever, or fun.

Competence alone is not a pass. See `../playtests/M0-TEST-SCRIPT.md`.

## 3. Authorized scope
One restaurant; one service period; 3 customer segments; 12 recipes; 3 courses; 4 kitchen
stations; 8 employees; fixed starting cash; menu selection; dish pricing; employee assignment;
station assignment; a capacity posture; a simplified but internally consistent service
simulation; revenue and direct costs; labor cost; customer satisfaction; ticket time; lost
demand; service failures; dish contribution; station utilization; a post-service causal report;
revise-and-run-again; deterministic seeds; an automated strategy harness; state checksums; and a
CLI (or similarly minimal) interface.

## 4. Explicit non-goals (hard do-not-build)
2D/3D graphics; Godot integration; furniture/placement; character models; animation;
pathfinding; spatial walking; inventory purchasing; suppliers; spoilage; recipe creation;
recipe discovery; marketing campaigns; reviews/critics as persistent world systems; employee
relationships; hiring market; firing; career progression; multiple restaurants; managers;
delegation; competitors; city simulation; campaign story; tutorials; localization; multiplayer;
mod support; Steam integration; achievements; cloud saves; a full production save system;
asset-pack integration; final UI; final audio; procedural recipe generation; AI-generated
content pipelines.

**Do not add a feature merely because the architecture could support it.**

## 5. Timebox
25–40 focused builder hours (from the master plan's M0 expectation). If the honest estimate
exceeds it: reduce M0 content/complexity while preserving the *complete loop*, do not silently
extend, document the discrepancy, and stop for an owner decision if the question cannot be
answered within a reasonable extension. See `../product/EFFORT-AND-SCOPE.md` for the actual
build accounting.

## 6. Required systems
Authoritative state; command processing; demand generation; customer choice; order generation;
station queues; staff capacity; dish outcome/quality; satisfaction; finance; causal report;
seeded randomness; strategy harness; deterministic checksum.

## 7. Placeholder policy
CLI/terminal interface; hand-authored round-number fixtures; no production assets; no
animation; no simulated walking; no content polish. Everything on the non-goals list is absent,
not stubbed.

## 8. Evidence required
Passing automated invariant tests; a determinism checksum reproduced across repeated runs; a
strategy-distribution report across seeds and market scenarios; an example seed + checksum; an
example forecast-vs-actual causal report; and a playtest plan/script ready for owner-run human
sessions. (Human playtest *results* are the owners' to gather; the Builder cannot fabricate
them.)

## 9. Pass criteria (provisional thresholds)
See `M0-SYSTEM-CONTRACTS.md` §Gate and the master-plan gate. Technical criteria the Builder can
verify: no dominant strategy across reasonable fixtures; ≥2 strategies viable in different
contexts; intentionally poor strategies fail understandably; reports expose the main cause of
failure; identical checksums on repeated runs; money/state invariants pass; scope stayed clean.
Human criteria the owners must verify: ≥5 uncoached players complete the loop; ≥4 explain the
menu/staffing/station/result relationship; ≥3 voluntarily run again; ≥3 use positive-affect
language; owner judges the loop points toward a commercially interesting game.

## 10. Stop / fail / rewrite conditions
See `../design/M0-BALANCE-HYPOTHESES.md` and the master plan §15. Failure is an acceptable
result and must not be disguised by adding features.

## 11. Repository boundary
M0 lives in `src/RestaurantSim.Core` (pure), `src/RestaurantSim.Cli`, `src/RestaurantSim.Harness`,
with tests and fixtures. No presentation engine, no asset packs, no future systems. The core has
zero dependency on any renderer.

## 12. Owner decision required at the gate
Continue, Defer, Rewrite, or Abandon — decided by Howard and Aaron after human playtests, not by
the Builder.
