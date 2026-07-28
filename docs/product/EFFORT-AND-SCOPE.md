# Effort and Scope (honest estimate)

**Status:** Planning. Only **M0 is authorized to build.** Everything below M0 is an estimate to inform an
owner go/no-go, not a commitment. Ranges, not false precision.

Closes the accepted review finding that no total effort estimate existed between the M0 proof and the
"definitive" ceiling, and that most milestones lacked an effort band.

## How to read this
"Builder hours" assume 1–2 non-expert owners **directing AI coding agents**. Agents accelerate **code**
far more than they accelerate **balanced original content, art, audio, and legal-clean assets** — those
are called out separately because they are the real schedule risk. Wall-clock assumes part-time effort.

## M0 — Headless Service Lab (**authorized; built**)
- **Proof question:** Can menu/price/staffing/capacity decisions create multiple understandable, viable
  strategies with visible consequences that make players want to revise and run again?
- **Scope / non-goals:** see `../design/M0-PROTOTYPE-CONTRACT.md`.
- **Effort band (contract):** 25–40 focused builder hours. **Actual (this build):** the deterministic
  core, CLI, harness, 74 tests, fixtures, and evidence came in within that band; the largest time sink
  was **balance tuning** (throughput, comps, complexity, per-strategy design), exactly as expected.
- **Exit criteria:** determinism reproduced; invariants pass; no dominant strategy; poor strategies fail
  legibly; **plus owner-run human playtests** for comprehension/replay/fun (owners' to gather).
- **Stop condition:** cap reached without an honest verdict, or the loop is competent-but-a-chore.

## M1–M8 estimate (NOT authorized)

Bands are rough and widen with distance. "Content" = recipes/scenarios/prose/balance authoring.

| Milestone | Engineering (agent-assisted) | Content/design/balance | Art | Audio | UI/UX | Testing | Commercial/community | Wall-clock (1–2 p/t) | Confidence | Largest unknown |
|---|--:|--:|--:|--:|--:|--:|--:|---|:--:|---|
| **M1** Spatial gray-box | 60–120 h | 10–20 h | 0 (gray-box) | 0 | 20–40 h | 20–40 h | 0 | 1–2 months | Med | pathfinding/task-AI staying deterministic and not becoming a sink |
| **M2** Persistent restaurant (calendar, payroll, inventory, saves) | 100–180 h | 30–60 h | 0 | 0 | 30–50 h | 40–70 h | 0 | 2–4 months | Med | save-migration discipline; inventory without clerical overload |
| **M3** Identity & progression (concept, variants, chefs, critics, upgrades) → **first-commercial cut** | 100–180 h | 60–120 h | **begins** (see gate) | small | 40–70 h | 40–70 h | store page + wishlist starts | 3–5 months | Low–Med | whether identity/quality gets economic teeth via repeat visits/reviews |
| **M4** Delegation & 2nd location | 120–200 h | 40–80 h | some | some | 40–70 h | 40–70 h | ongoing | 3–5 months | Low | leverage-not-clicking; fantasy-continuity gate |
| **M5** Living city & competition | 100–180 h | 40–80 h | some | some | 30–60 h | 40–70 h | ongoing | 2–4 months | Low | competitor AI that is fair and not a sink |
| **M6** Campaign & scenarios | 80–150 h | 80–160 h (heavy authoring) | some | some | 40–70 h | 40–60 h | ongoing | 2–4 months | Low | scenario authoring is content-bound, not code-bound |
| **M7** Production content & presentation | 100–200 h | 150–300 h | **large** | **large** | 100–200 h | 60–100 h | demo + Next Fest | 4–8 months | Very low | art/audio sourcing feasibility (see `../risks/RISK-REGISTER.md`) |
| **M8** Release readiness | 80–160 h | 40–80 h | polish | polish | 40–80 h | 100–160 h | launch | 2–4 months | Very low | platform QA, save compatibility, exploit review |

## The honest totals
- **Through M3 (first-commercial cut):** roughly **8–16 part-time months** of concentrated work for a
  1–2 person team using agents, with the art push deliberately gated to start at M3.
- **Full ceiling (through M8):** a **multi-year** effort. This is the number the original plan never stated.
  It is the reason M4+ is a separate, evidence-gated commitment, not an assumed continuation.

## What agents do and do NOT accelerate
- **Accelerated:** simulation code, tests, tooling, harnesses, refactors, docs.
- **Not much accelerated:** balanced original recipe/scenario design, art direction, audio, legal-clean
  asset sourcing, and human playtesting. Budget these as their own line items (they dominate M6–M8).

## Discipline
If any milestone's honest estimate exceeds its appetite, **cut scope while preserving the complete loop**,
write the deferral into `../design/DEFERRED-FEATURES.md`, and stop for an owner decision. Do not silently
extend. Re-estimate at each gate against reality, not against this table.
