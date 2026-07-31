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

# right-arm carry pose shared by ServeCarry (standing) and WalkCarry (walking) so the tray
# sits in the same place in both. Firmer curl so the fingers wrap the tray edge.
SERVE_ARM = {"upperarm_r": (42, 0, 12), "lowerarm_r": (0, 0, -95)}
SERVE_GRIP = 27

def author_pinned_walk(arm, name, deltas, base_walk="Walk"):
    """Walk with the given bones PINNED to (Idle-pose + delta) while legs/torso keep the walk
    motion. Bakes every bone per frame. Used for one-handed WalkCarry and two-handed TubCarry."""
    idle = _find_action("Idle"); walk = _find_action(base_walk)
    if idle is None or walk is None:
        print("WARN pinned_walk missing base", base_walk); return
    if arm.animation_data is None:
        arm.animation_data_create()
    arm.animation_data.action = idle
    bpy.context.scene.frame_set(int(idle.frame_range[0]) + 3); bpy.context.view_layer.update()
    fixed = {}
    for b, delta in deltas.items():
        if b in arm.pose.bones:
            dm = Euler([math.radians(x) for x in delta], 'XYZ').to_matrix().to_4x4()
            fixed[b] = arm.pose.bones[b].matrix_basis.copy() @ dm
    f0 = int(walk.frame_range[0]); f1 = int(walk.frame_range[1])
    new = bpy.data.actions.new(name)
    for f in range(f0, f1 + 1):
        arm.animation_data.action = walk
        bpy.context.scene.frame_set(f); bpy.context.view_layer.update()
        pose = {pb.name: pb.matrix_basis.copy() for pb in arm.pose.bones}
        for b, m in fixed.items():
            pose[b] = m
        arm.animation_data.action = new
        for pb in arm.pose.bones:
            pb.rotation_mode = 'QUATERNION'; pb.matrix_basis = pose[pb.name]
            pb.keyframe_insert("rotation_quaternion", frame=f)
            if pb.name in ("root", "pelvis"):
                pb.keyframe_insert("location", frame=f)
    return new

def author_walkcarry(arm):
    d = dict(SERVE_ARM); d.update(_fingers_curl(SERVE_GRIP))
    author_pinned_walk(arm, "WalkCarry", d)

# two-handed bus-tub hold: upper arms stay low, elbows bend so both forearms point FORWARD at
# waist height and the hands meet in front (no outward/upward spread).
TUB_ARMS = {"upperarm_r": (16, 0, 0), "lowerarm_r": (0, 0, -80),
            "upperarm_l": (16, 0, 0), "lowerarm_l": (0, 0, 80), "spine_02": (6, 0, 0)}

def _tub_grip():
    d = dict(TUB_ARMS)
    d.update(_fingers_curl(30))
    for fn in ("index", "middle", "ring", "pinky"):
        for seg in ("01", "02", "03"):
            d["%s_%s_l" % (fn, seg)] = (0, 0, 30)
    d["thumb_01_l"] = (0, 15, 15); d["thumb_02_l"] = (0, 15, 0)
    return d

