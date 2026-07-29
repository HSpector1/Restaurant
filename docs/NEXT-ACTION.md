# Next Action

> **FIRST: re-confirm the repository's actual current state before trusting this document.**
> Run `git status`, `git log --oneline -8`, `dotnet test`, and
> `dotnet run -c Release --project src/RestaurantSim.Harness -- --seeds 200 --out /tmp/verify`.
> Confirm 117 tests pass, determinism reports PASS, distinct winners = 2/3, and the dominance search reports
> no cross-market dominator (best generalist well below frontier in its worst market). Any commit hash or
> number in a doc is a timestamp, not a contract — verify against reality first.

## The single next authorized action
**Independent reviewer RE-CHECKS the second correction** (branch `fix/m0-price-forecast-integrity`), then
owners run the human playtests. Re-check specifically: (1) **price elasticity is principled, not a
fixture-targeted patch** — WTP is anchored to each dish's own suggested price (not the menu median), the
curve is smooth (no cliff), there is no hard cap or name branch, and `PriceResistScaleBp` is justified by an
elasticity target rather than the dominance outcome (see `PRICING-CONTRACT.md`, `PriceElasticityTests`);
(2) **no cross-market dominator** reproduces under the reviewer's own FRONTIER search (not just a comparison
to the under-optimized named strategies) — the per-market optima are distinct regimes and the uniformly-
overpriced menu is genuinely beaten while premium stays viable in the enthusiast market; (3) **the forecast no longer
reverses the seat decision** — seats past the kitchen wall do not raise the prediction, and seat-direction
agreement holds on held-out seeds (see `FORECAST-CONTRACT.md`, `ForecastDirectionTests`,
`forecast-calibration.md`); (4) the **golden re-baseline** is the deliberate, documented consequence of the
price recentering (D-022), not an accident; (5) the first correction's fixes (H1, M4–M7) and determinism,
accounting, and scope all remain intact. Then:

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
