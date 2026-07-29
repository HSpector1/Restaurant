"""Shared Blender-generation helpers for the V0 visual correction kit.

Deterministic, procedural, headless. 1 Blender metre = 1 Godot unit = 1 real metre.
Each builder resets the scene per piece and exports one joined mesh as a GLB so every
kit piece is a clean, individually-instanceable asset with its origin at floor contact.

Run under Blender 5.2:  blender --background --python tools/blender/build_*.py -- --out DIR
"""
import bpy, sys, os, math

# ---- warm stylized palette (VISUAL-STYLE-GUIDE) ---------------------------
PALETTE = {
    "wood_oak":      (0.42, 0.26, 0.14),
    "wood_light":    (0.60, 0.42, 0.24),
    "wood_floor":    (0.38, 0.24, 0.15),
    "plaster_cream": (0.88, 0.82, 0.70),
    "plaster_wall":  (0.80, 0.74, 0.63),
    "muted_green":   (0.24, 0.40, 0.33),
    "deep_blue":     (0.16, 0.22, 0.34),
    "charcoal":      (0.17, 0.18, 0.21),
    "steel":         (0.66, 0.68, 0.72),
    "steel_dark":    (0.32, 0.34, 0.38),
    "terracotta":    (0.66, 0.36, 0.25),
    "tile_warm":     (0.74, 0.68, 0.58),
    "white_cloth":   (0.90, 0.89, 0.84),
    "black_iron":    (0.10, 0.10, 0.12),
    "brass":         (0.74, 0.57, 0.28),
    "glass":         (0.70, 0.82, 0.85),
    "leaf_green":    (0.22, 0.46, 0.26),
    # skin + clothing for characters
    "skin_1": (0.86, 0.66, 0.52), "skin_2": (0.70, 0.50, 0.36),
    "skin_3": (0.52, 0.36, 0.26), "skin_4": (0.92, 0.76, 0.64),
    "apron_white": (0.92, 0.91, 0.87), "chef_white": (0.94, 0.94, 0.92),
    "server_blue": (0.20, 0.34, 0.56), "host_teal": (0.16, 0.46, 0.46),
    "busser_green": (0.24, 0.44, 0.30), "cust_warm": (0.72, 0.52, 0.40),
    "hair_dark": (0.12, 0.10, 0.10), "hair_brown": (0.30, 0.20, 0.12),
    "hair_light": (0.55, 0.42, 0.26),
}

def reset():
    bpy.ops.wm.read_factory_settings(use_empty=True)

def mat(name, key, rough=0.7, metal=0.0, emit=None, emit_str=2.0, alpha=1.0):
    rgb = PALETTE.get(key, key) if isinstance(key, str) else key
    m = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    m.use_nodes = True
    b = m.node_tree.nodes.get("Principled BSDF")
    b.inputs["Base Color"].default_value = (rgb[0], rgb[1], rgb[2], alpha)
    b.inputs["Roughness"].default_value = rough
    b.inputs["Metallic"].default_value = metal
    if alpha < 1.0:
        b.inputs["Alpha"].default_value = alpha
        m.blend_method = 'BLEND' if hasattr(m, 'blend_method') else m.blend_method
    if emit is not None:
        e = PALETTE.get(emit, emit) if isinstance(emit, str) else emit
        b.inputs["Emission Color"].default_value = (e[0], e[1], e[2], 1)
        b.inputs["Emission Strength"].default_value = emit_str
    return m

def _apply(o):
    bpy.context.view_layer.objects.active = o
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)

def box(name, size, loc=(0, 0, 0), material=None, bevel=0.0, seg=2, base=False):
    z = loc[2] + (size[2] * 0.5 if base else 0.0)
    bpy.ops.mesh.primitive_cube_add(size=1, location=(loc[0], loc[1], z))
    o = bpy.context.active_object
    o.name = name
    o.scale = (size[0], size[1], size[2])
    _apply(o)
    if bevel > 0:
        m = o.modifiers.new("bevel", 'BEVEL'); m.width = bevel; m.segments = seg
        m.limit_method = 'ANGLE'
        bpy.context.view_layer.objects.active = o
        bpy.ops.object.modifier_apply(modifier=m.name)
        bpy.ops.object.shade_smooth()
    if material:
        o.data.materials.append(material)
    return o

def cyl(name, r, h, loc=(0, 0, 0), material=None, base=False, verts=24, r2=None):
    z = loc[2] + (h * 0.5 if base else 0.0)
    if r2 is not None and r2 != r:
        bpy.ops.mesh.primitive_cone_add(radius1=r, radius2=r2, depth=h, vertices=verts, location=(loc[0], loc[1], z))
    else:
        bpy.ops.mesh.primitive_cylinder_add(radius=r, depth=h, vertices=verts, location=(loc[0], loc[1], z))
    o = bpy.context.active_object
    o.name = name
    _apply(o)
    bpy.ops.object.shade_smooth()
    if material:
        o.data.materials.append(material)
    return o

def sphere(name, r, loc=(0, 0, 0), material=None, squash=1.0):
    bpy.ops.mesh.primitive_uv_sphere_add(radius=r, segments=20, ring_count=12, location=loc)
    o = bpy.context.active_object
    o.name = name
    o.scale.z = squash
    _apply(o)
    bpy.ops.object.shade_smooth()
    if material:
        o.data.materials.append(material)
    return o

def join(objs, name):
    objs = [o for o in objs if o is not None]
    if not objs:
        return None
    bpy.ops.object.select_all(action='DESELECT')
    for o in objs:
        o.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]
    if len(objs) > 1:
        bpy.ops.object.join()
    j = bpy.context.active_object
    j.name = name
    return j

def out_dir(default):
    args = sys.argv
    if "--" in args:
        rest = args[args.index("--") + 1:]
        for i, a in enumerate(rest):
            if a == "--out" and i + 1 < len(rest):
                return rest[i + 1]
            if a.startswith("--out="):
                return a.split("=", 1)[1]
    return default

def export_piece(obj, out_path):
    """Export a single object as a GLB with its transform applied and origin as authored."""
    bpy.context.view_layer.objects.active = obj
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    bpy.ops.object.select_all(action='DESELECT')
    obj.select_set(True)
    os.makedirs(os.path.dirname(out_path), exist_ok=True)
    bpy.ops.export_scene.gltf(
        filepath=out_path, export_format='GLB', use_selection=True,
        export_apply=True, export_yup=True,
    )
    print("PIECE", os.path.basename(out_path))

def build_all(pieces, outdir):
    """pieces: list of (name, builder_fn). Each fn builds at origin and returns the root object."""
    os.makedirs(outdir, exist_ok=True)
    made = []
    for name, fn in pieces:
        reset()
        obj = fn()
        obj.name = name
        export_piece(obj, os.path.join(outdir, name + ".glb"))
        made.append(name)
    print("BUILT", len(made), "pieces ->", outdir)
    return made
