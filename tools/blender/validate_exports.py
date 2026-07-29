"""Validate generated GLBs: import each, report tri count + bounding box + origin sanity.
blender --background --python tools/blender/validate_exports.py -- --out DIR"""
import bpy, os, sys
sys.path.append(os.path.dirname(os.path.abspath(__file__)))
import _bkit as k

outdir = k.out_dir("assets/generated")
glbs = sorted(f for f in os.listdir(outdir) if f.endswith(".glb"))
print("VALIDATING", len(glbs), "GLBs in", outdir)
issues = 0
for g in glbs:
    k.reset()
    try:
        bpy.ops.import_scene.gltf(filepath=os.path.join(outdir, g))
    except Exception as e:
        print("  FAIL import", g, e); issues += 1; continue
    tris = 0
    zmin = 1e9
    for o in bpy.data.objects:
        if o.type == 'MESH':
            tris += sum(len(p.vertices) - 2 for p in o.data.polygons)
            zmin = min(zmin, min((o.matrix_world @ v.co).z for v in o.data.vertices))
    flag = ""
    if tris > 6000:
        flag += " HIGH_TRIS"; issues += 1
    if zmin < -0.05:
        flag += " ORIGIN_BELOW_FLOOR(%.2f)" % zmin
    print("  %-28s tris=%-5d floor_z=%.3f%s" % (g, tris, zmin, flag))
print("VALIDATION DONE — issues:", issues)
