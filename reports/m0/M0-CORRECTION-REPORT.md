# M0 Bounded Correction Pass — Builder's Report

Scope: correct the independent audit's 3 High + 5 Medium findings only. No M1, no new features, no content
expansion. The PR-#1 branch was not modified; corrections live on `fix/m0-audit-corrections`.

## A. Reviewed baseline
- **Reviewed commit (PR #1):** `beb9289`.
- **Correction branch:** `fix/m0-audit-corrections` (branched from `beb9289`).
- **Final correction commit:** the tip of this branch (see the PR the branch is pushed to).

## B. Sub-agent usage
- **Phase B — 4 read-only investigators** (attribution, forecast, dominance, numerics/tests/docs), each on
  an isolated copy of the clean clone; none modified the repo or branch. They reproduced every defect with
  real numbers and proposed minimal fixes + tests. The lead (this Builder) independently verified each root
  cause against the code, reconciled the reports, and implemented all code changes personally on the shared
  files (`Simulator.cs`, `Result.cs`, `Tuning.cs`, `Forecast.cs`, `TextReport.cs`) to avoid concurrent
  conflicts. Pre-fix reproductions are preserved in `PRE-FIX-AUDIT-EVIDENCE.md`.

## C. Finding resolution
| Finding | Disposition | Root cause | Correction | Tests |
|---|---|---|---|---|
| **H1** autopsy misattribution | **Refined & fixed** | incommensurable pressure scores (util proxy vs lost-party count) compared by max; 88% gate caused a flip | two-tier attribution by measured lost **contribution** per channel; busiest station is a secondary warning only | `AttributionTests` (5) |
| **H2** dominant hybrid | **Fixed** | menu incoherence had no cost; a premium anchor on a value chassis captured margin free | menu-positioning **coherence** lever (zero below 2.0x median → goldens unchanged) | `DominanceRegressionTests` (2) |
| **H3** biased forecast | **Fixed** | ceiling ignored peaking, walkouts, comps; operating leverage amplified it | realization factor + comp haircut + honest downward-skewed band; relabeled | `ForecastCalibrationTests` (3) |
| **M4** CLI double price parse | **Fixed** | `(long)(double.Parse*100)` truncation | `Money.TryParse` integer-only | `MoneyParseTests` (16 cases) |
| **M5** no FIFO/labor test | **Fixed** | caught only by golden checksum | direct FIFO dequeue-order test + labor-value test | 2 tests |
| **M6** no-float guard bypass | **Fixed** | scanned only instance fields | widened to static fields + properties | guard test |
| **M7** cross-OS overclaim | **Fixed** | contract/ADR asserted cross-OS as fact | reworded to "verified same-environment only" | n/a (docs) |
| **NEW-1** uniform-overprice dominator | **Disclosed, deferred** | M0 has no repeat-visit teeth on price/quality | NOT hacked (would change a golden); recommended for M0.5 | dominance search reports it |

## D. Causal-attribution evidence
Pre-fix: all-grill/1-cook/lunch/seed 12345 flipped Seating→Kitchen at seats 19→20 purely on util crossing
88% (lostCap unchanged at 42→43). Post-fix: seats 19 AND 20 both attribute to **seating**; the transition to
**kitchen** now tracks the true binding constraint — verified by covers-served response: with one grill cook,
covers-served *falls* 40→19 as seats rise past 20 (adding seats hurts → kitchen-bound → "kitchen"); with two
cooks (kitchen headroom) covers *rise* with seats → "seating". The two-tier report reads: *"Primary loss:
seating turned away N parties (~$X lost). Secondary: the Grill ran at 69% — high utilization, but not the
largest loss."* (`AttributionTests`, `PRE-FIX-AUDIT-EVIDENCE.md`).

## E. Forecast evidence
Pre-fix contribution bias 2–15x high; band coverage 0/8 in 24 of 27 cells. Post-fix
(`reports/balance/forecast-calibration.md`, 200 seeds): aggregate band coverage **61%** ≥ stated **55%**
(per-market 55% / 54% / 74%). Focused Value/lunch expected covers now 70 (was 135) vs ~98 actual. The
forecast now distinguishes **demand opportunity** (ceiling), **expected completed covers**, and a **wide,
downward-skewed low-confidence contribution range**; confidence is stated at the measured floor, not
aspirationally. Note: the per-cell "median covers bias" metric is inflated by degenerate strategies (a few
covers → large %); the band coverage is the honest headline.

## F. Strategy-space evidence
`reports/balance/dominance-search.md` (500 random configs × 40 seeds). The `Value Chassis + Premium Anchor`
hybrid: pre-fix dominated social (+$1518) and enthusiast (+$2208); post-fix it **loses lunch and social**,
viable only in enthusiast. The 9 named strategies' distribution is unchanged: **2/3 distinct winners**, no
single named dominator. **One residual dominator remains** (uniform-overprice coherent menu, min edge ~$340)
— disclosed as NEW-1, rooted in the no-repeat-visit boundary, deferred to M0.5. The honest claim is now "no
single NAMED strategy wins every market," not "dominance ruled out."

## G. Technical verification
- **Tests:** 103 passed, 0 failed (Core 54, Determinism 31, Scenario 18).
- **Determinism:** golden checksums BYTE-IDENTICAL to pre-fix (`F07AA46F729A0A8F`, `24EE4A83E7436797`,
  `7C4703D4A5375AF5`); same-seed reproduction and Debug/Release still match. All sim-changing corrections
  (H1 attribution, H3 forecast) touch only checksum-excluded or pre-service state, so no golden was
  re-baselined. The H2 coherence lever is exactly zero for the golden menus by construction.
- **Accounting:** reconciliation invariants unchanged and passing.
- **No float in Core:** widened guard passes; the last authoritative-path float (CLI price) removed.
- **Cross-OS:** still single-environment (macOS/arm64); unverified and now documented as such.

## H. Scope audit
Clean. No M0 non-goal was built. The corrections are confined to attribution, forecast, choice-weighting,
CLI parsing, tests, the harness search/calibration, and docs. No renderer/engine/inventory/save/etc. Asset
packages remain quarantined and uncommitted.

## I. Updated gate recommendation
```
Verdict: Conditional-Pass
Action: Defer
```
The three High findings are corrected and locked with tests; the Mediums are fixed; NEW-1 is disclosed. The
gate stays **Defer** pending independent re-review and the owner-run five-player human playtests (the fun /
comprehension half the Builder cannot produce). Do not begin M1.

## J. Required reviewer action
Independently re-check, on `fix/m0-audit-corrections`: the attribution no longer flips on 88% util and
matches covers-served response; forecast band coverage ≥ stated confidence with honest labels; the three
golden checksums are byte-identical and the hybrid is non-dominant; NEW-1 is genuinely disclosed and the
owner accepts deferring it; M4–M7; and that determinism, accounting, and scope are intact. Then the owners
run the human playtests and record the gate verdict.
