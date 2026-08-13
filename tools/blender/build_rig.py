"""SUPERSEDED procedural foundation — retained for evidence, NOT production continuation.
Replaced by the Quaternius CC0 hybrid (build_hybrid.py) per the Loop-4 gate. Loops 1-3 kept as pipeline evidence.

V0 riggable character base — shared skeleton, skinned continuous mesh, animation clips.
blender --background --python tools/blender/build_rig.py -- --out DIR [--clips Idle,Walk,...] [--profiles slim,average,broad]

Deformation strategy: build a CONTINUOUS body from overlapping tapered cylinders, apply a
Subdivision Surface level so auto-weights land on smooth geometry (far better joints than
disjoint boxes), then a full humanoid skeleton + automatic weights. Clip set grows per loop.
"""
import bpy, sys, os, math
from mathutils import Vector

def _arg(flag, default):
    a = sys.argv
    if "--" in a:
        r = a[a.index("--") + 1:]
        for i, x in enumerate(r):
            if x == flag and i + 1 < len(r):
                return r[i + 1]
            if x.startswith(flag + "="):
                return x.split("=", 1)[1]
    return default

def reset():
    bpy.ops.wm.read_factory_settings(use_empty=True)

def _capsule(name, r_top, r_bot, z0, z1, x=0.0, y=0.0):
    h = z1 - z0
    bpy.ops.mesh.primitive_cone_add(radius1=r_bot, radius2=r_top, depth=h, vertices=16,
                                    location=(x, y, (z0 + z1) * 0.5))
    o = bpy.context.active_object; o.name = name
    return o

def build_mesh(profile):
    w = {"slim": 0.85, "average": 1.0, "broad": 1.18}[profile]
    parts = []
    # torso pelvis(0.9)->chest(1.45), tapered
    parts.append(_capsule("torso", 0.20 * w, 0.17 * w, 0.86, 1.46))
    parts.append(_capsule("chest", 0.19 * w, 0.21 * w, 1.30, 1.48))
    # neck + head
    parts.append(_capsule("neck", 0.06, 0.075, 1.46, 1.56))
    bpy.ops.mesh.primitive_uv_sphere_add(radius=0.135, segments=18, ring_count=12, location=(0, 0, 1.66))
    parts.append(bpy.context.active_object)
    # arms (upper+lower+hand) overlapping at joints
    for s in (-1, 1):
        parts.append(_capsule("uarm", 0.062 * w, 0.055, 1.10, 1.44, x=s * 0.21))
        parts.append(_capsule("larm", 0.05, 0.045, 0.84, 1.14, x=s * 0.24))
        bpy.ops.mesh.primitive_uv_sphere_add(radius=0.06, location=(s * 0.245, 0, 0.80)); parts.append(bpy.context.active_object)
    # legs (upper+lower+foot)
    for s in (-1, 1):
        parts.append(_capsule("uleg", 0.085 * w, 0.07, 0.48, 0.92, x=s * 0.11))
        parts.append(_capsule("lleg", 0.062, 0.05, 0.06, 0.52, x=s * 0.11))
        bpy.ops.mesh.primitive_cube_add(size=1, location=(s * 0.11, 0.05, 0.03)); f = bpy.context.active_object
        f.scale = (0.11, 0.24, 0.07); parts.append(f)
    bpy.ops.object.select_all(action='DESELECT')
    for p in parts:
        p.select_set(True)
    bpy.context.view_layer.objects.active = parts[0]
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    bpy.ops.object.join()
    m = bpy.context.active_object; m.name = "CHAR_Mesh"
    # smooth for better deformation
    sub = m.modifiers.new("sub", 'SUBSURF'); sub.levels = 1; sub.render_levels = 1
    bpy.context.view_layer.objects.active = m
    bpy.ops.object.modifier_apply(modifier=sub.name)
    bpy.ops.object.shade_smooth()
    return m

