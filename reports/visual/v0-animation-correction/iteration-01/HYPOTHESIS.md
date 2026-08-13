# Loop 1 — Deformation-ready character base

**Hypothesis:** A continuous body (overlapping tapered cylinders + a Subdivision-Surface level
applied *before* skinning) auto-weighted to a full 19-bone humanoid skeleton will deform
markedly better than the PR #6 static pose-baked boxes, and will import into Godot as a real
`Skeleton3D` + `AnimationPlayer` playing an Idle clip.

**Target defect (from the PR #6 review):** characters had `skins=0, animations=0` — no skeleton,
no deformation. Loop 1 must produce actual skeleton + skin + weights + a playing clip.

**Method:** `tools/blender/build_rig.py` — build mesh, apply subsurf, build skeleton, parent with
`ARMATURE_AUTO` weights, keyframe Idle, export GLB (`export_skins=True`, `export_animations=True`,
`export_animation_mode='ACTIONS'`). Three body profiles (slim/average/broad) from the same rig.

**Acceptance (§15 Loop 1):** skeleton+skin+weights exist; deforms without major collapse; scale
matches the restaurant (~1.8 m); at least as appealing as the PR #6 static version.

**Evidence:** `idle-lineup.png` (3 profiles), `joint-closeup.png` (Average, joint inspection).
