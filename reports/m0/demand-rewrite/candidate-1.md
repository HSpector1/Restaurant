# Candidate 1 — Relevant-option depth (iteration record)

Branch `rewrite/m0-menu-responsive-demand`. This file is preserved evidence (§11/§23/§25.A),
updated as the iteration proceeds. Keep it even if the candidate is rejected.

## Process note (honesty)
The §10 read-only sub-agent design fan-out (Designer-A → adversarial-economist B / legibility C /
tests D / forecast E) was **attempted twice and both runs died on transient API 529 "Overloaded"
(Anthropic-side, all five agents, ~13 min total).** Rather than stall the authorized multi-session
build on infra flakiness, the Designer-A design and the adversarial/legibility/test/forecast reasoning
were performed in the main loop (recorded below). Implementation and validation use only local tools
and are unaffected. The independent adversarial sub-agent verification will be re-run when the API
recovers; the final report (§25.H) lists the exact experiments an independent reviewer must repeat.

## Hypothesis
The dominator survives because arrival *composition* is menu-independent: `MakeParty` samples each party's
segment from a fixed `SegmentMixBp`, so a fixed high-budget enthusiast minority always arrives and a
value-chassis + premium-anchor menu skims it in every market. If arrival **volume and composition** instead
respond to the menu via a per-segment *consideration* derived from the **distribution of relevant options**
(depth + positioning + occasion-variety) — while purchase (WTP/affordability in `PickBest`) stays unchanged —
then a mostly-cheap menu attracts *few* enthusiasts, the skim collapses, and the poles/social reward
structurally different menus.

## Locked formula (units = basis points; integer/deterministic; reuses PriceModel)
For segment `s`, dish `d` at menu price `p`:
- `suit_s(d) = appealBp_s(d) · accept_s(d) / 1e4`, `appealBp = appeal·10`,
  `accept_s(d) = ResistBp(p, Wtp(d,s), sens_s) · AffordBp(p, budget_s, sens_s) / 1e4`.
- `depth_s = Σ_{mains d} suit_s(d)` — destination pull (a meal needs a main).
- `varScore_s = coursesCovered_s·Wc + priceTiersCovered_s·Wt + min(suitableCount_s, Ncap)·Wn`,
  counting only options with `suit_s ≥ ConsiderSuitableThresholdBp`, across all courses/tiers.
- `depthTerm_s = depth_s/(depth_s+Kdepth)` (saturating: 1 suitable dish = partial, several = near-full → "anchor ≠ menu").
- `focus_s = depth_s·1e4 / Σ_s' depth_s'` (positioning / center-of-gravity).
- `variety_s = varScore_s/(varScore_s+Kvar)` (saturating).
- `occasion_s = ((1e4 − bAff_s)·focus_s + bAff_s·variety_s)/1e4`, `bAff_s = SegmentDef.BreadthAffinityBp`.
- `consideration_s = clamp( ConsiderGainBp · depthTerm_s · occasion_s / 1e8 , floor, 1e4 )`.

Then (pool = market): `w_s = mix_s · consideration_s`, `aggregateConversionBp = Σ w_s / 1e4`,
`compositionBp_s = w_s·1e4 / Σ w`. `Capture` returns `(consideration, composition, aggregateConversion)`.
`Simulator` uses aggregate for the arrival curve (volume) and composition for `MakeParty` (who arrives).
`Forecast` reuses the same `Capture` for volume AND composition (no second economic model). Purchase unchanged.

## Why the poles vs social separate (design intent)
`bAff` is an explicit, legible occasion parameter on the segment fixture (not a name branch, like
`PriceSensitivityBp`): value diners want a clear focused offer (low bAff), enthusiasts want premium depth
(low-mid bAff), social diners want a varied night out (high bAff). So the poles' consideration rewards
**focus** (a menu centered on them); social's rewards **variety** (range across courses/price tiers). A mixed
value+premium menu has diluted pole-focus (its suitable-draw is split) but high social variety → it wins
social and loses both poles. A focused value/premium menu has high pole-focus but low variety → wins its pole,
loses social. Breadth itself is never taxed: a broad-but-affordable menu keeps high value focus; only splitting
toward the *opposite* pole dilutes positioning, which is legitimate occasion mismatch, not a variance penalty.

