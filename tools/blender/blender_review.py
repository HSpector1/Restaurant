"""Loop-4 Blender evidence: neutral clay render, skeleton-dots view, weight visualization.
blender --background --python tools/blender/blender_review.py -- --glb PATH --outdir DIR"""
import bpy, sys, os, math
from mathutils import Vector

def _arg(flag, default):
    a = sys.argv
    if "--" in a:
        r = a[a.index("--") + 1:]
        for i, x in enumerate(r):
            if x == flag and i + 1 < len(r):
                return r[i + 1]
    return default

glb = _arg("--glb", "visual/RestaurantVisualSandbox/assets/generated/CHAR_Hybrid_Cook_Average.glb")
outdir = _arg("--outdir", "reports/visual/v0-animation-correction/iteration-04")
os.makedirs(outdir, exist_ok=True)

def setup_scene():
    sc = bpy.context.scene
    sc.render.engine = 'BLENDER_WORKBENCH'
    sc.render.resolution_x = 900; sc.render.resolution_y = 1100
    sc.render.film_transparent = False
    sc.world = bpy.data.worlds.new("W"); sc.world.use_nodes = True
    sc.world.node_tree.nodes["Background"].inputs[0].default_value = (0.11, 0.12, 0.14, 1)
    # camera
    cam_data = bpy.data.cameras.new("cam"); cam = bpy.data.objects.new("cam", cam_data)
    sc.collection.objects.link(cam); sc.camera = cam
    cam.location = (2.2, -2.8, 1.15); cam.rotation_euler = (math.radians(78), 0, math.radians(38))
    return sc

def render(path):
    bpy.context.scene.render.filepath = path
    bpy.ops.render.render(write_still=True)
    print("RENDER", os.path.basename(path))

# ---- 1. neutral clay ----
bpy.ops.wm.read_factory_settings(use_empty=True)
sc = setup_scene()
bpy.ops.import_scene.gltf(filepath=glb)
sc.display.shading.light = 'STUDIO'
sc.display.shading.color_type = 'SINGLE'
sc.display.shading.single_color = (0.8, 0.78, 0.74)
sc.display.shading.show_shadows = True
render(os.path.join(outdir, "blender-neutral.png"))

# ---- 2. skeleton-dots (spheres at each bone head+tail) ----
arm = next((o for o in bpy.data.objects if o.type == 'ARMATURE'), None)
if arm:
    for m in [o for o in bpy.data.objects if o.type == 'MESH']:
        m.hide_render = True
    matj = bpy.data.materials.new("joint"); matj.diffuse_color = (1.0, 0.5, 0.15, 1)
    for b in arm.data.bones:
        for pt in (b.head_local, b.tail_local):
            w = arm.matrix_world @ pt
            bpy.ops.mesh.primitive_ico_sphere_add(radius=0.018, subdivisions=1, location=w)
            bpy.context.active_object.data.materials.append(matj)
    # thin bone segments
    matb = bpy.data.materials.new("boneseg"); matb.diffuse_color = (0.6, 0.8, 1.0, 1)
    sc.display.shading.color_type = 'OBJECT'
    render(os.path.join(outdir, "blender-skeleton.png"))
    for m in [o for o in bpy.data.objects if o.type == 'MESH' and 'sphere' not in o.name.lower() and 'Ico' not in o.name]:
        m.hide_render = False

# ---- 3. weight visualization: colour the body by a bone's weights ----
bpy.ops.wm.read_factory_settings(use_empty=True)
sc = setup_scene()
bpy.ops.import_scene.gltf(filepath=glb)
body = max((o for o in bpy.data.objects if o.type == 'MESH'), key=lambda o: len(o.data.vertices))
target = None
for cand in ("upperleg_l", "thigh_l", "upperarm_l", "spine_02", "hips", "pelvis"):
    if cand in [g.name for g in body.vertex_groups]:
        target = body.vertex_groups[cand]; break
if target:
    col = body.data.color_attributes.new(name="w", type='FLOAT_COLOR', domain='POINT')
    for v in body.data.vertices:
        wt = 0.0
        for g in v.groups:
            if g.group == target.index:
                wt = g.weight
        # blue(0) -> red(1)
        col.data[v.index].color = (wt, 0.15, 1.0 - wt, 1.0)
    for m in [o for o in bpy.data.objects if o.type == 'MESH' and o != body]:
        m.hide_render = True
    sc.display.shading.light = 'FLAT'
    sc.display.shading.color_type = 'VERTEX'
    render(os.path.join(outdir, "blender-weights-%s.png" % target.name))
    print("WEIGHTVIZ bone=", target.name)
print("DONE")
