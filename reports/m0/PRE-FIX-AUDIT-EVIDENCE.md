# Pre-Fix Audit Evidence (preserved)

Reproductions of the three High + relevant Medium defects **before** the bounded correction pass, captured
so the defects remain reproducible and the corrections are checkable. Reviewed commit: `beb9289`.

## H1 — causal-autopsy misattribution (util-threshold flip)
All-grill menu (Burger/Chicken/Ribeye), ONE grill cook, lunch-rush, seed 12345 (pre-fix `DiagnoseBottleneck`):
- seats=19: grill 85.93% util, lostCap=42, lostWait=15 -> verdict "**Seating/capacity bottleneck**".
- seats=20: grill 90.59% util, lostCap=43, lostWait=15 -> verdict "**Kitchen bottleneck ... add grill capacity**".

The verdict flipped on a 1-seat change purely because grill util crossed the hard-coded 88% gate
(`stationPressure` jumped 0 -> 4559, beating `seatPressure` 4300), while the door-loss (lostCap 43) was
unchanged and 2.9x the wait-loss. Root cause: incommensurable pressure scores (a utilization proxy vs a
lost-party count) compared by `Math.Max`.

## H2 — discovered dominant hybrid (value chassis + Ribeye anchor)
`Value Chassis + Premium Anchor` (Ribeye@$52 + Veggie Bowl + House Salad + Ice Cream, grill-heavy crew, 58
seats), 300 seeds, pre-fix:
- lunch-rush: median **-$382.50** (loses).
- social-dinner: median **+$1518.00** vs named-best Focused Value **+$509.90** (dominates, +$1008).
- enthusiast-evening: median **+$2207.50** vs named-best Premium Craft **+$1023.04** (dominates, +$1184).

A random sweep (3000 plans) found 2 configs dominating all three markets. The harness only compared the 9
named strategies, so its "no dominant strategy" verdict was a statement about 9 points, not the space.

## H3 — systematically optimistic forecast (band never contained the outcome)
Pre-fix `Forecaster`, contribution forecast vs actual across 8 seeds:
- Focused Value / lunch-rush: forecast covers **135** (actual mean ~98), forecast contribution **$1213.75**,
  band [$845.79 .. $1581.71] "77% confidence" -> **0/8** actuals inside (all below the low bound).
- Balanced Competent / social-dinner (committed example): forecast **$1980.52**, band low $1330.29, actual
  mean **$273.81** -> **0/8** inside. Contribution ratio ~7.2x high.
- Across the 27-cell matrix: contribution over-predicted in every cell; band coverage 0/8 in 24 of 27 cells.

## M4 — CLI price parsing via double lost cents
`(long)(double.Parse("0.29") * 100)` -> **28** (should be 29); `"19.99"` -> **1998** (should be 1999). ~40%
of common two-decimal prices lost a cent; no `InvariantCulture`.

## M5/M6 — test-guard gaps (mutation testing)
- FIFO->LIFO station-queue mutation was caught ONLY by the golden checksums (no behavioral test); dequeue
  inversions FIFO 0 vs LIFO ~47.
- Zeroing labor cost was caught only weakly (goldens + 2 balance tests; the reconciliation identity stays
  true when labor=0).
- The no-float reflection guard scanned only instance fields; a `static double` field / `double` property
  slipped through undetected.