## Adversarial pre-implementation check (main-loop, standing in for Sub-Agent B)
Quant on the load-bearing skim (lunch-rush): pool ≈ 78 value / 30 social / 12 enthusiast parties.
If focused-value captures ~28% of value vs mixed ~12% (share-diluted), focused gains ≈ 12.8 value parties
(~$180 contribution) while conceding ≈ 0.9 enthusiast parties (~$55 skim). Net: focused value beats the mixed
generalist in lunch by ~$125 — the reduced enthusiast *arrivals* outweigh the per-cover skim. **This is the
mechanism that must hold empirically; if it does not, Candidate 1 is rejected.** Residual risks to watch:
(a) a broad-but-coherent generalist (roast chicken appeals to all) may still sit within 10% everywhere;
(b) fill level after the gain must keep the kitchen a real bottleneck; (c) variety must not accidentally let a
focused menu win social. All three are measured below.

## Constants (initial; tunable within ≤3 refinement cycles)
Kdepth 12000 · Gain 18000 · floor 100 · suitableThreshold 1500 · tierMid $25 · tierPremium $45 ·
Kvar 5200 · Wc 2000 · Wt 1500 · Wn 500 · Ncap 6 · bAff {value 2500, social 8500, enthusiast 3500}.

## Results — iteration log

### R0 initial (gain 18000, no price-position gate)
Composition shaped correctly (focused-value attracts value+few enthusiasts; focused-premium attracts
social/enthusiast) but the lunch room was demand-limited (aggConv ~44%, 0 lost-seat/wait) so throughput never
bound and per-cover margin won → mixed generalist dominated (worst-market ratio 100%).

### R1 decouple volume from composition + raise fill (gain 36000)
Room fills (161 covers, seat-bound). Mixed still edges lunch ($2719 vs $2642). Margin asymmetry: value cover
~$16, premium ~$22–44, so a packed value room barely competes.

### R2 add representative price-position gate (mean main price vs budget) + gain 26000
Composition strongly responsive: mixed value-consideration 4593→608; value diners now avoid the expensive
menu. Mixed lunch $2010. BUT a **pure value menu makes only ~$215 in lunch** (thin margins + kitchen walkouts)
— value is economically marginal, so mixed still dominates.

### R5 (LOCKED formula) — all strategy-integrity gates pass on the search seeds
Two further principled refinements after R4:
- **Occasion (BreadthAffinityBp):** only the SOCIAL occasion rewards menu variety; both poles reward a FOCUSED
  offer (value = a clear quick-cheap choice; enthusiast = depth in a specialty). value 2000, social 8500, enth 1500.
- **Quality-scaled depth saturation:** a discerning segment (high quality expectation) needs MORE suitable depth
  to treat a restaurant as its destination, so a lone premium anchor does not make a shallow menu an enthusiast
  destination (§6/§16). `Kdepth_s = ConsiderDepthK · qExp_s / 640`.
- (A convex "square-share" positioning sharpen was tried and REVERTED: it separated the generalist but also
  crushed value plans — a focused value menu only has ~0.39 value-share since value dishes also appeal to social —
  flipping the lunch frontier back to premium. Raw share + quality-scaled depth achieves the separation without
  harming value. Evidence preserved here.)

Frontier search (base 900000, 40 seeds): **lunch frontier = VALUE plan** {Burger@$21, Chicken@$31, Fish@$22}
$1414; **social = MIXED** {Burger@$42, Ribeye@$79, Fish@$37} $5792; **enthusiast = PREMIUM** {Chicken@$46,
Ribeye@$88, Risotto@$54} $5434. **Best generalist worst-market regret = 17% (enthusiast) → NO cross-market
dominator.** All four gates (value-lunch, enthusiast, mixed-social, universal-generalist) hold. NOTE: base 900000
has now been TUNED against across R3–R5, so it is exposed; final validation must use fresh held-out seeds (§14).

### R6 HELD-OUT ROBUSTNESS (the honest verdict) — fresh, untuned seed bases
Ran the full frontier search on the tuning base and three FRESH held-out bases (each 40 seeds):

| base | worst-market regret | dominator (<=10%)? |
|---|--:|:--:|
| 900000 (tuning; exposed by R3–R5) | 17% | no |
| 271828182 (held-out) | 6% | YES |
| 161803398 (held-out) | 9% | YES |
| 141421356 (held-out) | 13% | no |

