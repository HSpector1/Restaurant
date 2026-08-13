# Loop 2 — Locomotion and grounding

**Hypothesis:** A 24-frame in-place Walk clip + a Godot path-follower (translate the node,
face the movement vector, feet at floor) will read as walking at the management camera without
severe foot sliding, and a WalkStop settle covers the start/stop transition.

**Target defect:** Loop-1 base only had Idle; no movement language.

**Method:** add `clip_walk` + `clip_walk_stop` to build_rig.py; `anim_demo.gd` walks
CHAR_Base_Average around a 4-waypoint loop at 1.4 m/s, `rotation.y = atan2(dir.x, dir.z)`,
`position.y = 0`. Walk animation `loop_mode = LOOP_LINEAR`.

**Acceptance (§15 Loop 2):** no severe foot slide at the intended speed; no float/sink; movement
reads clearly at overview. **Evidence:** walk-still.png, recording loop02-locomotion.mp4, walk-frameA/B.
