"""V0 HYBRID character — Quaternius UAL CC0 rig/skin/clips + CUSTOM restaurant identity.
blender --background --python tools/blender/build_hybrid.py -- --ual PATH --out DIR [--role server|cook] [--body average|slim|broad] [--skin skin_1] [--hair hair_dark]

Keeps the UAL mesh + 65-bone skeleton + 43 clips UNTOUCHED (clean deformation), and adds custom
clothing/hair/headwear meshes skinned to the same armature + a custom palette. Only the CUSTOMIZED
derivative GLB is committed; the raw UAL stays git-ignored (CC0, may be redistributed regardless).
"""
import bpy, sys, os, math
sys.path.append(os.path.dirname(os.path.abspath(__file__)))
import _bkit as k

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

def import_ual(path):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=path)
    arm = next((o for o in bpy.data.objects if o.type == 'ARMATURE'), None)
    meshes = [o for o in bpy.data.objects if o.type == 'MESH']
    return arm, meshes

def bone_names(arm):
    return [b.name for b in arm.data.bones]

def set_mat(obj, key, rough=0.7):
    obj.data.materials.clear()
    obj.data.materials.append(k.mat("MAT_" + str(key), key, rough))

def cloth_box(name, size, loc, key, bevel=0.03):
    o = k.box(name, size, loc, k.mat("MAT_" + key, key, 0.75), bevel=bevel)
    return o

def skin(mesh, arm):
    bpy.ops.object.select_all(action='DESELECT')
    mesh.select_set(True); arm.select_set(True)
    bpy.context.view_layer.objects.active = arm
    bpy.ops.object.parent_set(type='ARMATURE_AUTO')

def bone_parent(mesh, arm, bone):
    mesh.parent = arm; mesh.parent_type = 'BONE'; mesh.parent_bone = bone
    mesh.matrix_parent_inverse = (arm.matrix_world @ arm.pose.bones[bone].matrix).inverted()

def pick_bone(names, *cands):
    low = {n.lower(): n for n in names}
    for c in cands:
        for ln, n in low.items():
            if c in ln:
                return n
    return names[0]

def build(role, body, skin_key, hair_key, ual, outdir):
    arm, meshes = import_ual(ual)
    names = bone_names(arm)
    headb = pick_bone(names, "head")
    # recolor UAL body to a skin tone
    for m in meshes:
        set_mat(m, skin_key, 0.55)
    # optional silhouette scale (small, deformation-safe)
    scale = {"slim": 0.94, "average": 1.0, "broad": 1.08}[body]
    for m in meshes:
        m.scale = (scale, scale, 1.0)
    # ---- custom clothing: shaped to hug the body, SKINNED so it deforms with the rig ----
    top_key = "server_blue" if role == "server" else "chef_white"
    clothes = []
    # torso top: tapered (chest wider than waist) to hug the body, sleeves as short cones
    clothes.append(k.cyl("torsoTop", 0.20, 0.34, (0, 0, 1.28), k.mat("MAT_Top", top_key, 0.7), base=False, verts=20, r2=0.17))
    for s in (-1, 1):
        clothes.append(k.cyl("sleeve", 0.075, 0.20, (s * 0.22, 0, 1.34), k.mat("MAT_Top", top_key, 0.7), verts=12, r2=0.07))
    # apron panel (thin, front)
    clothes.append(k.box("apron", (0.30, 0.03, 0.44), (0, 0.16, 0.98), k.mat("MAT_Apron", "apron_white", 0.85), bevel=0.02))
    # trousers: one tube PER LEG so they bend with the knees (not a skirt)
    for s in (-1, 1):
        clothes.append(k.cyl("trouser", 0.085, 0.86, (s * 0.11, 0, 0.5), k.mat("MAT_Trouser", "charcoal", 0.8), base=True, verts=12, r2=0.07))
    for c in clothes:
        skin(c, arm)
    # face: two eyes (rigid, on the head bone) so it isn't blank
    for s in (-1, 1):
        eye = k.sphere("eye", 0.022, (s * 0.05, 0.125, 1.66), k.mat("MAT_Eye", "charcoal", 0.4))
        bone_parent(eye, arm, headb)
    # hair + headwear (rigid, bone-parented to head)
    if role == "cook":
        band = k.cyl("toque_band", 0.135, 0.09, (0, 0, 1.74), k.mat("MAT_Toque", "chef_white", 0.8), verts=20)
        bone_parent(band, arm, headb)
        puff = k.sphere("toque_puff", 0.15, (0, 0, 1.84), k.mat("MAT_Toque", "chef_white", 0.8), squash=0.7)
        bone_parent(puff, arm, headb)
    else:
        hair = k.sphere("hair", 0.15, (0, -0.015, 1.70), k.mat("MAT_Hair", hair_key, 0.85), squash=0.7)
        bone_parent(hair, arm, headb)
    # ---- export the customized derivative ----
    bpy.ops.object.select_all(action='SELECT')
    name = "CHAR_Hybrid_%s_%s" % (role.capitalize(), body.capitalize())
    out = os.path.join(outdir, name + ".glb")
    os.makedirs(outdir, exist_ok=True)
    bpy.ops.export_scene.gltf(filepath=out, export_format='GLB', export_animations=True,
                              export_animation_mode='ACTIONS', export_skins=True)
    print("HYBRID", name, "head_bone=", headb, "bones=", len(names), "-> ", os.path.basename(out))
    return out

if __name__ == "__main__":
    ual = _arg("--ual", "visual/RestaurantVisualSandbox/placeholders/_assetlab/UAL1_Standard.glb")
    outdir = _arg("--out", "visual/RestaurantVisualSandbox/assets/generated")
    role = _arg("--role", "server"); body = _arg("--body", "average")
    build(role, body, _arg("--skin", "skin_1"), _arg("--hair", "hair_dark"), ual, outdir)
    print("DONE")
