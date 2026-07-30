# V0 Animation Correction — Next Authorized Action (living handoff)
Re-confirm the repository's actual state before trusting this document.
ONE next action: review this DRAFT Loops-1-3 checkpoint PR, and approve the ~8-14 h MANUAL
Blender deformation pass (weight-paint shoulders/hips/wrists + shoulder & Sit corrective shapes +
a decimated LOD1) as the start of Loop 4 — because clean deformation gates loops 4-12 and cannot
be reached by procedural auto-weights. Then continue loops 4-12 (blending, bone-props, FOH/host
motion choreography, at-overview storytelling, full passes).
NOT authorized: merge, human test, backend/M1, production nav/AI, final art.
Reproduce: blender --background --python tools/blender/build_rig.py -- --out visual/RestaurantVisualSandbox/assets/generated --clips Idle,Walk,WalkStop,Carry,Cook,Sit,Wipe ; then open res://scenes/diagnostics/AnimatedService.tscn.
