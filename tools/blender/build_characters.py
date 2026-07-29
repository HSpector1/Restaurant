"""CHAR_ kit — stylized low-poly people, posed per role/action.
blender --background --python this -- --out DIR
Roles read by colour + a second signal (toque / tray / apron / clipboard / bin / posture)."""
import bpy, os, sys, math
import mathutils
sys.path.append(os.path.dirname(os.path.abspath(__file__)))
import _bkit as k

def limb(name, wd, length, pivot, rx, mat, ry=0.0):
    """A limb hanging from `pivot`, length along -Z, rotated rx (deg) about X at the pivot."""
    off = mathutils.Vector((0, 0, -length / 2))
    off.rotate(mathutils.Euler((math.radians(rx), math.radians(ry), 0)))
    o = k.box(name, (wd[0], wd[1], length), (pivot[0] + off.x, pivot[1] + off.y, pivot[2] + off.z), mat, bevel=0.02)
    o.rotation_euler = (math.radians(rx), math.radians(ry), 0)
    k._apply(o)
    return o

def person(clothing, skin, hair, pose="stand", prop=None, hat=None, apron=False):
    parts = []
    cm = k.mat("MAT_Cloth_" + str(clothing), clothing, 0.75)
    sm = k.mat("MAT_Skin_" + str(skin), skin, 0.6)
    hm = k.mat("MAT_Hair_" + str(hair), hair, 0.8)
    dark = k.mat("MAT_Trouser", "charcoal", 0.8)

    hip = 0.92
    shoulder = 1.42
    if pose == "sit":
        hip = 0.52
        shoulder = 1.02
    # torso (tapered-ish via two stacked boxes)
    parts.append(k.box("hips", (0.34, 0.22, 0.20), (0, 0, hip - 0.02), cm if not apron else dark, bevel=0.04))
    parts.append(k.box("torso", (0.38, 0.24, 0.34), (0, 0, hip + 0.24), cm, bevel=0.05))
    if apron:
        parts.append(k.box("apron", (0.32, 0.02, 0.42), (0, 0.12, hip + 0.16), k.mat("MAT_Apron", "apron_white", 0.85)))
    # neck + head + hair
    parts.append(k.cyl("neck", 0.05, 0.08, (0, 0, hip + 0.44), sm, verts=10))
    hz = hip + 0.58
    parts.append(k.sphere("head", 0.135, (0, 0, hz), sm, squash=1.08))
    parts.append(k.sphere("hair", 0.145, (0, -0.02, hz + 0.04), hm, squash=0.85))
    # arms
    if pose == "carry":     # both forearms forward holding something
        parts.append(limb("armL", (0.09, 0.09), 0.30, (-0.22, 0, shoulder), 15, sm))
        parts.append(limb("armR", (0.09, 0.09), 0.30, (0.22, 0, shoulder), 15, sm))
        parts.append(limb("foreL", (0.08, 0.08), 0.26, (-0.20, 0.14, shoulder - 0.28), 80, sm))
        parts.append(limb("foreR", (0.08, 0.08), 0.26, (0.20, 0.14, shoulder - 0.28), 80, sm))
    elif pose == "cook":    # leaning slightly, arms forward to station
        parts.append(limb("armL", (0.09, 0.09), 0.52, (-0.22, 0, shoulder), 45, sm))
        parts.append(limb("armR", (0.09, 0.09), 0.52, (0.22, 0, shoulder), 45, sm))
    elif pose == "wait":    # arms crossed-ish / hands together front
        parts.append(limb("armL", (0.09, 0.09), 0.30, (-0.22, 0, shoulder), 20, sm))
        parts.append(limb("armR", (0.09, 0.09), 0.30, (0.22, 0, shoulder), 20, sm))
        parts.append(limb("foreL", (0.08, 0.08), 0.24, (-0.18, 0.1, shoulder - 0.28), 70, sm, ry=20))
        parts.append(limb("foreR", (0.08, 0.08), 0.24, (0.18, 0.1, shoulder - 0.28), 70, sm, ry=-20))
    else:                    # stand / sit: arms at sides
        parts.append(limb("armL", (0.09, 0.09), 0.52, (-0.24, 0, shoulder), 6, sm))
        parts.append(limb("armR", (0.09, 0.09), 0.52, (0.24, 0, shoulder), 6, sm))
    # legs
    if pose == "sit":
        # thighs forward, shins down
        parts.append(limb("thighL", (0.11, 0.13), 0.42, (-0.11, 0, hip - 0.02), 88, dark))
        parts.append(limb("thighR", (0.11, 0.13), 0.42, (0.11, 0, hip - 0.02), 88, dark))
        knee = hip - 0.04
        parts.append(limb("shinL", (0.10, 0.10), 0.46, (-0.11, 0.40, knee), 5, dark))
        parts.append(limb("shinR", (0.10, 0.10), 0.46, (0.11, 0.40, knee), 5, dark))
    else:
        parts.append(limb("legL", (0.12, 0.14), 0.92, (-0.11, 0, hip - 0.02), 2, dark))
        parts.append(limb("legR", (0.12, 0.14), 0.92, (0.11, 0, hip - 0.02), 2, dark))
        # shoes
        parts.append(k.box("shoeL", (0.13, 0.24, 0.08), (-0.11, 0.05, 0.04), k.mat("MAT_Shoe", "black_iron", 0.6)))
        parts.append(k.box("shoeR", (0.13, 0.24, 0.08), (0.11, 0.05, 0.04), k.mat("MAT_Shoe", "black_iron", 0.6)))
    # hat
    if hat == "toque":
        parts.append(k.cyl("toque", 0.13, 0.20, (0, 0, hz + 0.16), k.mat("MAT_Toque", "chef_white", 0.85), verts=16))
    # props
    if prop == "tray":
        parts.append(k.box("tray", (0.34, 0.30, 0.03), (0, 0.34, shoulder - 0.22), k.mat("MAT_Tray", "steel", 0.4, 0.6)))
        parts.append(k.cyl("glass", 0.04, 0.10, (0.08, 0.34, shoulder - 0.15), k.mat("MAT_Glass", "glass", 0.1), verts=10))
        parts.append(k.cyl("plate", 0.09, 0.02, (-0.08, 0.34, shoulder - 0.19), k.mat("MAT_Plate", "white_cloth", 0.5), verts=16))
    elif prop == "clipboard":
        parts.append(k.box("clip", (0.18, 0.02, 0.24), (0.16, 0.18, shoulder - 0.22), k.mat("MAT_Clip", "deep_blue", 0.6)))
    elif prop == "bin":
        parts.append(k.box("bin", (0.36, 0.28, 0.22), (0, 0.30, shoulder - 0.28), k.mat("MAT_Bin", "steel_dark", 0.7)))
    return k.join(parts, "CHAR")

