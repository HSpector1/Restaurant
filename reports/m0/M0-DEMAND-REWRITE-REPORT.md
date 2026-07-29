# M0 Menu-Responsive Demand Rewrite — Final Report

Branch `rewrite/m0-menu-responsive-demand` (off adjudicated PR #5 head `7bd8060`). This report follows the
authorization's required structure (§25 A–H). Iteration evidence: `reports/m0/demand-rewrite/candidate-1.md`.
Design lock: `docs/design/M0-DEMAND-REWRITE-CONTRACT.md`.

> **Process honesty:** the §10 read-only sub-agent design fan-out (Designer-A → adversarial-economist /
> legibility / tests / forecast) was attempted twice and both runs died on transient API 529 overload
> (Anthropic-side, all five agents, ~13 min). The design and adversarial reasoning were therefore performed in
> the main loop and are recorded in the iteration doc. Implementation and validation used only local tools.
> §H lists the exact experiments an independent reviewer (or a re-run of the sub-agent fan-out) must repeat.

---

## A. Iteration history

Only **one candidate family** was pursued (Candidate 1, "relevant-option depth"), because a decisive argument
(below, §G) shows Candidates 2–4 (all market-name-agnostic consideration models) cannot close the residual —
so grinding them would re-confirm a proven wall. The candidate was refined through six recorded steps:

| step | change | result |
|---|---|---|
| R0 | depth × occasion(focus/variety), gain 18000 | composition responds, but lunch demand-limited → generalist dominates (100%) |
| R1 | decouple volume from composition; gain 36000 | room fills; margin asymmetry still lets the generalist edge lunch |
| R2 | representative price-position gate (mean main price vs budget) | value diners avoid expensive menus; pure value still marginal |
| R3 | authoritative frontier search | ROOT CAUSE: lunch pool (65% value) lacks value volume to beat the premium slice |
| R4 | align lunch pool to its "value-heavy" identity (65→82% value, 120→150 arrivals) | value can now win lunch |
| R5 | occasion (only social rewards variety; poles reward focus) + quality-scaled depth saturation | **all four gates pass on the tuning base** |
| R6 | held-out robustness sweep (4 seed bases) | dominator survives on 2/3 fresh bases → gate borderline-missed |

A convex "square-share" positioning sharpen was tried at R5 and **reverted**: it separated the generalist but
crushed value plans (a focused value menu only holds ~0.39 value-share since value dishes also appeal to
social), flipping the lunch frontier back to premium. Raw share + quality-scaled depth achieves the separation
without harming value. All failed-step evidence is preserved in the iteration doc.

## B. Surviving model

`DemandModel.Capture(world, scenario, plan) → CapturedDemand(ConsiderationBp[3], CompositionBp[3],
AggregateConversionBp)`, integer/fixed-point, deterministic, reuses `PriceModel` (WTP resistance, affordability):

- **suit**_s(d) = appeal_s(d) · ResistBp · AffordBp (bp) — the same acceptance the purchase model uses.
- **depth**_s = Σ suit over mains; **depthTerm**_s = depth/(depth + Kdepth·qExp_s/640) — saturating, and a
  discerning (high-qExp) segment needs MORE depth to be won (a lone anchor ≠ a destination).
- **focus**_s = depth_s / Σ depth (positioning / center of gravity).
- **variety**_s = saturating(courses·Wc + priceTiers·Wt + suitableCount·Wn) over SUITABLE options only.
- **occasion**_s = (1−bAff_s)·focus + bAff_s·variety, where `BreadthAffinityBp` is an explicit occasion
  parameter on the segment fixture (value 2000, social 8500, enthusiast 1500): only the social occasion rewards
  variety; both poles reward a focused offer.
- **posFit**_s = AffordBp(mean-main-price, budget_s) — a representative price-position gate: a segment scanning
  a menu whose typical main is above its budget perceives "not my kind of place" even if one dish is affordable.
- **consideration**_s = clamp(Gain · depthTerm · occasion · posFit, floor, 10000). RAW (unclamped)
  consideration drives composition as pure ratios, so the fill gain never distorts the attracted mix.
- Captured weight_s = poolMix_s · consideration_s → **AggregateConversionBp** (arrival volume) and
  **CompositionBp** (who arrives). `MakeParty` samples the captured composition; the forecast reuses the SAME
  `Capture` for both volume and composition (no second economic model). Purchase (`PickBest`) is unchanged.

**Mixed-menu behavior:** a mixed offer draws a broad but diluted pole draw (positioning split) yet peaks for
the social occasion (variety); a lone premium anchor gives SOME but not full enthusiast draw; cheap fillers and
never-ordered dishes have bounded/zero influence (price-LEVEL, not variance — not a forbidden variance penalty).
**Explanation model (§19):** consideration decomposes into plain-language causes — "only X% of the lunch crowd
considered you because typical meals were above their budget", "the steak drew some enthusiasts but the menu
lacked the premium depth to become their destination", "social groups responded to the range of prices/courses".

## C. Market outcomes (searched frontiers; see reports/balance/dominance-search.md)

The per-market optima are now **distinct regimes**: value/throughput wins the value lunch, a premium op wins the
enthusiast evening, a mixed/varied op wins social. This is the core product property the rewrite establishes and
the previous fixed-composition model could not. Generalist worst-market regret **held-out sweep** (worst market
is enthusiast-evening in every case; builder bases + independent-verifier bases pooled):

| search base | worst-market regret | dominator (≤10%)? | source |
|---|--:|:--:|---|
| 271828182 | 6% | YES | builder |
| 314159265 | 6% | YES | verifier |
| 112358132 | 8% | YES | verifier |
| 161803398 | 9% | YES | builder |
| 141421356 | 13% | no | builder |
| 999999937 | 14% | no | verifier |
| 900000 (tuning; exposed) | 17% | no | builder |

Held-out center of mass ≈ 6–9% (median ~9%) — the universal-generalist gate is **borderline-missed** (dominator
on the majority of fresh bases). No hard dominator anywhere (nothing near <2%, the old failure mode) and no
clean robust pass (>15% on only the exposed/tuning base). **An independent read-only verifier re-ran the full
suite (139/139), this sweep, the manipulation suite, and determinism on fresh bases and returned VERIFIED WITH
CAVEATS** — all five substantive claims hold; caveats were report/CLI-hygiene only (the in-tool binary
DOMINATOR verdict flips across bases at the 10% line — read the distribution, not one run; a hardcoded-base
provenance string and the --seeds/search-seeds independence, both now fixed).

## D. Known-plan results (held-out; tests in DemandModelTests, EconomicCoherenceTests)

- Value/throughput op **wins the value lunch** and is profitable; loses the enthusiast evening (distinct regimes).
- Premium op **wins the enthusiast evening**; loses the value lunch.
- A mixed op **is viable in social** and beats a bare value op there.
- The failed original value-chassis+premium-anchor hybrid no longer wins the value lunch.
- KNOWN RESIDUAL: a premium-anchored generalist is profitable in every market (competitive all-rounder); the
  value lunch is the one pole that resists it. Its exact regret is seed-dependent (~6–20%).

## E. Forecast

The forecast consumes the same authoritative `Capture` for both arrival volume and captured composition; course
probabilities and the utility-weighted check/ingredient/yield model weight by the CAPTURED mix, not the raw
pool. Directional agreement with the sim on price is locked (≥85% across pairs×markets; the audited lunch case
now agrees in sign) and contribution-band coverage remains at/above the stated confidence (see
reports/balance/forecast-calibration.md). The forecast never uses realized outcomes.

## F. Technical integrity

- Determinism: full determinism suite green; goldens re-baselined (documented) and stable on re-run.
- Accounting/invariants: unchanged; all Core.Tests and Determinism.Tests pass.
- RNG: seeded SplitMix64 streams only; no floats / wall-clock / Math.random in Core.
- Scope: only the demand seams changed (arrival composition/volume, forecast demand assumptions, exogenous-demand
  reports, the weak-demand attraction threshold). No non-goal systems added. One fixture adjustment (lunch pool
  value-heaviness) — flagged in §G.
- Tests: **139 pass, 0 fail** (54 Core + 31 Determinism + 54 Scenario, incl. 14 new demand tests). Actual output
  recorded in the PR.

## G. Gate recommendation

```
Verdict: Conditional-Pass
Action:  Continue   (open the rewrite PR for independent review + an owner decision)
```

The rewrite **establishes menu-responsive demand and distinct per-market regimes** (value wins lunch, premium
wins enthusiast, mixed wins social), passes the value-lunch, enthusiast, mixed-social, manipulation, forecast,
and technical gates, and is legible. It **does not robustly clear the strict "no plan within 10% in every
market" gate**: on held-out seeds a premium-anchored generalist's worst-market regret is ~6–13% (median ~9%),
straddling the threshold.

**Decisive argument that no composition candidate (C1–C4) can close it:** consideration is deliberately
market-name-agnostic (§13), so a menu's per-segment consideration is identical in every market — only the pool
weighting differs. A premium menu therefore serves the same *fraction* of whatever premium slice a market's
pool holds, and (premium multi-course checks earn ~5× a value cover) profitably serves that slice everywhere.
The generalist's cross-market regret is fixed by **(pool mix per market) × (per-cover economics)** — both
outside the demand model. Closing the gate robustly requires an economic rebalance of value-vs-premium margins,
or the excluded systems (reputation / repeat visits that let a specialist build a base a generalist cannot), or
an extreme value-heavy lunch pool (~95%+ value). **One** principled fixture adjustment WAS made (lunch pool
65→82% value, matching its "value-heavy" description) which achieves 3 of 4 gates; pushing further to force the
4th is gate-chasing I declined. Per §22 this identifies the residual as requiring an economic rebalance /
broader redesign, NOT abandoning the demand model — which is correct and should be kept.

**Owner decision required:** (a) accept the borderline all-rounder as a viable-but-not-dominant "jack of all
trades" (specialists still win each pole — arguably healthy), (b) authorize a targeted economic rebalance
(value margins up and/or premium multi-course checks down) as a follow-on, or (c) accept a strongly value-heavy
lunch pool. `Continue` opens the PR for independent review; it does not authorize human testing, M1, or merging.

## H. Required independent review — exact experiments to repeat

1. `dotnet test` — confirm 139/139 green (esp. DemandModelTests, goldens, DominanceFrontierTests, BalanceProperty).
2. Frontier dominance sweep on ≥3 FRESH seed bases: `dotnet run --project src/RestaurantSim.Harness -c Release --
   --seeds 40 --searchbase <B>` for B ∉ {900000, 271828182, 161803398, 141421356}; read
   `reports/balance/dominance-search.md`. Confirm frontiers are distinct regimes and record the worst-market
   regret distribution (expect it to straddle 10%).
3. Manipulation suite: `--manip` — confirm filler/never-ordered/anchor/broad bounds (§15).
4. Consideration composition: `--probe` — confirm a value menu draws a value-heavy mix and a premium menu an
   enthusiast-heavy mix in the same market, and that fill keeps the kitchen a real bottleneck.
5. Re-run the §10 adversarial-economist sub-agent pass (it was blocked by API overload) to independently attack
   the model before any economic-rebalance follow-on.
6. Sensitivity: sweep the lunch pool value-% and report at what point the generalist falls robustly >10% behind
   in lunch (quantifies option (c) for the owner).

Stop after opening the PR. Do not merge. Do not run human tests. Do not begin M1.
