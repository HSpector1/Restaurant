"""ENV_ kit — decor + fixtures (walls/floor are procedural in Godot).
blender --background --python this -- --out DIR"""
import bpy, os, sys, math
sys.path.append(os.path.dirname(os.path.abspath(__file__)))
import _bkit as k

def _wood():  return k.mat("MAT_Wood_Frame", "wood_oak", 0.55)
def _glass(): return k.mat("MAT_Glass_Pane", "glass", 0.1, 0.0, alpha=0.35)

def window():
    w = _wood(); g = _glass()
    parts = [k.box("frame_b", (1.6, 0.12, 0.12), (0, 0, 0)),
             k.box("frame_t", (1.6, 0.12, 0.12), (0, 0, 1.4)),
             k.box("frame_l", (0.12, 0.12, 1.4), (-0.74, 0, 0.7)),
             k.box("frame_r", (0.12, 0.12, 1.4), (0.74, 0, 0.7)),
             k.box("mull", (0.06, 0.06, 1.4), (0, 0, 0.7))]
    for p in parts:
        p.data.materials.append(w)
    pane = k.box("pane", (1.5, 0.03, 1.3), (0, 0, 0.7), g)
    return k.join(parts + [pane], "ENV_Window")

def door_front():
    w = _wood(); g = _glass()
    frame = [k.box("fl", (0.1, 0.12, 2.1), (-0.5, 0, 1.05)),
             k.box("fr", (0.1, 0.12, 2.1), (0.5, 0, 1.05)),
             k.box("ft", (1.1, 0.12, 0.12), (0, 0, 2.1))]
    for p in frame:
        p.data.materials.append(w)
    pane = k.box("pane", (0.8, 0.03, 1.9), (0, 0, 1.0), g)
    handle = k.cyl("handle", 0.02, 0.4, (0.32, 0.08, 1.0), k.mat("MAT_Handle", "brass", 0.3, 0.8), verts=8)
    return k.join(frame + [pane, handle], "ENV_DoorFront")

def sign():
    board = k.box("board", (1.8, 0.1, 0.5), (0, 0, 0), k.mat("MAT_Sign", "deep_blue", 0.5))
    strip = k.box("glow", (1.5, 0.04, 0.14), (0, -0.06, 0.02), k.mat("MAT_SignGlow", "brass", 0.4, emit=(1.0, 0.82, 0.5), emit_str=2.5))
    return k.join([board, strip], "ENV_Sign")

def plant():
    pot = k.cyl("pot", 0.18, 0.34, (0, 0, 0), k.mat("MAT_Pot", "terracotta", 0.7), base=True, verts=16, r2=0.14)
    lm = k.mat("MAT_Leaf", "leaf_green", 0.7)
    parts = [pot]
    import mathutils
    for i, (dx, dy, dz, r) in enumerate([(0, 0, 0.62, 0.22), (0.12, 0.05, 0.5, 0.16), (-0.1, -0.08, 0.52, 0.15), (0.02, 0.12, 0.46, 0.14)]):
        parts.append(k.sphere("leaf", r, (dx, dy, dz), lm, squash=0.9))
    return k.join(parts, "ENV_Plant")

def wall_art():
    frame = k.box("frame", (0.8, 0.05, 0.6), (0, 0, 0), _wood())
    art = k.box("art", (0.68, 0.02, 0.48), (0, -0.03, 0), k.mat("MAT_Art", "terracotta", 0.6))
    return k.join([frame, art], "ENV_WallArt")

def pendant_light():
    cord = k.cyl("cord", 0.008, 0.5, (0, 0, 0.75), k.mat("MAT_Cord", "black_iron", 0.6), verts=6)
    shade = k.cyl("shade", 0.16, 0.16, (0, 0, 0.45), k.mat("MAT_Shade", "brass", 0.3, 0.7), verts=18, r2=0.05)
    glow = k.cyl("glow", 0.12, 0.03, (0, 0, 0.39), k.mat("MAT_Bulb", "white_cloth", 0.4, emit=(1.0, 0.85, 0.6), emit_str=4.0), verts=16)
    return k.join([cord, shade, glow], "ENV_PendantLight")

def menu_board():
    board = k.box("board", (1.0, 0.06, 0.7), (0, 0, 0), k.mat("MAT_Chalk", "charcoal", 0.85))
    frame = k.box("frame", (1.08, 0.08, 0.78), (0, 0.01, 0), _wood())
    return k.join([frame, board], "ENV_MenuBoard")

def awning():
    m = k.mat("MAT_Awning", "muted_green", 0.7)
    parts = []
    for i in range(6):
        x = -1.0 + i * 0.4
        parts.append(k.box("stripe", (0.36, 0.9, 0.05), (x, 0, 0), m if i % 2 == 0 else k.mat("MAT_AwningCream", "plaster_cream", 0.7)))
    slab = k.join(parts, "ENV_Awning")
    slab.rotation_euler.x = math.radians(-28); k._apply(slab)
    return slab

PIECES = [
    ("ENV_Window", window), ("ENV_DoorFront", door_front), ("ENV_Sign", sign),
    ("ENV_Plant", plant), ("ENV_WallArt", wall_art), ("ENV_PendantLight", pendant_light),
    ("ENV_MenuBoard", menu_board), ("ENV_Awning", awning),
]

if __name__ == "__main__":
    k.build_all(PIECES, k.out_dir("assets/generated"))
