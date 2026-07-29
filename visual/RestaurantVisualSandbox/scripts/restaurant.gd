class_name Restaurant
extends Node3D
## Gray-box restaurant shell (§18). One compact floor that reads from one
## management view but exposes distinct operational zones: entrance/host,
## waiting, dining (10 tables / 32 seats), a compact 4-station kitchen with a
## pass, dishwashing, restrooms reached by a deliberately NARROW corridor
## (the circulation-risk pinch), and a staff door. Exterior walls support
## solid / auto-hide / cutaway / transparent modes (§20); interior dividers are
## half-height so the management camera sees over them. VisualOnly geometry —
## owns no gameplay truth.

# Interior extents (metres). X = width, Z = depth (+Z = front/entrance).
const X_MIN := -9.0
const X_MAX := 9.0
const Z_MIN := -7.0   # back (kitchen / restrooms)
const Z_MAX := 7.0    # front (entrance)
const DIVIDER_H := 1.30

# Public data model consumed by the scripted service (§14/§15 snapshot source).
var tables: Array = []          # {id, node, seats, center, seats_world, disc}
var stations: Array = []        # {id, name, node, pos, queue_anchor, pass_slot, bar}
var host_pos: Vector3
var entrance_pos: Vector3
var waiting_slots: Array = []   # Vector3
var pass_center: Vector3
var dish_pos: Vector3
var staff_door_pos: Vector3
var focus_targets: Array = []   # Vector3, for hybrid camera

var walls := Node3D.new()
var roof := Node3D.new()
var partitions := Node3D.new()
var zone_labels := Node3D.new()
var _ext_walls: Array = []      # {node, inward: Vector3, center: Vector3}

func build() -> void:
	walls.name = "ExteriorWalls"
	roof.name = "Roof"
	partitions.name = "Partitions"
	zone_labels.name = "ZoneLabels"
	add_child(walls)
	add_child(roof)
	add_child(partitions)
	add_child(zone_labels)
	_floor()
	_exterior_walls_and_roof()
	_kitchen()
	_pass_and_dish()
	_restrooms_and_corridor()
	_host_and_waiting()
	_dining_tables()
	_zone_markers()
	roof.visible = false          # management view: roof off by default (§20)

# ---------------------------------------------------------------- floor -----

func _floor() -> void:
	var base := Placeholder.floor_tile(Vector2(X_MAX - X_MIN, Z_MAX - Z_MIN), Color("39424e"))
	base.name = "Floor"
	base.position = Vector3((X_MIN + X_MAX) * 0.5, 0, (Z_MIN + Z_MAX) * 0.5)
	add_child(base)
	# faint zone tints aid zone recognition without labels (§18)
	_zone_patch(Vector3(-5.25, 0.01, -4.75), Vector2(7.5, 4.5), Color("323a44"))   # kitchen
	_zone_patch(Vector3(5.5, 0.01, -5.5), Vector2(6.0, 3.0), Color("35303a"))      # restrooms
	_zone_patch(Vector3(5.5, 0.01, 5.0), Vector2(6.0, 4.0), Color("2f3a3a"))       # waiting/host

func _zone_patch(pos: Vector3, size: Vector2, color: Color) -> void:
	var p := Placeholder.floor_tile(size, color)
	p.position = pos
	add_child(p)

# ------------------------------------------------- exterior walls / roof ----

