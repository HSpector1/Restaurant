"""V0 HYBRID character — Quaternius UAL CC0 rig/skin/clips + CUSTOM restaurant identity.
blender --background --python tools/blender/build_hybrid.py -- --ual PATH --out DIR
    --role server|cook|customer --body average|slim|broad --skin skin_1 --hair hair_dark
    --palette blue|green|red|... [--lod 0.55] [--outfit a|b]

Keeps the UAL mesh + 65-bone skeleton + 43 clips, adds custom clothing/hair/headwear/face SKINNED
or bone-parented to the same armature, authors grip + seated-action clips, optional decimated LOD1.
Only the CUSTOMIZED derivative is committed; the raw UAL stays git-ignored (CC0)."""
import bpy, sys, os, math
from mathutils import Euler
sys.path.append(os.path.dirname(os.path.abspath(__file__)))
import _bkit as k

PALETTES = {"blue": "server_blue", "teal": "host_teal", "green": "busser_green",
            "red": "terracotta", "sand": "cust_warm", "plum": "deep_blue", "olive": "muted_green"}

def _arg(flag, default):
    a = sys.argv
    if "--" in a:
        r = a[a.index("--") + 1:]
        for i, x in enumerate(r):
            if x == flag and i + 1 < len(r):
                return r[i + 1]
    return default

def import_ual(path):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=path)
    arm = next(o for o in bpy.data.objects if o.type == 'ARMATURE')
    meshes = [o for o in bpy.data.objects if o.type == 'MESH']
    return arm, meshes

def set_mat(obj, key, rough=0.6):
    obj.data.materials.clear(); obj.data.materials.append(k.mat("MAT_" + str(key), key, rough))

def skin(mesh, arm):
    bpy.ops.object.select_all(action='DESELECT')
    mesh.select_set(True); arm.select_set(True)
    bpy.context.view_layer.objects.active = arm
    bpy.ops.object.parent_set(type='ARMATURE_AUTO')

def bone_parent(mesh, arm, bone):
    mesh.parent = arm; mesh.parent_type = 'BONE'; mesh.parent_bone = bone
    mesh.matrix_parent_inverse = (arm.matrix_world @ arm.pose.bones[bone].matrix).inverted()

# ---- grip + seated clip authoring -----------------------------------------
# Approach: DUPLICATE a clean UAL clip (Idle for standing carry, Sitting_Idle for
# seated actions) and override ONLY the acting bones as a delta ON TOP of the sampled
# base pose. This inherits natural arms/legs/pelvis from the UAL clip so an authored
# clip never falls back to the T-pose rest, and seated clips keep the clean sit.

def _find_action(sub):
    s = sub.lower()
    for a in bpy.data.actions:  # prefer exact or "<name>_Loop" before any substring hit
        if a.name.lower() == s or a.name.lower() == s + "_loop":
            return a
    for a in bpy.data.actions:
        if s in a.name.lower():
            return a
    return None

def _fingers_curl(deg):
    d = {}
    for fn in ("index", "middle", "ring", "pinky"):
        for seg in ("01", "02", "03"):
            d["%s_%s_r" % (fn, seg)] = (0, 0, -deg)
    d["thumb_01_r"] = (0, -deg * 0.5, -18); d["thumb_02_r"] = (0, -deg * 0.5, 0)
    return d

def author_from(arm, name, base_sub, specs):
    """specs: {bone: [(frame, (dx,dy,dz)deg), ...]} — deltas onto the sampled base pose.
    Samples the clean base clip's pose once, holds ALL bones at it (frame 1..length),
    then overlays the acting-bone deltas. No fcurve surgery (Blender-5 slotted-action safe)."""
    base = _find_action(base_sub)
    if base is None:
        print("WARN no base clip", base_sub); return
    if arm.animation_data is None:
        arm.animation_data_create()
    arm.animation_data.action = base
    bpy.context.scene.frame_set(int(base.frame_range[0]) + 3)
    bpy.context.view_layer.update()
    basep = {pb.name: pb.matrix_basis.copy() for pb in arm.pose.bones}
    length = max(f for keys in specs.values() for f, _ in keys)
    new = bpy.data.actions.new(name); arm.animation_data.action = new
    # hold every bone at the clean base pose at both ends (defines range + natural rest)
    for pb in arm.pose.bones:
        pb.rotation_mode = 'QUATERNION'
        for f in (1, length):
            pb.matrix_basis = basep[pb.name]
            pb.keyframe_insert("rotation_quaternion", frame=f)
            if pb.name in ("root", "pelvis"):
                pb.keyframe_insert("location", frame=f)
    # overlay acting-bone deltas (overwrites the hold keys at those frames)
    for b, keys in specs.items():
        if b not in basep:
            continue
        pb = arm.pose.bones[b]
        for f, delta in keys:
            dm = Euler([math.radians(x) for x in delta], 'XYZ').to_matrix().to_4x4()
            pb.matrix_basis = basep[b] @ dm
            pb.keyframe_insert("rotation_quaternion", frame=f)
    return new

