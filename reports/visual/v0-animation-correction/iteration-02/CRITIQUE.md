# Loop 2 — Critique (lead; independent queued)

## Working
- Walk reads clearly as walking at the management camera; legs swing, arms counter-swing, torso bob.
- **Facing works** (character turns to face each path segment); **grounding works** (feet at y=0,
  contact shadow present; no float/sink). Runtime path movement is smooth. Walk loops cleanly.
- WalkStop settle clip exists.

## Defects (honest)
1. **Mild–moderate foot sliding** — node speed (1.4 m/s) is not stride-matched to the clip, so feet
   skate somewhat. Acceptable at management distance; needs speed↔stride tuning or root-motion-aware
   speed. Not "severe," but not locked.
2. **No blend between Idle↔Walk↔WalkStop** — clips hard-switch (no Godot AnimationTree yet). Start/stop
   pops. AnimationTree blending is a later loop.
3. **Knee/hip deformation under swing is segment-y** (Loop-1 ceiling) — reads fine small, shows at close range.
4. Turns are instant (rotation snaps per segment) — fine for a demo; a turn clip/lerp would smooth it.