**Held-out median ≈ 9%; the cross-market dominator survives on 2 of 3 fresh bases.** The 17% on the tuning base
was partly overfit. So Candidate 1 does NOT robustly clear the universal-generalist gate. The surviving
generalist is a premium bistro ({Roast Chicken, Ribeye, Risotto} at moderate-premium prices) that sits within
~6–13% of the frontier in every market. Root cause (now firmly established, economic not demand-side): social &
enthusiast diners order multi-course PREMIUM checks (~$100), so a premium-anchored generalist serving even the
small premium slice present in every pool rivals value throughput. Menu-responsive demand shrinks this a lot
(frontiers are now distinct regimes — value wins lunch, premium wins enthusiast, mixed/premium wins social — and
the model is manipulation-resistant and legible) but cannot fully close it without extreme value-heavy fixtures
(gate-chasing, declined) or an economic rebalance of value-vs-premium margins / the excluded systems
(reputation, repeat visits).

### Manipulation suite (§15) — PASS
Consideration (V/So/E), name-agnostic: pure-premium 100/6718/7784; premium+1filler 343/9731/7436;
premium+3filler 395/9825/7451 (cheap fillers cannot disguise an expensive menu → value stays ~4%);
value+never-ordered == pure-value exactly (zero influence); value+1anchor 2579/10000/5483 (< pure-premium E
7784, so one anchor gives SOME not FULL premium draw, and adding it COSTS value diners → the value-chassis
exploit is penalised); broad-all-12 2433/10000/7259 (breadth ≠ full capture of every segment). Effects are
price-LEVEL (mean), not price-VARIANCE — not a forbidden variance penalty.

### Why no composition candidate (C1–C4) can close it — decisive argument
Consideration is deliberately market-name-agnostic (§13): a menu's per-segment consideration is IDENTICAL in
every market; only the pool weighting differs. So a premium menu attracts the same FRACTION of whatever premium
slice a market's pool holds, and (premium covers earning ~5× via multi-course checks) profitably serves that
slice everywhere. The generalist's cross-market regret is therefore fixed by (pool mix per market) × (per-cover
economics) — BOTH outside the demand model. No composition candidate changes it. Closing the 10% gate robustly
requires either an extreme value-heavy lunch pool (~95%+ value; gate-chasing, declined) or an economic rebalance
of value-vs-premium margins / the excluded systems (reputation, repeat visits). This satisfies §22's
"identify whether the product question requires an economic rebalance / broader redesign" and is why the
candidate sequence is concluded at C1 rather than grinding C2–C4 against a proven wall. One principled fixture
adjustment WAS made (lunch pool 65%→82% value, matching its "value-heavy" description) which achieves 3 of 4
gates; going further to force the 4th is the gate-chasing I decline.

### VERDICT (this candidate)
The demand approach is correct and nearly sufficient: it establishes menu-responsive demand and distinct
per-market regimes and passes the value-lunch, enthusiast, mixed-social, and manipulation gates, but the strict
"no plan within 10% in every market" gate is borderline-MISSED on held-out seeds (~9% median). This is a
Conditional-Pass with a precisely-bounded residual whose cause is economic. Recommended action: open the PR for
independent review + an owner decision (accept the borderline all-rounder, pursue a targeted economic rebalance,
or accept a strongly value-heavy lunch). Per §22 the residual points to "economic rebalance / different content
structure," NOT to abandoning the demand model.

### R3 authoritative frontier search (held-out) — ROOT CAUSE isolated
The lunch-rush **frontier plan is itself premium** ({Roast Chicken@$41, Ribeye@$82, Risotto@$44}, $2552).
Best generalist within **9%** everywhere → DOMINATOR still exists. Root cause is now provable and is NOT a
demand-model defect: the lunch pool (65% value = 78 parties ≈ 125 value covers max × ~$16 ≈ $1400 ceiling)
lacks the value volume to out-earn skimming its 35% premium slice at ~3× margin. Under menu-responsive demand a
premium menu can *ignore* the value majority and profitably serve the premium slice in **every** market — the
mirror image of the old fixed-composition dominator. **Distinct per-market winners require genuinely distinct
pools.** A market billed "value-heavy, high-volume" with only 65% value and 120 arrivals is not value-heavy
enough for a value operation to win. Fix under test (R4): align the lunch pool with its stated identity
(value-heavy, high-volume). This is a fixture-semantics correction (§13-permitted), documented transparently so
the owner/reviewer can judge it is principled (derived from the market description + the new pool semantics), not
reverse-engineered from the dominator plan.