func _exterior_walls_and_roof() -> void:
	var h := V0.WALL_HEIGHT_M
	var t := V0.WALL_THICK_M
	var col := Color("3b414b")
	# Back (north, Z_MIN) — solid
	_ext_wall(Vector3(0, h * 0.5, Z_MIN), Vector3(X_MAX - X_MIN + t, h, t), Vector3(0, 0, 1), col)
	# Left (west, X_MIN)
	_ext_wall(Vector3(X_MIN, h * 0.5, 0), Vector3(t, h, Z_MAX - Z_MIN + t), Vector3(1, 0, 0), col)
	# Right (east, X_MAX)
	_ext_wall(Vector3(X_MAX, h * 0.5, 0), Vector3(t, h, Z_MAX - Z_MIN + t), Vector3(-1, 0, 0), col)
	# Front (south, Z_MAX) with an entrance opening near X = +5.5
	var door_x := 5.5
	var gap := 1.4
	var left_len := (door_x - gap * 0.5) - X_MIN
	_ext_wall(Vector3(X_MIN + left_len * 0.5, h * 0.5, Z_MAX), Vector3(left_len, h, t), Vector3(0, 0, -1), col)
	var right_len := X_MAX - (door_x + gap * 0.5)
	_ext_wall(Vector3(X_MAX - right_len * 0.5, h * 0.5, Z_MAX), Vector3(right_len, h, t), Vector3(0, 0, -1), col)
	entrance_pos = Vector3(door_x, 0, Z_MAX - 0.4)
	var frame := Placeholder.door_frame()
	frame.position = Vector3(door_x, 0, Z_MAX)
	add_child(frame)
	# roof (hidden by default)
	var r := Placeholder.box(Vector3(X_MAX - X_MIN + t, 0.15, Z_MAX - Z_MIN + t), Color("2e333c"), false)
	r.position = Vector3(0, h + 0.075, 0)
	roof.add_child(r)

func _ext_wall(center: Vector3, size: Vector3, inward: Vector3, color: Color) -> void:
	var w := Placeholder.box(size, color, false)
	w.position = center
	walls.add_child(w)
	_ext_walls.append({"node": w, "inward": inward, "center": center})

# --------------------------------------------------------------- kitchen ----

func _kitchen() -> void:
	# Kitchen occupies back-left: X -9..-1.5, Z -7..-2.6. Half-height divider
	# separates it from dining, with the pass as the opening.
	var div_col := Color("454b55")
	# vertical divider between kitchen and restroom/dining side at X = -1.5, Z -7..-2.6
	_divider(Vector3(-1.5, DIVIDER_H * 0.5, -4.8), Vector3(V0.WALL_THICK_M, DIVIDER_H, 4.4), div_col)
	# Four distinct stations along the back wall (§12): Grill, Fry, Range, Garde/Plating
	var names := ["Grill", "Fry", "Range", "Garde"]
	var appliance_cols := [Color("6b4a3a"), Color("6b5a3a"), Color("4a5a6b"), Color("4a6b5a")]
	var xs := [-8.0, -6.0, -4.0, -2.4]
	for i in 4:
		var st := Node3D.new()
		st.name = "Station_" + names[i]
		st.position = Vector3(xs[i], 0, -6.2)
		add_child(st)
		var cabinet := Placeholder.counter(1.6, Color("4d535d"))
		st.add_child(cabinet)
		var appl := Placeholder.appliance(appliance_cols[i])
		appl.position = Vector3(0, 0, 0.15)
		st.add_child(appl)
		# station status bar (queue pressure) — vertical gauge above the station (§22/§25)
		var bar := _status_bar()
		bar.position = Vector3(0, 2.15, 0)
		st.add_child(bar)
		var lbl := Placeholder.label(names[i], 0.24, Color("cfd8e3"))
		lbl.position = Vector3(0, 2.25, 0)
		st.add_child(lbl)
		stations.append({
			"id": i, "name": names[i], "node": st,
			"pos": st.position,
			"queue_anchor": st.position + Vector3(0, 0, 1.0),
			"pass_slot": Vector3(xs[i], V0.COUNTER_HEIGHT_M + 0.15, -2.7),
			"bar": bar,
		})
		focus_targets.append(st.position + Vector3(0, 1.2, 0.6))

