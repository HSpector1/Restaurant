# Loop 6 — SCORES (independent, honest, not inflated)

Scores are the independent reviewers' numbers. Below-bar is left below-bar. Below the critical-3 floor is
flagged. (§14 bars: all ≥4.0, style ≥4.2; "no critical category may fall below 3".)

| Gate category | Bar | Score | Pass | Critical<3 |
|---|---|---|---|---|
| Host role readability | ≥4.0 | **2.5** | ✗ | — |
| Busser role readability | ≥4.0 | **3.5** | ✗ | — |
| Host action readability | ≥4.0 | **3.5** | ✗ | — |
| Busser action readability | ≥4.0 | **2.5** | ✗ | **<3** |
| Entrance-queue readability | ≥4.0 | **3.5** | ✗ | — |
| Dirty-table readability | ≥4.0 | **1.5** | ✗ | **<3** |
| Table-turn storytelling | ≥4.0 | **2.5** | ✗ | **<3** |
| Host/turnover failure at overview | ≥4.0 | **2.0** | ✗ | **<3** |
| Prop interaction | ≥4.0 | **3.5** | ✗ | — |
| Overall deformation | ≥4.0 | **4.0** | ✓ | — |
| Style compatibility | ≥4.2 | **3.8** | ✗ | — |
| Godot reliability | ≥4.0 | **4.5** | ✓ | — |
| Pipeline reproducibility | ≥4.0 | **4.5** | ✓ | — |

Additional at-overview role reads (gameplay reviewer): host-at-overview **2.0** (<3), busser-at-overview
**1.5** (<3).

## Summary
- **PASS:** Overall deformation (4.0), Godot reliability (4.5), Pipeline reproducibility (4.5). Regression:
  NONE. Perf: honest, no blowup (Loop6 10-char cast 166k tris / 590 draw calls; LOD1 −24.8%).
- **BELOW BAR:** every readability/role/action/prop/style category.
- **CRITICAL-FLOOR VIOLATIONS (<3):** busser action (2.5), dirty-table (1.5), table-turn (2.5),
  host/turnover-failure-at-overview (2.0), host-at-overview (2.0), busser-at-overview (1.5).

## Root cause (single)
**The table itself carries no state.** Available/Dirty/Reset are separated only by small tabletop props
that are invisible at the management-camera distance and essentially invisible in greyscale. Because
table state is the linchpin of the whole "why are guests waiting past open tables" story, its
illegibility collapses the causal chain — the physical scene reads only as "front is crowded," and the
operational story is carried by the HUD pips, which is the inverse of the gate. Secondary: host has no
costume identity (prop-only + a ragged-hem torso), and busser actions are prop-dependent (wipe≈reach,
tub not hand-gripped).
