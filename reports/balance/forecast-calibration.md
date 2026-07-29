# M0 Forecast Calibration Report

Closes audit finding H3 (forecast was 2-15x optimistic; its band contained ~0% of outcomes).
The forecast now reports a demand-opportunity ceiling, an expected COMPLETED-covers estimate
(de-biased for peaking and walkouts), and an honest, downward-skewed low-confidence contribution
range. Stated confidence: **55%**. Seeds/cell: 200.

| Scenario | contribution band coverage | median |covers bias| |
|---|--:|--:|
| lunch-rush | 1036/1800 = 57% | 31% |
| social-dinner | 1346/1800 = 74% | 61% |
| enthusiast-evening | 1366/1800 = 75% | 28% |

**Aggregate band coverage: 3748/5400 = 69%** (was ~0% pre-fix; meets the stated 55% confidence).
