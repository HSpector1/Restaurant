# Master Plan (active)

**Status:** Living. This is the active plan. The original reviewed charter is preserved **immutably** at
[`archive/2026-07-28/restaurant-empire-successor-master-plan-v1.md`](archive/2026-07-28/restaurant-empire-successor-master-plan-v1.md)
and is not edited. This document keeps the design spine, records the accepted review findings and where each
is now addressed, and points to the detail docs. Codename **"Mise"** (working; not the final title).

## The spine (unchanged)
- **Core fantasy:** *I build one distinctive restaurant whose menu, people, layout, and service work as a
  coherent machine, and then turn that hard-won operating model into a culinary empire.*
- **Design spine:** **the menu is the strategy.**
- **M0 product question:** *Can menu, pricing, staffing, and capacity decisions create multiple
  understandable and viable restaurant strategies, with visible consequences that make players want to
  revise their plan and run another service?*
- Governance, pillars/anti-pillars, six-test standard, milestone gates, and system contracts all carry over
  from the archived v1. See [`design/DESIGN-PRINCIPLES.md`](design/DESIGN-PRINCIPLES.md).

## Accepted review findings and where each is now addressed
The v1 plan was excellent on systems and thin on commercial reality, team reality, and a few architecture
specifics. Each accepted finding is now a document:

| Finding (from the accepted review) | Addressed in |
|---|---|
| No go-to-market / wishlist / launch funnel | [`product/GO-TO-MARKET.md`](product/GO-TO-MARKET.md) |
| "Premium" asserted, never sized (price, audience, break-even) | [`product/COMMERCIAL-HYPOTHESIS.md`](product/COMMERCIAL-HYPOTHESIS.md), [`commercial/PRICE-AND-BREAK-EVEN-HYPOTHESIS.md`](commercial/PRICE-AND-BREAK-EVEN-HYPOTHESIS.md), [`commercial/COMPARABLES.md`](commercial/COMPARABLES.md) |
| Premium-vs-Early-Access never weighed | [`commercial/EARLY-ACCESS-DECISION.md`](commercial/EARLY-ACCESS-DECISION.md) |
| No total effort estimate; no MVP cut line | [`product/EFFORT-AND-SCOPE.md`](product/EFFORT-AND-SCOPE.md), [`product/FIRST-COMMERCIAL-CUT.md`](product/FIRST-COMMERCIAL-CUT.md) |
| Risk register had zero team/human/commercial risk | [`risks/RISK-REGISTER.md`](risks/RISK-REGISTER.md), [`risks/HUMAN-RISK-PLAN.md`](risks/HUMAN-RISK-PLAN.md) |
| M0 tested comprehension/replay but not FUN | [`design/M0-PROTOTYPE-CONTRACT.md`](design/M0-PROTOTYPE-CONTRACT.md) §2/§9, [`playtests/M0-TEST-SCRIPT.md`](playtests/M0-TEST-SCRIPT.md) |
| The two fantasies compete; resolution asserted not gated | [`product/FANTASY-CONTINUITY.md`](product/FANTASY-CONTINUITY.md) |
| Determinism asserted but numeric strategy unspecified | [`architecture/DETERMINISM-CONTRACT.md`](architecture/DETERMINISM-CONTRACT.md), [`architecture/ADR-002-NUMERIC-DETERMINISM.md`](architecture/ADR-002-NUMERIC-DETERMINISM.md) |
| "Five uncoached players" never sourced | [`playtests/PLAYTEST-SOURCING.md`](playtests/PLAYTEST-SOURCING.md), [`playtests/CONSENT-AND-DATA.md`](playtests/CONSENT-AND-DATA.md) |
| Edge gaps: audio, controller/Deck, telemetry consent, accessibility | [`design/DEFERRED-FEATURES.md`](design/DEFERRED-FEATURES.md), risk register, consent doc |

## Milestones (from v1 §14, unchanged in intent)
`M-1 Product Lock → M0 Headless Service Lab → M0.5 Calibration → M1 Spatial gray-box → M2 Persistent →
M3 Identity & progression → M4 Delegation & 2nd location → M5 Living city → M6 Campaign → M7 Production
content & presentation → M8 Release readiness.`
- **First-commercial cut = through M3.** M4+ are post-release/v1.x candidates (see FIRST-COMMERCIAL-CUT).
- **Only M0 is authorized to build now.** M0 status: built; see [`CURRENT-STATE.md`](CURRENT-STATE.md).

## What is deliberately NOT built
The v1 non-goals and defer lists stand. See [`design/DEFERRED-FEATURES.md`](design/DEFERRED-FEATURES.md).
A deferred idea written down is a decision anyone can find; a silently-built one is a gap nobody can find.

## Source of truth
This repository is the permanent source of truth. Decisions live in
[`DECISION-LOG.md`](DECISION-LOG.md); the current state and the single next action live in
[`CURRENT-STATE.md`](CURRENT-STATE.md) and [`NEXT-ACTION.md`](NEXT-ACTION.md).
