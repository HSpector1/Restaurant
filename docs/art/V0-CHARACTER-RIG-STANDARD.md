# V0 Character Rig Standard
Source: tools/blender/build_rig.py (procedural, deterministic). 1 m = 1 unit.
Mesh: continuous cylinder body + Subdivision-Surface level applied BEFORE skinning (smoother
auto-weights than disjoint boxes). Skeleton (19 bones): pelvis, spine, chest, neck, head;
clavicle/upperarm/lowerarm/hand ×L/R; upperleg/lowerleg/foot ×L/R. Skin via ARMATURE_AUTO.
Body profiles: slim/average/broad (torso/limb scale). ~11,800 tris/char (subsurf-1) — LOD needed.
KNOWN CEILING (needs manual weight painting, see report §I): shoulders, hips (Sit), wrists.
Export: GLB, export_skins=True, export_animations=True, export_animation_mode='ACTIONS'.
