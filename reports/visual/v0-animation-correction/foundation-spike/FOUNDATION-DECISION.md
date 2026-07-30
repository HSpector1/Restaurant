# V0 Animation Foundation Decision Spike — Procedural vs Quaternius vs Hybrid

**Bounded technical-art decision spike.** Start branch `fix/v0-animation-led-visual-correction`
@ `07b633a`; spike branch `spike/v0-foundation-comparison`. Read-only vs PR #8 (not modified/merged).
No Loop 4, no manual weight-painting, no new add-ons/libraries.

## Decision
```
Decision: Adopt hybrid deformation foundation
Verdict:  Conditional-Pass
Action:   Authorize Loop 4   (on the Quaternius/hybrid base — NOT the procedural base,
                              and NOT the proposed 8–14 h procedural manual weight-paint)
```
Authorize Loop 4 does **not** authorize the remaining loops automatically, human testing,
merging, backend integration, or M1.

## Candidates
- **A — Procedural custom base** (PR #8 `CHAR_Base_Average`): 19-bone, subsurf + auto-weights, 7 hand-keyed clips.
- **B — Quaternius UAL rigged base** (`UAL1_Standard.glb`): **65 joints (with fingers), 43 CC0 clips**.
- **C — Hybrid**: UAL rig + skin + clip library **+ custom restaurant identity** (materials, apron, toque, later hair/clothing/bone-props).

## License (re-verified at source, §3)
**Quaternius Universal Animation Library — CC0** (quaternius.com, 2026-07-30): *"Free to use in
personal, educational and commercial projects. (CC0 License)"* — commercial use, **modification**,
and **redistribution** of source + derivatives permitted; `.BLEND` source also CC0. **Repo hygiene:**
the raw UAL mesh stays **git-ignored** (`placeholders/_assetlab/`, not committed); only the rendered
comparisons here and (in Loop 4) the **customized derivative** will be committed. `licensing/` holds the note.

## Runtime (Godot 4.7.1) — all confirmed for B/C
UAL imports as `Skeleton3D` (**65 bones**) + `AnimationPlayer` (**43 clips**); Godot strips the
`_Loop` suffix (`Idle`, `Walk`, `Sitting_Idle`, `PickUp_Table`, `Push`, `Interact`, …). Clips play,
scale ~1.83 m, material recolor works, no console errors, no detached geometry, no collapse.

## The decisive evidence (`comparisons/`, identical scene/camera/light/scale)
| Motion | A procedural | B Quaternius |
|---|---|---|
| **Sit** (`pair-sit.png`) | stiff crouch, **hip compression crease** — does not read as sitting | **clean natural seated pose** — hips back, thighs level, knees 90°, hands on thighs |
| **Walk** (`pair-walk.png`) | segment-y stick-walk, thin sticks | **natural stride** — bent knee, weight shift, arm swing, clean legs/arms |
| **Idle** (`pair-idle.png`) | mannequin, shoulder crease | clean anatomy, defined chest/shoulders/hips |
Candidate B's professional 65-bone rig deforms cleanly where A's auto-weights crease — decisive for a
restaurant where customers **sit** and staff **walk/reach** constantly.

## Scoring (1–5)
| Category | A | B | C |
|---|:--:|:--:|:--:|
| Shoulder deformation | 3 | 5 | 5 |
| Hip / sitting deformation | **2** | 5 | 5 |
| Wrist / prop compatibility | 2 | 4 | 4 |
| Walk grounding | 3 | 4 | 4 |
| **Overall deformation** | **3** | **5** | **5** |
| Character appeal | 3 | 4 | 4 |
| Management readability | 4 | 4 | 4 |
| Restaurant-style compatibility | 4 | 2 | **3 (feasible, not yet credible)** |
| Role-customization potential | 4 | 3 | 4 |
| Animation compatibility | 3 (7 clips) | 5 (43) | 5 |
| Godot reliability | 4 | 5 | 5 |
| Pipeline reproducibility | 5 | 4 | 4 |
| Estimated labor efficiency | 2 | 4 | 4 |
| License confidence | 5 | 5 | 5 |
**Advance rule (§10):** A **fails** (hip deformation 2 < 3; overall 3 < 4). B and C pass (overall
deformation 5, Godot 5, pipeline 4, license 5, style can realistically reach ≥4 via C). C beats B on
style ceiling → **C selected.**

## Honest caveat on C
The hybrid identity is **demonstrated-feasible, not yet credible**: `hybrid/custom-server.png` shows a
clean UAL humanoid recolored blue with an apron + toque, but the props are crude offset boxes (not
conformed clothing / not bone-attached). Credible restaurant identity (conformed apron/coat, hair,
toque on the head bone, tray in the hand bone, palette) is the **Loop-4 build**, not proven here.

## Labor estimate (ranges, §9)
- **A → Loop-4-pass:** manual weight-paint shoulders/hips/wrists + correctives + LOD + role variants
  ≈ **15–25 h**, and *still* segment-y (never reaches B's clean deformation). Highest risk.
- **B → Loop-4-pass:** use/retarget clips (1–3 h) + materials (1 h) + minimal customization (2–4 h) +
  LOD (2 h) ≈ **6–12 h** — but risks staying visibly generic.
- **C (recommended) → Loop-4-pass:** B base + conformed clothing/hair + bone-attached props + palette +
  role variants + clip mapping ≈ **10–18 h** — clean deformation **and** custom identity. Uncertainty:
  conforming custom clothing to the UAL mesh; authoring/retargeting Cook/Wipe if UAL's PickUp_Table/Push/
  Interact are insufficient (they cover most service reaches).
**Net finding:** the hybrid is comparable-or-less labor than A's manual repair, at far higher quality —
so the proposed 8–14 h procedural weight-paint should **not** be funded.

## Required Art PM decision
> Confirm **Candidate C (hybrid: Quaternius CC0 deformation foundation + custom restaurant identity)**
> as the character foundation for Loops 4–12, and **cancel the procedural 8–14 h manual weight-paint**.
> Loop 4 then = build the customized restaurant character(s) on the UAL rig (conformed clothing/hair +
> bone-attached props + palette) and map/author the service clips. Keep DRAFT PR #8 open/unmerged;
> human test still deferred.
