"""PROP_ kit — storytelling props (plates, food, bills, settings).
blender --background --python this -- --out DIR"""
import bpy, os, sys, math
sys.path.append(os.path.dirname(os.path.abspath(__file__)))
import _bkit as k

def _plate(): return k.mat("MAT_Plate", "white_cloth", 0.4)

def plate_clean():
    p = k.cyl("plate", 0.13, 0.02, (0, 0, 0), _plate(), verts=20)
    return k.join([p], "PROP_PlateClean")

def plate_food():
    p = k.cyl("plate", 0.13, 0.02, (0, 0, 0), _plate(), verts=20)
    food = k.sphere("food", 0.08, (0, 0, 0.03), k.mat("MAT_Food", "terracotta", 0.6), squash=0.5)
    garnish = k.sphere("garnish", 0.03, (0.05, 0.03, 0.05), k.mat("MAT_Garnish", "leaf_green", 0.6))
    return k.join([p, food, garnish], "PROP_PlateFood")

def plate_dirty():
    p = k.cyl("plate", 0.13, 0.02, (0, 0, 0), _plate(), verts=20)
    scrap = k.sphere("scrap", 0.04, (0.03, 0.02, 0.025), k.mat("MAT_Scrap", "wood_oak", 0.7), squash=0.4)
    napkin = k.box("napkin", (0.08, 0.08, 0.03), (-0.06, -0.04, 0.02), k.mat("MAT_Napkin", "plaster_cream", 0.9))
    napkin.rotation_euler.z = math.radians(24); k._apply(napkin)
    return k.join([p, scrap, napkin], "PROP_PlateDirty")

def glass():
    g = k.cyl("glass", 0.04, 0.12, (0, 0, 0), k.mat("MAT_GlassCup", "glass", 0.1, alpha=0.5), base=True, verts=14)
    return k.join([g], "PROP_Glass")

def bill_folder():
    f = k.box("folder", (0.12, 0.18, 0.02), (0, 0, 0), k.mat("MAT_Folder", "charcoal", 0.5))
    slip = k.box("slip", (0.1, 0.06, 0.004), (0, 0.04, 0.015), k.mat("MAT_Slip", "white_cloth", 0.9))
    return k.join([f, slip], "PROP_BillFolder")

def place_setting():
    p = k.cyl("plate", 0.12, 0.02, (0, 0, 0), _plate(), verts=20)
    fork = k.box("fork", (0.015, 0.14, 0.008), (-0.18, 0, 0), k.mat("MAT_Cutlery", "steel", 0.3, 0.7))
    knife = k.box("knife", (0.015, 0.14, 0.008), (0.18, 0, 0), k.mat("MAT_Cutlery", "steel", 0.3, 0.7))
    return k.join([p, fork, knife], "PROP_PlaceSetting")

def centerpiece():
    vase = k.cyl("vase", 0.04, 0.14, (0, 0, 0), k.mat("MAT_Vase", "glass", 0.15, alpha=0.6), base=True, verts=12)
    flower = k.sphere("flower", 0.05, (0, 0, 0.18), k.mat("MAT_Flower", "terracotta", 0.6))
    return k.join([vase, flower], "PROP_Centerpiece")

def ticket_strip():
    t = k.box("ticket", (0.1, 0.006, 0.18), (0, 0, 0), k.mat("MAT_Ticket", "white_cloth", 0.9))
    return k.join([t], "PROP_TicketStrip")

PIECES = [
    ("PROP_PlateClean", plate_clean), ("PROP_PlateFood", plate_food),
    ("PROP_PlateDirty", plate_dirty), ("PROP_Glass", glass),
    ("PROP_BillFolder", bill_folder), ("PROP_PlaceSetting", place_setting),
    ("PROP_Centerpiece", centerpiece), ("PROP_TicketStrip", ticket_strip),
]

if __name__ == "__main__":
    k.build_all(PIECES, k.out_dir("assets/generated"))
