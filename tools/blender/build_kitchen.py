"""KIT_ kit — recognizable kitchen equipment. blender --background --python this -- --out DIR"""
import bpy, os, sys, math
sys.path.append(os.path.dirname(os.path.abspath(__file__)))
import _bkit as k

def _steel():  return k.mat("MAT_Steel", "steel", 0.32, 0.75)
def _dark():   return k.mat("MAT_SteelDark", "steel_dark", 0.4, 0.6)
def _iron():   return k.mat("MAT_Iron", "black_iron", 0.5, 0.4)
def _char():   return k.mat("MAT_Char", "charcoal", 0.7)
def _brass():  return k.mat("MAT_Brass", "brass", 0.35, 0.8)
def _warm():   return k.mat("MAT_LampGlow", "terracotta", 0.6, emit=(1.0, 0.72, 0.4), emit_str=3.0)

H = 0.90  # counter/service height

def _knobs(parts, y, mat, n=3, z=H - 0.12, xspan=0.5):
    for i in range(n):
        x = -xspan + (2 * xspan) * (i / max(1, n - 1))
        parts.append(k.cyl("knob", 0.03, 0.04, (x, y, z), mat, verts=10))

def grill():
    s = _steel(); c = _char(); d = _dark()
    body = k.box("body", (1.0, 0.7, H), (0, 0, 0), s, base=True, bevel=0.02)
    grate = k.box("grate", (0.9, 0.6, 0.04), (0, 0.02, H), c)
    back = k.box("back", (1.0, 0.06, 0.35), (0, -0.32, H), d)
    parts = [body, grate, back]
    _knobs(parts, 0.34, d, 4, H - 0.14, 0.4)
    return k.join(parts, "KIT_Grill")

def range_():
    s = _steel(); i = _iron(); d = _dark()
    body = k.box("body", (0.9, 0.7, H), (0, 0, 0), s, base=True, bevel=0.02)
    door = k.box("door", (0.78, 0.04, 0.55), (0, 0.35, 0.4), d)
    handle = k.cyl("handle", 0.02, 0.6, (0, 0.4, 0.62), _brass(), verts=8); handle.rotation_euler.y = math.radians(90); k._apply(handle)
    parts = [body, door, handle]
    for bx in (-0.22, 0.22):
        for by in (-0.18, 0.18):
            parts.append(k.cyl("burner", 0.11, 0.03, (bx, by - 0.05, H), i, verts=16))
    return k.join(parts, "KIT_Range")

def fryer():
    s = _steel(); c = _char()
    body = k.box("body", (0.6, 0.7, H), (0, 0, 0), s, base=True, bevel=0.02)
    parts = [body]
    for bx in (-0.14, 0.14):
        parts.append(k.box("well", (0.22, 0.4, 0.1), (bx, -0.02, H), c))
        parts.append(k.cyl("handle", 0.015, 0.28, (bx, 0.34, H + 0.08), _dark(), verts=8))
    return k.join(parts, "KIT_Fryer")

def prep_station():
    s = _steel(); w = k.mat("MAT_Board", "wood_light", 0.6)
    body = k.box("body", (1.1, 0.7, H), (0, 0, 0), s, base=True, bevel=0.02)
    board = k.box("board", (0.6, 0.4, 0.04), (0.1, 0, H), w, bevel=0.01)
    shelf = k.box("shelf", (1.06, 0.66, 0.03), (0, 0, 0.4), _dark())
    return k.join([body, board, shelf], "KIT_PrepStation")

def cold_station():
    s = _steel(); b = k.mat("MAT_ColdWell", (0.4, 0.55, 0.62), 0.3, 0.2)
    body = k.box("body", (1.0, 0.7, H), (0, 0, 0), s, base=True, bevel=0.02)
    well = k.box("well", (0.85, 0.5, 0.08), (0, 0, H), b)
    return k.join([body, well], "KIT_ColdStation")

def sink():
    s = _steel(); d = _dark()
    body = k.box("body", (1.0, 0.7, H), (0, 0, 0), s, base=True, bevel=0.02)
    parts = [body]
    for bx in (-0.22, 0.22):
        parts.append(k.box("basin", (0.34, 0.42, 0.12), (bx, 0, H), d))
    fauc = k.cyl("faucet", 0.02, 0.3, (0, -0.28, H + 0.15), s, verts=10)
    spout = k.cyl("spout", 0.02, 0.16, (0, -0.2, H + 0.28), s, verts=10); spout.rotation_euler.x = math.radians(90); k._apply(spout)
    return k.join([body] + parts[1:] + [fauc, spout], "KIT_Sink")

