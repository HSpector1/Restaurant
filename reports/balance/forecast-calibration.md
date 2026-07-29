# M0 Forecast Calibration Report

Closes audit finding H3 (forecast was 2-15x optimistic; its band contained ~0% of outcomes).
The forecast now reports a demand-opportunity ceiling, an expected COMPLETED-covers estimate
(de-biased for peaking and walkouts), and an honest, downward-skewed low-confidence contribution
range. Stated confidence: **55%**. Seeds/cell: 200.

| Scenario | contribution band coverage | median |covers bias| |
|---|--:|--:|
| lunch-rush | 1240/1800 = 68% | 55% |
| social-dinner | 1218/1800 = 67% | 29% |
| enthusiast-evening | 1122/1800 = 62% | 17% |

**Aggregate band coverage: 3580/5400 = 66%** (was ~0% pre-fix; meets the stated 55% confidence).
