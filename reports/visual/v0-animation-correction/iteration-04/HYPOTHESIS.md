# Loop 4 — Hybrid foundation adoption + deformation gate
**Hypothesis:** Importing the Quaternius UAL CC0 rig (65-bone, 43 clips, clean pro deformation)
and adding CUSTOM restaurant clothing/hair/headwear skinned to the SAME armature yields a
character that (a) deforms cleanly (unlike the procedural base) AND (b) looks customized for
this game (not an untouched Quaternius asset), and re-exports with all clips intact.
**Method:** build_hybrid.py imports UAL, recolors the body to a skin tone, adds a tapered top +
sleeves + apron panel + per-leg trousers (SKINNED to the armature so they deform) + hair/toque +
eyes (bone-parented to the head), scales body profile, exports the CUSTOMIZED derivative GLB.
Server + Cook roles × body/skin/hair variants. Godot runtime in the restaurant.
**Gate:** overall deformation ≥4, Godot ≥4, reproducibility ≥4, style ≥4, license 5; no critical joint <3.
**Evidence:** hybrid-role-lineup, hybrid-sit, hybrid-walk, hybrid-reach, proc-vs-hybrid-sit,
hybrid-runtime.png; recordings/loop04-hybrid-runtime.mp4; VALIDATOR.txt.
