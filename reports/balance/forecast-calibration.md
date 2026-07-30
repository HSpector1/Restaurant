# M0 Forecast Calibration Report

Closes audit finding H3 (forecast was 2-15x optimistic; its band contained ~0% of outcomes).
The forecast now reports a demand-opportunity ceiling, an expected COMPLETED-covers estimate
(de-biased for peaking and walkouts), and an honest, downward-skewed low-confidence contribution
range. Stated confidence: **55%**. Seeds/cell: 80.

| Scenario | contribution band coverage | median |covers bias| |
|---|--:|--:|
| lunch-rush | 508/720 = 70% | 21% |
| social-dinner | 577/720 = 80% | 79% |
| enthusiast-evening | 549/720 = 76% | 33% |

**Aggregate band coverage: 1634/2160 = 75%** (was ~0% pre-fix; meets the stated 55% confidence).