def make(fn_kwargs):
    return lambda: person(**fn_kwargs)

PIECES = [
    ("CHAR_Customer_Sit_A",  make(dict(clothing="cust_warm", skin="skin_1", hair="hair_brown", pose="sit"))),
    ("CHAR_Customer_Sit_B",  make(dict(clothing="deep_blue", skin="skin_3", hair="hair_dark", pose="sit"))),
    ("CHAR_Customer_Wait_A", make(dict(clothing="terracotta", skin="skin_2", hair="hair_light", pose="wait"))),
    ("CHAR_Customer_Stand_A",make(dict(clothing="muted_green", skin="skin_4", hair="hair_dark", pose="stand"))),
    ("CHAR_Host_Stand",      make(dict(clothing="host_teal", skin="skin_1", hair="hair_dark", pose="wait", prop="clipboard"))),
    ("CHAR_Server_Carry",    make(dict(clothing="server_blue", skin="skin_2", hair="hair_brown", pose="carry", prop="tray", apron=True))),
    ("CHAR_Server_Idle",     make(dict(clothing="server_blue", skin="skin_4", hair="hair_light", pose="stand", apron=True))),
    ("CHAR_Cook_Cook",       make(dict(clothing="chef_white", skin="skin_3", hair="hair_dark", pose="cook", hat="toque", apron=True))),
    ("CHAR_Busser_Carry",    make(dict(clothing="busser_green", skin="skin_1", hair="hair_brown", pose="carry", prop="bin"))),
]

if __name__ == "__main__":
    k.build_all(PIECES, k.out_dir("assets/generated"))
