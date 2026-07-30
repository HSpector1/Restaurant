# Loop 1 — Critique (lead self-review; independent critique queued per §21)

## Confirmed working
- **Real skeleton + skin:** `CHAR_Base_Average.glb` has `skins=1`, **19 joints**, `JOINTS_0 + WEIGHTS_0`
  attributes, `animations=[Idle]`. Godot imports a `Skeleton3D` (19 bones) + `AnimationPlayer`
  playing `Idle` with visible deformation. **The PR #6 "no skeleton" blocker is resolved.**
- Three distinct body profiles (slim/average/broad) from one rig; ~1.8 m scale; smooth stylized
  silhouette that clearly beats both capsules and the static boxes.

## Observed deformation defects (honest)
1. **Shoulder → torso junction creases** — the clavicle/upperarm weights pinch where the arm
   meets the chest (visible in `joint-closeup.png`). The weakest joint. **Auto-weight limit.**
2. **Elbows / knees are "segment" joints** — upper/lower capsules meet with slight volume loss
   under bend; acceptable at idle, will show more under Walk (Loop 2).
3. **Hands are spheres, no fingers** — fine at management distance, but prop grip (tray/plate)
   will be approximate (prop-hand contact = Loop 3 risk).
4. **Feet are simple blocks** — acceptable; toe articulation absent.
5. **Tri budget high: ~11,800 tris/char** (subsurf-1). ~25 characters ≈ 295k tris — OK on M3 Max
   but wants a LOD / lower-subsurf pass before crowding the scene.
6. Hip/pelvis deformation untested until Sit (Loop 3) and Walk (Loop 2).

## Procedural vs manual (deformation ceiling)
- **Solvable procedurally:** overall silhouette, body profiles, elbow/knee acceptable-for-early,
  lower tri budget (decimate/LOD or subsurf-0 variant).
- **Needs manual weight painting / corrective shapes (next-session Blender work):** clean
  **shoulders**, **hips/pelvis under sit**, **wrists** for prop contact. Auto-weights will not
  reach rubric Deformation ≥4 at these joints on this topology.