def add_action_clips(arm, role):
    if role in ("server", "cook"):
        # standing carry: right forearm swings forward, elbow bends, fingers curl to grip.
        # Server carries a TRAY on a cupped/supporting hand (light curl); cook grips a
        # cylindrical TOOL in a closed fist (tight curl around a handle).
        if role == "server":
            grip = _fingers_curl(18)  # cupped support under a flat tray
            specs = {"upperarm_r": [(1, (62, 0, 4)), (48, (62, 0, 4))],
                     "lowerarm_r": [(1, (0, 0, -70)), (48, (0, 0, -70))],
                     "spine_02": [(1, (3, 0, 0)), (48, (3, 0, 0))]}
        else:
            grip = _fingers_curl(48)  # closed fist around a tool handle
            specs = {"upperarm_r": [(1, (52, 0, 0)), (48, (52, 0, 0))],
                     "lowerarm_r": [(1, (0, 0, -84)), (48, (0, 0, -84))],
                     "spine_02": [(1, (5, 0, 0)), (48, (5, 0, 0))]}
        for b, r in grip.items():
            specs[b] = [(1, r), (48, r)]
        author_from(arm, "ServeCarry" if role == "server" else "CookHold", "Idle", specs)
    if role == "customer":
        grip = _fingers_curl(34)
        # Eat: seated; right hand rises all the way TO THE MOUTH, holds, returns. Peak early
        # (frame 10) and held to 30 so an overview snapshot catches hand-at-mouth, fingers curled.
        eat = {"upperarm_r": [(1, (0, 0, 0)), (10, (40, 0, -40)), (30, (40, 0, -40)), (40, (0, 0, 0))],
               "lowerarm_r": [(1, (0, 0, -20)), (10, (0, 0, -142)), (30, (0, 0, -142)), (40, (0, 0, -20))],
               "Head": [(1, (0, 0, 0)), (10, (20, 0, 0)), (30, (20, 0, 0)), (40, (0, 0, 0))]}
        for b, r in grip.items():
            eat[b] = [(1, r), (10, r), (30, r), (40, r)]
        author_from(arm, "Eat", "Sitting_Idle", eat)
        # Impatient: seated, forearms FOLDED/CROSSED over the chest + head cants down —
        # distinct from SeekAttention's single raised open arm (avoids the outward-arm collision).
        author_from(arm, "Impatient", "Sitting_Idle", {
            "upperarm_l": [(1, (0, 0, 0)), (24, (30, 0, 16)), (60, (30, 0, 16))],
            "lowerarm_l": [(1, (0, 0, 22)), (24, (0, 62, 96)), (60, (0, 62, 96))],
            "upperarm_r": [(1, (0, 0, 0)), (24, (30, 0, -16)), (60, (30, 0, -16))],
            "lowerarm_r": [(1, (0, 0, -22)), (24, (0, -62, -96)), (60, (0, -62, -96))],
            "Head": [(1, (0, 0, 0)), (30, (16, 0, 6)), (60, (16, 0, 6))]})
        # SeekAttention: seated, right arm raises high and holds (hail a server)
        author_from(arm, "SeekAttention", "Sitting_Idle", {
            "upperarm_r": [(1, (0, 0, 0)), (16, (128, 0, -10)), (44, (128, 0, -10)), (60, (0, 0, 0))],
            "lowerarm_r": [(1, (0, 0, -20)), (16, (0, 0, -8)), (44, (0, 0, -8)), (60, (0, 0, -20))]})

def add_lod(body, ratio):
    m = body.modifiers.new("dec", 'DECIMATE'); m.ratio = ratio
    bpy.context.view_layer.objects.active = body
    bpy.ops.object.modifier_apply(modifier=m.name)

