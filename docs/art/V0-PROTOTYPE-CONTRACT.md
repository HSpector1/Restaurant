# V0 — Visual Prototype Contract

**Track:** V0 — 3D Restaurant Readability Sandbox · **Status:** LOCKED for this experiment
**Branch:** `prototype/v0-3d-restaurant-sandbox` · **Baseline:** `origin/main` (`06f0a7e`)
**This document is the shared visual contract.** Every scene, script, and doc in the
sandbox conforms to it. Where it and instinct disagree, this contract wins.

---

## 1. The one question V0 answers

> Can a first-time viewer look at one small 3D restaurant during an active service
> and quickly understand **where customers are, what employees are doing, where
> congestion is forming, and which part of the restaurant needs attention** — without
> the developer narrating every icon, station, or character?

V0 does **not** test whether the economy is balanced. It tests *readability*.

## 2. What V0 is / is not

V0 **is** a deliberately isolated visual experiment: a gray-box restaurant, three
camera candidates, a hand-scripted service, and diagnostic overlays, rendered in
Godot, with captured evidence and a gate recommendation.

V0 **is not** M0 / M0.5 / M1, a vertical slice, a production art pass, a restaurant
builder, or a simulation-integration milestone. See `../design`-equivalent non-goals
in §7 below.

## 3. Engine lock (§7 of the assignment)

| | |
|---|---|
| Engine | **Godot 4.7.1-stable** (`4.7.1.stable.official.a13da4feb`) |
| Renderer | **Forward+** (Metal 4.0 on Apple Silicon) |
| Scripting | **GDScript only.** V0 does **not** integrate the C# `RestaurantSim.Core`. |
| Binary location | `~/.local/opt/godot/Godot.app` (outside the repo; not committed) |

The Godot project is a presentation sandbox only. It remains engine-independent from
the C# simulation so the two can coexist later without either owning the other.

## 4. Scale lock (§17)

**1 Godot unit = 1 metre.** Metric throughout. The authoritative numbers live in
`visual/RestaurantVisualSandbox/scripts/v0_config.gd` and are consumed everywhere —
nothing is scaled per-scene "to look right." Starting points (visual-testing, not
final architecture):

| Element | Value | Element | Value |
|---|---|---|---|
| Adult height | 1.80 m (1.75–1.85) | Chair seat | 0.45 m |
| Door | 2.05 m × 0.95 m | Counter | 0.92 m |
| Table (2-top / 4-top) | 0.70×0.70 / 1.10×0.80 m | Appliance block | 0.90 m |
| Ceiling | 3.00 m | Main aisle / kitchen / pinch | 1.40 / 1.10 / 0.85 m |

All imported assets are compared against the scale-reference scene, never the reverse.

## 5. Naming & the mock-data rule (§14)

The service is a **hand-authored timeline**. It must never pretend to be authoritative
gameplay. Every script, node, and data table that produces activity is named or
commented with one of: `Mock`, `Scripted`, `VisualOnly`, `Prototype`. Output is
**never** named `SimulationResult` or anything implying authoritative truth. The data
kind is declared in config as `Mock / Scripted / VisualOnly`.

## 6. Visual truth boundary (§15) — document now, enforce forever

```
Authoritative simulation  →  immutable visual snapshot  →  3D presentation
```

The future renderer **may** decide: animation interpolation, path smoothing, icon
placement, camera framing, cosmetic timing, particles, non-authoritative idle motion.

The renderer **may not ever** decide: whether a customer was served, money earned,
satisfaction reached, whether food failed, authoritative prep time, which station was
truly overloaded, whether a task completed, or whether a table was available.

In V0 the "snapshot" is faked by a scripted timeline, but the boundary is real: the
presentation layer reads a per-beat snapshot of facts and only chooses how to *show*
them. This is why the sandbox is engine-independent and asset-agnostic.

## 7. Placeholder-first policy (§11) and non-goals (§13)

**Placeholder-first.** Prove scale → camera → layout → readability → performance
*before* importing any environment/animation pack. Primitives, flat colours, simple
icons. The asset packs are evaluated *against* the sandbox; they do not define it.

**Non-goals — deliberately absent.** No `RestaurantSim.Core` integration; no
authoritative demand/economics/satisfaction; no production customer/staff AI; no final
pathfinding or navmesh architecture; no construction tools, inventory, suppliers,
recipes, menu/pricing UI, scheduling, hiring, saving; no campaign/multiple restaurants/
city sim/reviews/marketing/progression; no final animation controller, audio, lighting,
shaders, VFX, or UI; no multiplayer/mods/Steam. Nothing is added merely because the
prototype makes it tempting. A gap in the contract is **reported, not filled**.

## 8. Pass criteria (§31) — what "V0 Pass" would require

One working scale standard; a default camera that keeps the restaurant readable;
distinguishable roles; distinguishable table/customer/employee/kitchen states; a
**kitchen bottleneck visually distinct from a front-of-house bottleneck**; walls/roof
that don't routinely obstruct; a scripted service understandable without backend;
performance holding on the documented machine; documented (not assumed) asset
suitability; restricted assets kept out of the public repo; the visual layer owning no
gameplay truth; and enough evidence for the Art PM to make a concrete camera/scale/
direction decision. The gate verdict lives in `reports/visual/v0/V0-REPORT.md`.

## 9. Authority

V0 may **recommend**. It may not declare the visual direction approved, begin M1,
integrate the simulation, or merge its own PR. Those are the product owners' calls
(Howard & Aaron).
