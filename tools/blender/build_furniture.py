"""FURN_ kit — stylized dining furniture. blender --background --python this -- --out DIR"""
import bpy, os, sys, math
sys.path.append(os.path.dirname(os.path.abspath(__file__)))
import _bkit as k

def _wood():   return k.mat("MAT_Wood_WarmOak", "wood_oak", 0.55)
def _woodL():  return k.mat("MAT_Wood_Light", "wood_light", 0.5)
def _cushion():return k.mat("MAT_Cushion_Green", "muted_green", 0.8)
def _booth():  return k.mat("MAT_Booth_Blue", "deep_blue", 0.75)

def table_4top():
    w = _woodL(); o = _wood()
    top = k.box("top", (1.15, 0.82, 0.06), (0, 0, 0.75), w, bevel=0.03, seg=3)
    apron = k.box("apron", (1.02, 0.70, 0.10), (0, 0, 0.66), o)
    parts = [top, apron]
    for sx in (-0.5, 0.5):
        for sy in (-0.33, 0.33):
            parts.append(k.box("leg", (0.08, 0.08, 0.66), (sx, sy, 0), o, base=True, bevel=0.015))
    return k.join(parts, "FURN_Table_4Top")

def table_2top():
    w = _woodL(); o = _wood()
    top = k.cyl("top", 0.44, 0.06, (0, 0, 0.75), w, verts=28)
    post = k.cyl("post", 0.06, 0.70, (0, 0, 0), o, base=True)
    foot = k.cyl("foot", 0.26, 0.05, (0, 0, 0), o, base=True, verts=24)
    return k.join([top, post, foot], "FURN_Table_2Top")

def chair():
    o = _wood(); c = _cushion()
    seat = k.box("seat", (0.44, 0.44, 0.08), (0, 0, 0.45), c, bevel=0.02)
    back = k.box("back", (0.44, 0.06, 0.44), (0, -0.19, 0.68), c, bevel=0.02)
    parts = [seat, back]
    for sx in (-0.18, 0.18):
        for sy in (-0.18, 0.18):
            parts.append(k.box("leg", (0.05, 0.05, 0.45), (sx, sy, 0), o, base=True, bevel=0.01))
    # back posts
    for sx in (-0.18, 0.18):
        parts.append(k.box("post", (0.05, 0.05, 0.46), (sx, -0.19, 0.45), o, base=True))
    return k.join(parts, "FURN_Chair")

def booth():
    b = _booth(); w = _wood()
    base = k.box("base", (1.4, 0.55, 0.45), (0, 0, 0), b, base=True, bevel=0.04)
    cush = k.box("cush", (1.4, 0.55, 0.12), (0, 0, 0.45), b, bevel=0.05)
    back = k.box("back", (1.4, 0.14, 0.75), (0, -0.20, 0.55), b, bevel=0.05)
    return k.join([base, cush, back], "FURN_Booth")

def host_stand():
    w = _woodL(); o = _wood()
    body = k.box("body", (0.9, 0.5, 1.05), (0, 0, 0), w, base=True, bevel=0.03)
    top = k.box("top", (0.95, 0.55, 0.05), (0, 0, 1.05), o, bevel=0.02)
    top.rotation_euler.x = math.radians(8); k._apply(top)
    return k.join([body, top], "FURN_HostStand")

def wait_bench():
    o = _wood(); c = _cushion()
    parts = [k.box("seat", (1.6, 0.45, 0.10), (0, 0, 0.45), c, bevel=0.03),
             k.box("back", (1.6, 0.10, 0.40), (0, -0.17, 0.55), c, bevel=0.03)]
    for sx in (-0.7, 0.7):
        parts.append(k.box("leg", (0.08, 0.4, 0.45), (sx, 0, 0), o, base=True))
    return k.join(parts, "FURN_WaitBench")

def service_station():
    o = _wood()
    body = k.box("body", (0.9, 0.5, 0.92), (0, 0, 0), o, base=True, bevel=0.02)
    shelf = k.box("shelf", (0.86, 0.46, 0.03), (0, 0, 0.5), _bkit_steel())
    return k.join([body, shelf], "FURN_ServiceStation")

def _bkit_steel(): return k.mat("MAT_Steel", "steel", 0.35, 0.7)

def bus_tub():
    g = k.mat("MAT_Tub_Gray", "steel_dark", 0.8)
    tub = k.box("tub", (0.5, 0.36, 0.22), (0, 0, 0.6), g, bevel=0.03)
    stand = k.box("stand", (0.44, 0.30, 0.6), (0, 0, 0), _bkit_steel(), base=True)
    return k.join([tub, stand], "FURN_BusTub")

PIECES = [
    ("FURN_Table_4Top", table_4top), ("FURN_Table_2Top", table_2top),
    ("FURN_Chair", chair), ("FURN_Booth", booth), ("FURN_HostStand", host_stand),
    ("FURN_WaitBench", wait_bench), ("FURN_ServiceStation", service_station),
    ("FURN_BusTub", bus_tub),
]

if __name__ == "__main__":
    k.build_all(PIECES, k.out_dir("assets/generated"))