func _pass_and_dish() -> void:
	# The pass: a counter line at Z = -2.6 where finished food appears (§12).
	var pass_counter := Placeholder.counter(6.4, Color("6a6f78"))
	pass_counter.position = Vector3(-5.0, 0, -2.6)
	add_child(pass_counter)
	pass_center = Vector3(-5.0, V0.COUNTER_HEIGHT_M, -2.4)
	var plabel := Placeholder.label("PASS", 0.26, Color("ffd166"))
	plabel.position = Vector3(-5.0, 1.7, -2.4)
	zone_labels.add_child(plabel)
	# Dishwashing zone in the kitchen's near-left corner.
	var dish := Placeholder.counter(1.6, Color("41535e"))
	dish.rotation.y = deg_to_rad(90)
	dish.position = Vector3(-8.6, 0, -3.4)
	add_child(dish)
	dish_pos = Vector3(-8.2, 0, -3.4)
	var dlabel := Placeholder.label("DISH", 0.20, Color("9fb3c8"))
	dlabel.position = Vector3(-8.4, 1.5, -3.4)
	zone_labels.add_child(dlabel)
	# staff-only / storage door on the back wall
	staff_door_pos = Vector3(-0.5, 0, Z_MIN + 0.3)
	var sd := Placeholder.box(Vector3(1.0, 2.05, 0.1), Color("55402f"), false)
	sd.position = Vector3(-0.5, 1.02, Z_MIN + 0.12)
	add_child(sd)

# ------------------------------------------------ restrooms + the pinch -----

func _restrooms_and_corridor() -> void:
	var div_col := Color("454b55")
	# Restroom block back-right: X +2.5..+9, Z -7..-4. Corridor from dining runs
	# north between X=+3.2 walls -> a ~0.9 m PINCH (the circulation risk, §18).
	# corridor walls
	_divider(Vector3(3.2, DIVIDER_H * 0.5, -3.0), Vector3(V0.WALL_THICK_M, DIVIDER_H, 4.0), div_col)  # left wall of corridor
	_divider(Vector3(4.1, DIVIDER_H * 0.5, -3.0), Vector3(V0.WALL_THICK_M, DIVIDER_H, 3.0), div_col)  # right wall of corridor (leaves mouth)
	# restroom back partition
	_divider(Vector3(5.75, DIVIDER_H * 0.5, -4.2), Vector3(6.5, DIVIDER_H, V0.WALL_THICK_M), div_col)
	# two stalls
	for sx in [5.0, 7.0]:
		var stall := Placeholder.box(Vector3(1.2, 1.0, 1.2), Color("50566180"), false)
		stall.material_override = MatLib.transparent(Color("6b7280"), 0.5)
		stall.position = Vector3(sx, 0.5, -5.6)
		add_child(stall)
	var wc := Placeholder.label("WC", 0.24, Color("9fb3c8"))
	wc.position = Vector3(5.75, 1.6, -4.6)
	zone_labels.add_child(wc)

func _divider(center: Vector3, size: Vector3, color: Color) -> void:
	var d := Placeholder.box(size, color, false)
	d.position = center
	partitions.add_child(d)

## Vertical floating gauge for kitchen-station pressure — colour = state, height = queue (§22/§25).
func _status_bar() -> MeshInstance3D:
	var mi := Placeholder.box(Vector3(0.26, 1.5, 0.26), V0.C_CALM, false)
	mi.material_override = MatLib.flat(V0.C_CALM, false, 0.85)
	return mi

# ----------------------------------------------------- host + waiting -------

func _host_and_waiting() -> void:
	host_pos = Vector3(5.0, 0, 4.6)
	var podium := Placeholder.box(Vector3(1.0, 1.1, 0.5), Color("5a6472"), false)
	podium.position = Vector3(5.0, 0.55, 4.6)
	add_child(podium)
	var hlabel := Placeholder.label("HOST", 0.22, Color("2ec4b6"))
	hlabel.position = Vector3(5.0, 1.6, 4.6)
	zone_labels.add_child(hlabel)
	# waiting bench + standing slots
	var bench := Placeholder.box(Vector3(2.4, 0.45, 0.5), Color("54606e"), false)
	bench.position = Vector3(6.6, 0.225, 6.0)
	add_child(bench)
	for i in 4:
		waiting_slots.append(Vector3(4.4 + i * 0.55, 0, 5.9))
	var wl := Placeholder.label("WAITING", 0.2, Color("9fb3c8"))
	wl.position = Vector3(6.2, 1.4, 6.2)
	zone_labels.add_child(wl)
	focus_targets.append(Vector3(5.0, 1.2, 5.2))