def dishwasher():
    s = _steel()
    body = k.box("body", (0.7, 0.7, H), (0, 0, 0), s, base=True, bevel=0.02)
    door = k.box("door", (0.6, 0.04, 0.62), (0, 0.35, 0.42), _dark())
    handle = k.cyl("h", 0.02, 0.5, (0, 0.4, 0.7), _brass(), verts=8); handle.rotation_euler.y = math.radians(90); k._apply(handle)
    return k.join([body, door, handle], "KIT_Dishwasher")

def fridge():
    s = _steel()
    body = k.box("body", (0.85, 0.75, 1.95), (0, 0, 0), s, base=True, bevel=0.03)
    seam = k.box("seam", (0.02, 0.76, 1.9), (0, 0, 0.03), _dark(), base=True)
    for zz in (0.7, 1.4):
        for sx in (-0.2, 0.2):
            pass
    h1 = k.cyl("h", 0.02, 0.7, (-0.05, 0.38, 1.3), _brass(), verts=8)
    h2 = k.cyl("h", 0.02, 0.7, (0.05, 0.38, 0.7), _brass(), verts=8)
    return k.join([body, seam, h1, h2], "KIT_Fridge")

def shelves():
    d = _dark()
    parts = []
    for sx in (-0.5, 0.5):
        for sy in (-0.2, 0.2):
            parts.append(k.box("post", (0.04, 0.04, 1.7), (sx, sy, 0), d, base=True))
    for zz in (0.5, 1.0, 1.5):
        parts.append(k.box("shelf", (1.06, 0.5, 0.03), (0, 0, zz), _steel()))
    return k.join(parts, "KIT_Shelves")

def pass_counter():
    s = _steel(); w = _warm()
    body = k.box("body", (2.4, 0.8, H), (0, 0, 0), s, base=True, bevel=0.02)
    surf = k.box("surf", (2.4, 0.8, 0.04), (0, 0, H), _steel())
    # heat-lamp bar above the pass with a warm emissive underside
    for sx in (-1.0, 1.0):
        body2 = k.box("post", (0.06, 0.06, 0.6), (sx, -0.2, H), s, base=True)
        body2.location.z += H
        k._apply(body2)
    barhouse = k.box("lamphouse", (2.2, 0.18, 0.1), (0, -0.2, H + 0.62), _dark())
    lamp = k.box("lampglow", (2.1, 0.14, 0.03), (0, -0.2, H + 0.56), w)
    return k.join([body, surf, barhouse, lamp], "KIT_Pass")

def ticket_rail():
    br = _brass()
    rail = k.cyl("rail", 0.012, 1.0, (0, 0, 1.0), br, verts=10); rail.rotation_euler.y = math.radians(90); k._apply(rail)
    parts = [rail]
    for sx in (-0.48, 0.48):
        parts.append(k.cyl("post", 0.012, 0.2, (sx, 0, 0.9), br, verts=8))
    # a couple of paper tickets on the rail
    for tx in (-0.3, 0.0, 0.3):
        parts.append(k.box("ticket", (0.09, 0.005, 0.16), (tx, 0, 0.9), k.mat("MAT_Paper", "white_cloth", 0.9)))
    return k.join(parts, "KIT_TicketRail")

def heat_lamp():
    d = _dark(); w = _warm()
    house = k.box("house", (0.3, 0.3, 0.12), (0, 0, 0.5), d)
    glow = k.cyl("glow", 0.1, 0.03, (0, 0, 0.43), w, verts=16)
    cord = k.cyl("cord", 0.008, 0.4, (0, 0, 0.72), d, verts=6)
    return k.join([house, glow, cord], "KIT_HeatLamp")

PIECES = [
    ("KIT_Grill", grill), ("KIT_Range", range_), ("KIT_Fryer", fryer),
    ("KIT_PrepStation", prep_station), ("KIT_ColdStation", cold_station),
    ("KIT_Sink", sink), ("KIT_Dishwasher", dishwasher), ("KIT_Fridge", fridge),
    ("KIT_Shelves", shelves), ("KIT_Pass", pass_counter),
    ("KIT_TicketRail", ticket_rail), ("KIT_HeatLamp", heat_lamp),
]

if __name__ == "__main__":
    k.build_all(PIECES, k.out_dir("assets/generated"))
