# Next Action

> **FIRST: re-confirm the repository's actual current state before trusting this document.**
> Run `git status`, `git log --oneline -8`, `dotnet test`, and
> `dotnet run -c Release --project src/RestaurantSim.Harness -- --seeds 200 --out /tmp/verify`.
> Confirm **125 tests pass**, determinism reports **PASS**, **no cross-market dominator** (no fixed complete
> plan within 10% of the best discovered result in all three markets; best generalist ~33% worst-market
> regret), and the **forecast pricing direction is correct** (raising value-lunch prices 1.0x to 1.5x lowers
> both forecast and actual). Any commit hash or number in a doc is a timestamp, not a contract — verify
> against reality first.

## The single next authorized action
**The independent reviewer RE-CHECKS PR #4 (branch `fix/m0-economic-coherence`) economic coherence, then the
owners run the 5-player human gate.** Re-check specifically: (1) **per-cover affordability is principled,
smooth, and name-agnostic** — `AffordBp` mirrors `ResistBp` (full at or below the remaining budget, decaying
smoothly above it, segment-scaled, floor `AffordFloorBp`; no hard cap, no cliff, no branch on recipe or
strategy name), `OrderDishes` tracks the remaining per-cover budget across courses, and it is keyed to the
party's own jittered `BudgetPerCover` (see `PRICING-CONTRACT.md`, `EconomicCoherenceTests`);
(2) **premium is not destroyed** — Premium Craft still wins the enthusiast (and social) market and stays
viable (~$5000), while the review's former premium champion now correctly loses the value lunch;
(3) **the forecast pricing direction now matches the sim** — raising value-lunch prices 1.0x to 1.5x lowers
both forecast and actual, agreement ≥85% across markets, using the shared
`Wtp`/`ResistBp`/`CoherenceWeightBp`/`AffordBp` primitives (see `FORECAST-CONTRACT.md`,
`ForecastDirectionTests`, `forecast-calibration.md`); (4) **the golden re-baseline is documented** — the three
new checksums are the deliberate consequence of the affordability change (D-027), with the old values recorded,
not an accident; (5) **the prior corrections and determinism/scope are intact** — the first and second
corrections' fixes (H1–H3, NEW-1, M4–M7), same-environment determinism, integer-only accounting, and M0 scope
all remain. Then:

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