def add_action_clips(arm, role):
    if role in ("server", "cook"):
        # standing carry: right forearm swings forward, elbow bends, fingers curl to grip.
        # Server carries a TRAY on a supporting hand (fingers wrap the edge); cook grips a
        # cylindrical TOOL in a closed fist (tight curl around a handle).
        if role == "server":
            grip = _fingers_curl(SERVE_GRIP)
            specs = {"upperarm_r": [(1, SERVE_ARM["upperarm_r"]), (48, SERVE_ARM["upperarm_r"])],
                     "lowerarm_r": [(1, SERVE_ARM["lowerarm_r"]), (48, SERVE_ARM["lowerarm_r"])],
                     "spine_02": [(1, (3, 0, 0)), (48, (3, 0, 0))]}
        else:
            grip = _fingers_curl(48)  # closed fist around a tool handle
            specs = {"upperarm_r": [(1, (52, 0, 0)), (48, (52, 0, 0))],
                     "lowerarm_r": [(1, (0, 0, -84)), (48, (0, 0, -84))],
                     "spine_02": [(1, (5, 0, 0)), (48, (5, 0, 0))]}
        for b, r in grip.items():
            specs[b] = [(1, r), (48, r)]
        author_from(arm, "ServeCarry" if role == "server" else "CookHold", "Idle", specs)
        if role == "server":
            author_walkcarry(arm)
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
    if role == "host":
        # CheckList / podium-idle: both hands together in front holding a clipboard, head down
        # CheckList / podium-idle: left forearm up holding a clipboard at chest, head down to read;
        # right arm relaxed. One-handed hold reads cleanly and avoids the both-hands-center problem.
        checklist = {"upperarm_l": [(1, (30, 0, 6)), (48, (30, 0, 6))],
                     "lowerarm_l": [(1, (0, 0, 96)), (48, (0, 0, 96))],
                     "Head": [(1, (26, 0, 0)), (48, (26, 0, 0))]}
        for fn in ("index", "middle", "ring", "pinky"):
            for seg in ("01", "02", "03"):
                checklist["%s_%s_l" % (fn, seg)] = [(1, (0, 0, 26)), (48, (0, 0, 26))]
        author_from(arm, "CheckList", "Idle", checklist)
        # Greet: right arm opens outward/up in welcome, slight forward lean
        author_from(arm, "Greet", "Idle", {
            "upperarm_r": [(1, (0, 0, 0)), (14, (58, 0, -46)), (40, (58, 0, -46)), (54, (0, 0, 0))],
            "lowerarm_r": [(1, (0, 0, -10)), (14, (0, 0, -34)), (40, (0, 0, -34)), (54, (0, 0, -10))],
            "spine_02": [(1, (0, 0, 0)), (14, (8, 0, 0)), (54, (0, 0, 0))]})
        # GestureDining: right arm sweeps out to the side, presenting the dining room
        author_from(arm, "GestureDining", "Idle", {
            "upperarm_r": [(1, (0, 0, 0)), (18, (26, 0, -74)), (46, (26, 0, -74)), (60, (0, 0, 0))],
            "lowerarm_r": [(1, (0, 0, -10)), (18, (0, 0, -14)), (46, (0, 0, -14)), (60, (0, 0, -10))],
            "Head": [(1, (0, 0, 0)), (18, (0, 0, -12)), (46, (0, 0, -12)), (60, (0, 0, 0))]})
        # Apologetic: both forearms rise, palms out, head tilt (delay/queue acknowledgement)
        author_from(arm, "Apologetic", "Idle", {
            "upperarm_l": [(1, (0, 0, 0)), (24, (24, 0, 40)), (60, (24, 0, 40))],
            "lowerarm_l": [(1, (0, 0, 10)), (24, (0, 0, 78)), (60, (0, 0, 78))],
            "upperarm_r": [(1, (0, 0, 0)), (24, (24, 0, -40)), (60, (24, 0, -40))],
            "lowerarm_r": [(1, (0, 0, -10)), (24, (0, 0, -78)), (60, (0, 0, -78))],
            "Head": [(1, (0, 0, 0)), (24, (0, 0, 14)), (60, (0, 0, 14))]})
    if role == "busser":
        # TubHold (standing) + TubCarry (walking) — both hands under a bus tub in front
        author_from(arm, "TubHold", "Idle", {b: [(1, v), (48, v)] for b, v in _tub_grip().items()})
        author_pinned_walk(arm, "TubCarry", _tub_grip())
        # Wipe: lean over the table, right hand flat, sweeping side-to-side on the surface
        wg = _fingers_curl(14)
        wipe = {"spine_02": [(1, (26, 0, 0)), (16, (26, 0, 0)), (32, (26, 0, 0))],
                "upperarm_r": [(1, (82, 0, 6)), (16, (82, 0, 22)), (32, (82, 0, 6))],
                "lowerarm_r": [(1, (0, 0, -34)), (16, (0, 0, -30)), (32, (0, 0, -34))],
                "Head": [(1, (24, 0, 0)), (16, (24, 0, 0)), (32, (24, 0, 0))]}
        for b, r in wg.items():
            wipe[b] = [(1, r), (16, r), (32, r)]
        author_from(arm, "Wipe", "Idle", wipe)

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
    # ---- garment (remediation): a body-HUGGING shirt that wraps shoulders + connects to the
    # arms via short skinned sleeves, instead of a wide flat floating slab with bare shoulders.
    garment_key = {"cook": "chef_white", "host": "plaster_cream", "busser": "busser_green"}.get(role, top_key)
    gm = k.mat("MAT_Garment", garment_key, 0.6)
    clothes = []
    # torso: hip(0.155) -> chest(0.185) taper, hugs the ~0.18 body; extends down to the
    # trouser waist (0.92) so there is no bare-midriff gap; smooth-shaded
    clothes.append(k.cyl("torso", 0.16, 0.62, (0, 0.005, 0.86), gm, base=True, verts=24, r2=0.185))
    # rounded shoulder caps + short sleeves (skinned -> deform with the arms)
    for s in (-1, 1):
        clothes.append(k.sphere("shoulder", 0.095, (s * 0.185, 0.03, 1.452), gm))
        sl = k.cyl("sleeve", 0.084, 0.20, (s * 0.27, 0.055, 1.44), gm, verts=14)
        sl.rotation_euler = (0, math.radians(90), 0)   # lay the sleeve along the T-pose arm (X)
        clothes.append(sl)
    # neckline / collar ring
    ck = "chef_white" if role == "cook" else "plaster_cream"
    clothes.append(k.cyl("collar", 0.115, 0.055, (0, 0.01, 1.45), k.mat("MAT_Collar", ck, 0.7), base=True, verts=20, r2=0.10))
    # crew aprons / role garments over the torso
    if role == "server":
        clothes.append(k.box("apron", (0.24, 0.03, 0.42), (0, 0.155, 0.98), k.mat("MAT_Apron", "apron_white", 0.85), bevel=0.02))
    elif role == "cook":
        clothes.append(k.box("apron", (0.24, 0.03, 0.40), (0, 0.155, 0.96), k.mat("MAT_Apron", "apron_white", 0.85), bevel=0.02))
    elif role == "host":
        # formal navy VEST over the white shirt (clearly larger than the shirt so it reads as a
        # vest, chest->waist) + a contrasting placket/tie accent down the front
        clothes.append(k.cyl("vest", 0.188, 0.44, (0, 0.006, 0.92), k.mat("MAT_Vest", "deep_blue", 0.5), base=True, verts=24, r2=0.202))
        clothes.append(k.box("placket", (0.034, 0.02, 0.34), (0, 0.205, 1.05), k.mat("MAT_Tie", "terracotta", 0.5)))
    elif role == "busser":
        # utility apron: darker + longer (waist to mid-thigh), distinct from crew white
        clothes.append(k.box("apron", (0.27, 0.03, 0.54), (0, 0.165, 0.84), k.mat("MAT_Apron", "charcoal", 0.85), bevel=0.02))
        # rolled-sleeve cuffs (contrasting band at the sleeve ends)
        for s in (-1, 1):
            cuff = k.cyl("cuff", 0.089, 0.055, (s * 0.355, 0.055, 1.44), k.mat("MAT_Cuff", "plaster_cream", 0.6), verts=14)
            cuff.rotation_euler = (0, math.radians(90), 0)
            clothes.append(cuff)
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