# ------------------------------------------------------ dining tables -------

func _dining_tables() -> void:
	# 10 tables / 32 seats. Hand-placed for a main 1.4 m aisle and one tight gap.
	var layout := [
		{"id": "T1", "seats": 4, "pos": Vector3(-7.0, 0, 4.8)},
		{"id": "T2", "seats": 4, "pos": Vector3(-3.8, 0, 4.8)},
		{"id": "T3", "seats": 2, "pos": Vector3(-0.8, 0, 5.2)},
		{"id": "T4", "seats": 4, "pos": Vector3(-7.0, 0, 1.8)},
		{"id": "T5", "seats": 4, "pos": Vector3(-3.8, 0, 1.8)},
		{"id": "T6", "seats": 2, "pos": Vector3(-0.8, 0, 2.2)},
		{"id": "T7", "seats": 4, "pos": Vector3(-7.0, 0, -1.0)},
		{"id": "T8", "seats": 4, "pos": Vector3(-3.8, 0, -1.0)},
		{"id": "T9", "seats": 2, "pos": Vector3(1.7, 0, 5.2)},
		{"id": "T10", "seats": 2, "pos": Vector3(1.7, 0, 2.6)},
	]
	for t in layout:
		var node := Placeholder.table(t["seats"])
		node.name = t["id"]
		node.position = t["pos"]
		add_child(node)
		var disc: MeshInstance3D = node.get_node("StateDisc")
		tables.append({
			"id": t["id"], "node": node, "seats": t["seats"],
			"center": t["pos"], "disc": disc,
		})
		var idlbl := Placeholder.label(t["id"], 0.18, Color("aeb7c2"))
		idlbl.position = t["pos"] + Vector3(0, 0.05, 0)
		idlbl.billboard = BaseMaterial3D.BILLBOARD_DISABLED
		idlbl.rotation.x = deg_to_rad(-90)
		add_child(idlbl)
		focus_targets.append(t["pos"] + Vector3(0, 1.0, 0))

func _zone_markers() -> void:
	var dl := Placeholder.label("KITCHEN", 0.30, Color("f4a261"))
	dl.position = Vector3(-5.0, 2.7, -6.9)
	zone_labels.add_child(dl)
	var din := Placeholder.label("DINING", 0.30, Color("8ecae6"))
	din.position = Vector3(-4.5, 2.7, 3.0)
	zone_labels.add_child(din)

# ------------------------------------------------- wall/roof modes (§20) ----

enum WallMode { SOLID, AUTO_HIDE, CUTAWAY, TRANSPARENT }

func set_wall_mode(mode: int, cam_pos: Vector3) -> void:
	for w in _ext_walls:
		var node: MeshInstance3D = w["node"]
		var center: Vector3 = w["center"]
		var inward: Vector3 = w["inward"]
		var faces_camera := inward.dot(cam_pos - center) < 0.0   # wall sits between camera and interior
		node.visible = true
		node.material_override = MatLib.flat(Color("3b414b"))
		match mode:
			WallMode.SOLID:
				pass
			WallMode.AUTO_HIDE:
				if faces_camera:
					node.visible = false
			WallMode.CUTAWAY:
				if faces_camera:
					node.visible = false
				roof.visible = false
			WallMode.TRANSPARENT:
				if faces_camera:
					node.material_override = MatLib.transparent(Color("6b7280"), 0.16)

func set_roof(v: bool) -> void:
	roof.visible = v

func set_zone_labels(v: bool) -> void:
	zone_labels.visible = v
