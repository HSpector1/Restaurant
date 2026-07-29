# Animation Standard — current status & the gap

## What exists in this correction
**Static posed variants, swapped per scenario beat.** `build_characters.py` bakes a fixed
pose per role/action (cook lean, server carry, customer sit/wait/stand); `CorrectedView`
spawns the right variant at the right place. There is **no skeletal rig, no animation clips,
and no in-engine motion** of characters. The only motion evidence is a **camera-orbit**
recording, not an animated service.

## Why (honest)
- Session scope: a robust rig + skinning + retargeting pipeline is the highest-effort,
  highest-risk item (the contract's Loop-D stop-risk). It was deliberately deferred so the
  rest of the coherent scene could be delivered.
- Static poses already beat sliding capsules for reading role and telling the bottleneck
  story in stills and at a paused management view.

## What a real animation baseline needs (next art task, NOT done here)
1. One shared humanoid **skeleton** on the `CHAR_` base (export rigged GLB with an `AnimationPlayer`).
2. Retarget the **CC0 Universal Animation Library** (already verified CC0, ~1:1 scale in the
   V0 asset test) or hand-key rough clips: idle, walk, carry-tray, cook-at-station, wipe-table,
   sit, wait-impatient, place/pick-up.
3. Godot `AnimationTree`/playback driven by the same Mock snapshot, plus simple path lerps so
   characters move between waypoints instead of teleporting per beat.

## Acceptance (deferred)
Motion should communicate the service story (servers hustling, cooks working, guests waiting)
rather than merely translating placeholders. Until then, this remains the **#1 known gap**
and the strongest reason the gate is *Pass-with-notes*, not *Pass*.