def build_rig():
    bpy.ops.object.armature_add(enter_editmode=True, location=(0, 0, 0))
    arm = bpy.context.active_object; arm.name = "Rig"
    eb = arm.data.edit_bones
    for b in list(eb):
        eb.remove(b)
    def bone(name, head, tail, parent=None):
        b = eb.new(name); b.head = Vector(head); b.tail = Vector(tail)
        if parent:
            b.parent = parent
        return b
    pelvis = bone("pelvis", (0, 0, 0.9), (0, 0, 1.06))
    spine = bone("spine", (0, 0, 1.06), (0, 0, 1.3), pelvis)
    chest = bone("chest", (0, 0, 1.3), (0, 0, 1.46), spine)
    neck = bone("neck", (0, 0, 1.46), (0, 0, 1.56), chest)
    bone("head", (0, 0, 1.56), (0, 0, 1.78), neck)
    for s, side in ((-1, "L"), (1, "R")):
        cl = bone("clavicle_" + side, (0, 0, 1.42), (s * 0.16, 0, 1.42), chest)
        ua = bone("upperarm_" + side, (s * 0.18, 0, 1.42), (s * 0.24, 0, 1.12), cl)
        la = bone("lowerarm_" + side, (s * 0.24, 0, 1.12), (s * 0.25, 0, 0.86), ua)
        bone("hand_" + side, (s * 0.25, 0, 0.86), (s * 0.25, 0, 0.74), la)
        ul = bone("upperleg_" + side, (s * 0.11, 0, 0.9), (s * 0.11, 0, 0.5), pelvis)
        ll = bone("lowerleg_" + side, (s * 0.11, 0, 0.5), (s * 0.11, 0, 0.08), ul)
        bone("foot_" + side, (s * 0.11, 0, 0.08), (s * 0.11, 0.18, 0.03), ll)
    bpy.ops.object.mode_set(mode='OBJECT')
    return arm

def skin(mesh, arm):
    bpy.ops.object.select_all(action='DESELECT')
    mesh.select_set(True); arm.select_set(True)
    bpy.context.view_layer.objects.active = arm
    bpy.ops.object.parent_set(type='ARMATURE_AUTO')

# ---- clip library (grows per loop) ----------------------------------------
def _key(arm, bn, f, rot=None, loc=None):
    pb = arm.pose.bones[bn]; pb.rotation_mode = 'XYZ'
    if rot:
        pb.rotation_euler = [math.radians(a) for a in rot]; pb.keyframe_insert("rotation_euler", frame=f)
    if loc:
        pb.location = loc; pb.keyframe_insert("location", frame=f)

def _action(arm, name):
    if arm.animation_data is None:
        arm.animation_data_create()
    act = bpy.data.actions.new(name); arm.animation_data.action = act; return act

def clip_idle(arm):
    _action(arm, "Idle")
    for f, a in ((1, 0), (36, 2.5), (72, 0)):
        _key(arm, "spine", f, rot=(a, 0, 0)); _key(arm, "chest", f, rot=(a * 0.5, 0, 0))
        _key(arm, "upperarm_L", f, rot=(0, 0, a * 0.6)); _key(arm, "upperarm_R", f, rot=(0, 0, -a * 0.6))

def clip_walk(arm):
    # in-place walk, 24-frame loop; Godot translates the node along the path
    _action(arm, "Walk")
    seq = [(1, 28, 0), (7, 0, 22), (13, -28, 0), (19, 0, 22), (25, 28, 0)]
    for f, sw, knee in seq:
        _key(arm, "upperleg_L", f, rot=(sw, 0, 0))
        _key(arm, "upperleg_R", f, rot=(-sw, 0, 0))
        _key(arm, "lowerleg_L", f, rot=(knee if sw < 0 else 4, 0, 0))
        _key(arm, "lowerleg_R", f, rot=(knee if sw > 0 else 4, 0, 0))
        _key(arm, "upperarm_L", f, rot=(-sw * 0.7, 0, 8))
        _key(arm, "upperarm_R", f, rot=(sw * 0.7, 0, -8))
        _key(arm, "spine", f, rot=(3, 0, 0))
        _key(arm, "pelvis", f, loc=(0, 0, 0.02 if f in (7, 19) else 0.0))

def clip_walk_stop(arm):
    # short settle from stride to neutral (start/stop transition)
    _action(arm, "WalkStop")
    _key(arm, "upperleg_L", 1, rot=(20, 0, 0)); _key(arm, "upperleg_R", 1, rot=(-20, 0, 0))
    _key(arm, "upperleg_L", 10, rot=(0, 0, 0)); _key(arm, "upperleg_R", 10, rot=(0, 0, 0))
    _key(arm, "upperarm_L", 1, rot=(-14, 0, 8)); _key(arm, "upperarm_R", 1, rot=(14, 0, -8))
    _key(arm, "upperarm_L", 10, rot=(0, 0, 6)); _key(arm, "upperarm_R", 10, rot=(0, 0, -6))

