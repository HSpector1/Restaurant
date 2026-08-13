# Loop 4 — Completion of required deliverables (gap-closure)

The initial Loop-4 commit (da7bcf0) adopted the hybrid + met the deformation/style/Godot/repro/
license gate, but on re-reading the full authorization several REQUIRED deliverables were missing.
Closed here honestly (not back-dated):

## Standardized prop sockets (was: described only) — NOW DELIVERED
`prop_socket.gd` attaches a tray (plate+glass) to the **`hand_r`** bone via **BoneAttachment3D**;
it tracks the hand across clips. Sockets available: `hand_r`, `hand_l`, `Head` (UAL rig also has
full finger bones `index_01_l`… for future precise grip). Evidence: `prop-carry-walk.png`,
`prop-attach-closeup.png`.
- **Prop grip — honest re-score: 3.5/5.** The tray tracks the hand bone correctly (carry reads),
  but the grip is APPROXIMATE (open hand, tray offset in the palm) — not a closed-finger grasp.
  My earlier "prop grip 4" was unsubstantiated; corrected to 3.5 (a real socket, approximate grip).

## Required evidence added
- **Blender neutral render** — `blender-neutral.png` (Workbench clay).
- **Skeleton view** — `blender-skeleton.png` (joint dots at every bone head/tail).
- **Weight visualization** — `blender-weights-thigh_l.png`: the UAL body coloured by the `thigh_l`
  weights shows a CLEAN smooth falloff (red thigh → blue at hip/knee) — evidence the UAL weights
  are professional (the reason deformation is clean).
- **Carry comparison** — `prop-carry-walk.png` (server walking with the tray on the hand socket).
- **Performance counters (real, windowed path)** — `hybrid-perf.csv`: 4 hybrid rigs (4 Skeleton3D)
  = **362 draw calls, 187,016 primitives, 288.9 MB VRAM**. (The Loop-4 headless probe had returned
  0; this windowed capture is the correct measurement.) At full-scene density (~25 chars) primitives
  scale toward ~400k → an **LOD on the ~15.5k-tri body is the perf task**, but draw calls/VRAM are low.

## Net gate effect
No gate score drops below threshold: overall deformation 4.5, Godot 5, reproducibility 4, style 4,
license 5; prop grip re-scored 3.5 (still ≥3). **Loop 4 deliverables + evidence are now complete.**
Still a min-10 / target-12 phase; loops 5-12 remain. Recommended Loop-5 polish unchanged
(faces, midriff/sleeves, customer variant, skinned hair, LOD, closed-finger grip).
