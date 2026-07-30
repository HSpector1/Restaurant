# V0 Animation Correction — Current State (living handoff)
Re-confirm against git log before trusting. Branch fix/v0-animation-led-visual-correction from
2ef1bb1. DRAFT PR → fix/v0-visual-baseline-correction (unmerged). Blender 5.2 / Godot 4.7.1.
COMPLETE: rig pipeline PROVEN (skeleton/skin/anim → Godot playback deforming); 19-bone base + 3
profiles; 7 clips; locomotion (walk+facing+grounding); animated healthy+kitchen integration (35
rigs); GPU-counter perf; loops 1-3 archived.
PARTIAL/DEFERRED (loops 4-12): manual shoulder/hip/wrist weights + Sit corrective (~8-14 h);
AnimationTree blending; BoneAttachment3D props; LOD (11.8k tris/char); FOH+host motion
choreography; at-overview bottleneck-via-motion; full passes. Deformation & operational-
storytelling self-scored 3 (< the 4 bar). Independent critique queued (not run this session).
Latest Art PM decision: option C authorized; awaiting decision on the manual deformation pass.