def clip_carry(arm):
    # both forearms up/forward holding a tray, slight bob
    _action(arm, "Carry")
    for f, b in ((1, 0), (30, 3), (60, 0)):
        _key(arm, "upperarm_L", f, rot=(-55, 0, 12)); _key(arm, "upperarm_R", f, rot=(-55, 0, -12))
        _key(arm, "lowerarm_L", f, rot=(-70, 0, 0)); _key(arm, "lowerarm_R", f, rot=(-70, 0, 0))
        _key(arm, "spine", f, rot=(b, 0, 0))

def clip_cook(arm):
    # lean over the station, arms working forward with a repetitive motion
    _action(arm, "Cook")
    for f, work in ((1, -35), (15, -55), (30, -35)):
        _key(arm, "spine", f, rot=(16, 0, 0)); _key(arm, "chest", f, rot=(8, 0, 0))
        _key(arm, "upperarm_L", f, rot=(work, 0, 14)); _key(arm, "upperarm_R", f, rot=(work + 8, 0, -14))
        _key(arm, "lowerarm_L", f, rot=(-40, 0, 0)); _key(arm, "lowerarm_R", f, rot=(-50, 0, 0))

def clip_sit(arm):
    # hips down to seat height, thighs forward, shins down, seated idle bob
    _action(arm, "Sit")
    for f, b in ((1, 0), (40, 2), (80, 0)):
        _key(arm, "pelvis", f, loc=(0, 0, -0.42))
        _key(arm, "upperleg_L", f, rot=(86, 0, 0)); _key(arm, "upperleg_R", f, rot=(86, 0, 0))
        _key(arm, "lowerleg_L", f, rot=(-84, 0, 0)); _key(arm, "lowerleg_R", f, rot=(-84, 0, 0))
        _key(arm, "spine", f, rot=(b, 0, 0))
        _key(arm, "upperarm_L", f, rot=(-10, 0, 6)); _key(arm, "upperarm_R", f, rot=(-10, 0, -6))

def clip_wipe(arm):
    # bend over a table, one arm wiping in an arc
    _action(arm, "Wipe")
    for f, sweep in ((1, 10), (15, -20), (30, 10)):
        _key(arm, "spine", f, rot=(34, 0, 0)); _key(arm, "chest", f, rot=(12, 0, 0))
        _key(arm, "upperarm_R", f, rot=(-60, 0, sweep)); _key(arm, "lowerarm_R", f, rot=(-40, 0, 0))
        _key(arm, "upperarm_L", f, rot=(-30, 0, 10))

CLIPS = {"Idle": clip_idle, "Walk": clip_walk, "WalkStop": clip_walk_stop,
         "Carry": clip_carry, "Cook": clip_cook, "Sit": clip_sit, "Wipe": clip_wipe}

def build_profile(profile, clip_names, outdir):
    reset()
    mesh = build_mesh(profile)
    arm = build_rig()
    skin(mesh, arm)
    bpy.ops.object.mode_set(mode='POSE')
    for c in clip_names:
        if c in CLIPS:
            CLIPS[c](arm)
    bpy.ops.object.mode_set(mode='OBJECT')
    bpy.ops.object.select_all(action='SELECT')
    out = os.path.join(outdir, "CHAR_Base_%s.glb" % profile.capitalize())
    os.makedirs(outdir, exist_ok=True)
    bpy.ops.export_scene.gltf(filepath=out, export_format='GLB', export_animations=True,
                              export_animation_mode='ACTIONS', export_skins=True)
    print("RIG", profile, "clips=", clip_names, "->", os.path.basename(out))

if __name__ == "__main__":
    outdir = _arg("--out", "assets/generated")
    clips = _arg("--clips", "Idle").split(",")
    profiles = _arg("--profiles", "slim,average,broad").split(",")
    for p in profiles:
        build_profile(p, clips, outdir)
    print("DONE profiles=", profiles)