def build(role, body, skin_key, hair_key, palette, ual, outdir, lod, outfit, name_override="", trouser="auto"):
    arm, meshes = import_ual(ual)
    body_mesh = max(meshes, key=lambda o: len(o.data.vertices))
    headb = "Head"
    for m in meshes:
        set_mat(m, skin_key, 0.55)
    scale = {"slim": 0.94, "average": 1.0, "broad": 1.10}[body]
    for m in meshes:
        m.scale = (scale, scale, 1.0)
    top_key = PALETTES.get(palette, "server_blue")
    clothes = []
    if role == "server":
        clothes += [k.cyl("top", 0.20, 0.40, (0, 0, 1.26), k.mat("MAT_Top", top_key, 0.7), verts=20, r2=0.17),
                    k.box("apron", (0.30, 0.03, 0.46), (0, 0.16, 0.98), k.mat("MAT_Apron", "apron_white", 0.85), bevel=0.02)]
    elif role == "cook":
        clothes += [k.cyl("coat", 0.21, 0.44, (0, 0, 1.28), k.mat("MAT_Coat", "chef_white", 0.7), verts=20, r2=0.18),
                    k.box("apron", (0.30, 0.03, 0.44), (0, 0.16, 0.94), k.mat("MAT_Apron", "apron_white", 0.85), bevel=0.02)]
    else:  # customer — casual: a jacket/tee (wider, no apron) + collar, distinct silhouette
        base = "a" if outfit == "a" else "b"
        clothes += [k.cyl("jacket", 0.225, 0.46, (0, 0, 1.24), k.mat("MAT_Jkt", top_key, 0.65), verts=20, r2=0.2)]
        if base == "a":
            clothes += [k.cyl("collar", 0.14, 0.08, (0, 0, 1.46), k.mat("MAT_Collar", "plaster_cream", 0.7), verts=16)]
    # trousers per leg (skinned; bend with knees) — span ankle(0.1) to hip(0.92)
    tkey = trouser if trouser != "auto" else ("charcoal" if role != "customer" else "wood_oak")
    for s in (-1, 1):
        clothes.append(k.cyl("trouser", 0.095, 0.82, (s * 0.11, 0, 0.1), k.mat("MAT_Trouser", tkey, 0.8), base=True, verts=12, r2=0.075))
    # shoes
    for s in (-1, 1):
        clothes.append(k.box("shoe", (0.13, 0.26, 0.09), (s * 0.11, 0.06, 0.045), k.mat("MAT_Shoe", "black_iron", 0.5), bevel=0.02))
    for c in clothes:
        skin(c, arm)
    # face: eyes + nose + mouth (rigid on head)
    for s in (-1, 1):
        e = k.sphere("eye", 0.022, (s * 0.05, 0.125, 1.66), k.mat("MAT_Eye", "charcoal", 0.4)); bone_parent(e, arm, headb)
    nose = k.box("nose", (0.03, 0.05, 0.04), (0, 0.14, 1.63), k.mat("MAT_Skin_" + str(skin_key), skin_key, 0.55)); bone_parent(nose, arm, headb)
    mw = 0.075 if outfit == "b" else 0.055
    mouth = k.box("mouth", (mw, 0.02, 0.015), (0, 0.13, 1.585), k.mat("MAT_Mouth", "terracotta", 0.6)); bone_parent(mouth, arm, headb)
    if outfit == "b":  # face variant B: visible brows
        for s in (-1, 1):
            br = k.box("brow", (0.045, 0.02, 0.014), (s * 0.05, 0.135, 1.70), k.mat("MAT_Hair", hair_key, 0.85)); bone_parent(br, arm, headb)
    # hair / headwear
    if role == "cook":
        band = k.cyl("toqueband", 0.135, 0.09, (0, 0, 1.74), k.mat("MAT_Toque", "chef_white", 0.8), verts=20); bone_parent(band, arm, headb)
        puff = k.sphere("toquepuff", 0.15, (0, 0, 1.84), k.mat("MAT_Toque", "chef_white", 0.8), squash=0.7); bone_parent(puff, arm, headb)
    else:
        hair = k.sphere("hair", 0.15, (0, -0.015, 1.70), k.mat("MAT_Hair", hair_key, 0.85), squash=0.72); bone_parent(hair, arm, headb)
        if role == "customer" and hair_key == "hair_light":
            cap = k.cyl("cap", 0.15, 0.07, (0, 0.02, 1.75), k.mat("MAT_Cap", top_key, 0.7), verts=16); bone_parent(cap, arm, headb)
    # author grip + seated action clips
    add_action_clips(arm, role)
    # optional LOD
    suffix = ""
    if lod > 0:
        add_lod(body_mesh, lod); suffix = "_LOD1"
    bpy.ops.object.select_all(action='SELECT')
    name = name_override if name_override else "CHAR_Hybrid_%s_%s%s" % (role.capitalize(), body.capitalize(), suffix)
    out = os.path.join(outdir, name + ".glb"); os.makedirs(outdir, exist_ok=True)
    bpy.ops.export_scene.gltf(filepath=out, export_format='GLB', export_animations=True,
                              export_animation_mode='ACTIONS', export_skins=True)
    print("HYBRID", name, "-> ", os.path.basename(out))

if __name__ == "__main__":
    ual = _arg("--ual", "visual/RestaurantVisualSandbox/placeholders/_assetlab/UAL1_Standard.glb")
    outdir = _arg("--out", "visual/RestaurantVisualSandbox/assets/generated")
    build(_arg("--role", "server"), _arg("--body", "average"), _arg("--skin", "skin_1"),
          _arg("--hair", "hair_dark"), _arg("--palette", "blue"), ual, outdir,
          float(_arg("--lod", "0")), _arg("--outfit", "a"), _arg("--name", ""), _arg("--trouser", "auto"))
    print("DONE")
