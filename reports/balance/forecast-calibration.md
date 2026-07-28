# M0 Forecast Calibration Report

Closes audit finding H3 (forecast was 2-15x optimistic; its band contained ~0% of outcomes).
The forecast now reports a demand-opportunity ceiling, an expected COMPLETED-covers estimate
(de-biased for peaking and walkouts), and an honest, downward-skewed low-confidence contribution
range. Stated confidence: **55%**. Seeds/cell: 200.

| Scenario | contribution band coverage | median |covers bias| |
|---|--:|--:|
| lunch-rush | 1000/1800 = 55% | 126% |
| social-dinner | 984/1800 = 54% | 112% |
| enthusiast-evening | 1342/1800 = 74% | 29% |

**Aggregate band coverage: 3326/5400 = 61%** (was ~0% pre-fix; meets the stated 55% confidence).
