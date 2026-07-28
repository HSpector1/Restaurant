# Next Action

> **FIRST: re-confirm the repository's actual current state before trusting this document.**
> Run `git status`, `git log --oneline -8`, `dotnet test`, and
> `dotnet run -c Release --project src/RestaurantSim.Harness -- --seeds 200 --out /tmp/verify`.
> Confirm 74 tests pass, determinism reports PASS, and distinct winners = 2/3. Any commit hash or number in
> a doc is a timestamp, not a contract — verify against reality first.

## The single next authorized action
**Independent reviewer RE-CHECKS the bounded correction pass** (branch `fix/m0-audit-corrections`), then
owners run the human playtests. Re-check specifically: (1) the causal autopsy no longer flips on the 88%
util boundary and attributes the primary loss correctly (see `AttributionTests` + `PRE-FIX-AUDIT-EVIDENCE`);
(2) the forecast band coverage meets its stated confidence and labels are honest; (3) the coherence lever
kept the three golden checksums byte-identical and the hybrid is no longer a cross-market dominator; (4) the
**NEW-1** residual (uniform-overprice exploit) is disclosed, not hidden, and the owner accepts deferring it
to M0.5; (5) M4/M5/M6/M7 fixes; (6) determinism, accounting, and scope remain intact. Then:

1. **Independent reviewer** (not the Builder): clone fresh, run the tests and the harness with their own
   tooling, try to break determinism, and confirm M0 stayed in scope (nothing from the non-goals list, no
   asset files committed). Use `docs/AI-AGENT-WORKFLOW`-style separation: the builder does not grade its own
   homework.
2. **Owners (Howard & Aaron)** run the **human playtest** using `docs/playtests/M0-TEST-SCRIPT.md` with at
   least five uncoached testers sourced per `docs/playtests/PLAYTEST-SOURCING.md` (consent per
   `docs/playtests/CONSENT-AND-DATA.md`). Record results in `docs/playtests/reports/`.
3. **Owners decide the gate verdict** (Fail / Conditional-Pass / Pass-with-notes / Pass) and the action
   (Continue / Defer / Rewrite / Abandon), and record it in `docs/DECISION-LOG.md` and `CURRENT-STATE.md`.

## Do NOT
- Do not begin M1, add a renderer/engine, integrate the asset packs, or expand the simulation while awaiting
  the decision. The Builder is not authorized to declare the project ready for M1.
