class_name CorrectedRestaurant
extends Node3D
## Corrected restaurant: assembles the Blender-generated kit into one believable,
## frame-filling floor plan (rear open kitchen). Warm dining / cooler kitchen light.
## VisualOnly — owns no gameplay truth. Data model feeds CorrectedView.

const GEN := "res://assets/generated/%s.glb"
const X0 := -6.3
const X1 := 6.3
const Z0 := -5.0   # back (kitchen)
const Z1 := 5.0    # front (entrance)

var tables: Array = []       # {id, pos, seats, kind}
var stations: Array = []     # {id, name, pos}
var pass_pos: Vector3
var host_pos: Vector3
var waiting_slots: Array = []
var dish_pos: Vector3
var focus_targets: Array = []
var pendants: Array = []      # OmniLight3D over dining (warm)

var _cache := {}

func glb(name: String) -> Node3D:
	if not _cache.has(name):
		_cache[name] = load(GEN % name)
	var p = _cache[name]
	return p.instantiate() if p else Node3D.new()

func place(name: String, pos: Vector3, yaw_deg := 0.0, parent: Node = null) -> Node3D:
	var n := glb(name)
	n.position = pos
	n.rotation.y = deg_to_rad(yaw_deg)
	(parent if parent else self).add_child(n)
	return n

func build() -> void:
	_shell()
	_kitchen()
	_dining()
	_host_and_waiting()
	_decor()

# ---------------------------------------------------------------- shell -----
func _shell() -> void:
	var floor := MeshInstance3D.new()
	var pm := PlaneMesh.new(); pm.size = Vector2(X1 - X0, Z1 - Z0)
	floor.mesh = pm
	floor.material_override = _m(Color("6b4a30"), 0.85)   # warm wood floor
	floor.position = Vector3((X0 + X1) * 0.5, 0, (Z0 + Z1) * 0.5)
	add_child(floor)
	# kitchen floor tile inlay (cooler tile)
	_floor_patch(Vector3(0, 0.01, -4.0), Vector2(X1 - X0 - 0.4, 2.6), Color("8a8172"))
	# walls: back + left + right full; front left open for the camera
	var h := 3.0; var t := 0.16
	_wall(Vector3((X0 + X1) * 0.5, h * 0.5, Z0), Vector3(X1 - X0 + t, h, t), Color("cdbfa6"))     # back
	_wall(Vector3(X0, h * 0.5, 0), Vector3(t, h, Z1 - Z0 + t), Color("c3b59c"))                   # left
	_wall(Vector3(X1, h * 0.5, 0), Vector3(t, h, Z1 - Z0 + t), Color("c3b59c"))                   # right
	# front wall segments (entrance gap on the right)
	_wall(Vector3(-3.4, h * 0.5, Z1), Vector3(5.6, h, t), Color("cdbfa6"))                        # front-left
	# storefront glazing on the front-left wall + door on the right gap
	place("ENV_Window", Vector3(-4.4, 1.0, Z1), 0)
	place("ENV_Window", Vector3(-1.8, 1.0, Z1), 0)
	place("ENV_DoorFront", Vector3(4.6, 0, Z1), 0)
	place("ENV_Sign", Vector3(-3.2, 2.55, Z1 + 0.06), 0)
	place("ENV_Awning", Vector3(-3.2, 2.9, Z1 + 0.5), 0)

func _kitchen() -> void:
	# open kitchen along the back wall; stations left->right, cooks behind, pass facing dining
	var zc := -4.35
	var line := [
		["KIT_Fridge", -5.6], ["KIT_PrepStation", -4.3], ["KIT_Range", -3.0],
		["KIT_Grill", -1.8], ["KIT_Fryer", -0.8], ["KIT_ColdStation", 0.4],
		["KIT_Sink", 1.8], ["KIT_Dishwasher", 3.0],
	]
	for e in line:
		place(e[0], Vector3(e[1], 0, zc), 180)
	place("KIT_Shelves", Vector3(4.6, 0, zc - 0.2), 180)
	# the four "line" stations the scenarios reference (Grill/Fry/Range/Garde=cold)
	stations = [
		{"id": 0, "name": "Grill", "pos": Vector3(-1.8, 0, zc)},
		{"id": 1, "name": "Fry", "pos": Vector3(-0.8, 0, zc)},
		{"id": 2, "name": "Range", "pos": Vector3(-3.0, 0, zc)},
		{"id": 3, "name": "Garde", "pos": Vector3(0.4, 0, zc)},
	]
	for s in stations:
		focus_targets.append(s["pos"] + Vector3(0, 1.2, 0.8))
	# pass line between kitchen and dining
	place("KIT_Pass", Vector3(-1.0, 0, -3.0), 0)
	place("KIT_TicketRail", Vector3(0.6, 0.0, -3.4), 0)
	pass_pos = Vector3(-1.0, 0.9, -2.7)
	dish_pos = Vector3(3.0, 0, -3.8)

func _dining() -> void:
	var layout := [
		{"id": "T1", "seats": 4, "pos": Vector3(-4.6, 0, 2.6)},
		{"id": "T2", "seats": 4, "pos": Vector3(-1.6, 0, 2.6)},
		{"id": "T3", "seats": 2, "pos": Vector3(1.4, 0, 2.9)},
		{"id": "T4", "seats": 4, "pos": Vector3(-4.6, 0, 0.2)},
		{"id": "T5", "seats": 4, "pos": Vector3(-1.6, 0, 0.2)},
		{"id": "T6", "seats": 2, "pos": Vector3(1.4, 0, 0.6)},
		{"id": "T7", "seats": 4, "pos": Vector3(-4.6, 0, -2.0)},
		{"id": "T8", "seats": 2, "pos": Vector3(-1.8, 0, -2.0)},
		{"id": "T9", "seats": 4, "pos": Vector3(5.2, 0, 1.4), "booth": true},
		{"id": "T10", "seats": 4, "pos": Vector3(5.2, 0, -1.4), "booth": true},
	]
	for t in layout:
		var kind := "FURN_Table_2Top" if t["seats"] <= 2 else "FURN_Table_4Top"
		var node := place(kind, t["pos"])
		var seats_world := _seats(t)
		if t.get("booth", false):
			place("FURN_Booth", t["pos"] + Vector3(0.7, 0, 0), -90)
		else:
			for sw in seats_world:
				var ch := place("FURN_Chair", sw["pos"])
				ch.rotation.y = sw["yaw"]
		tables.append({"id": t["id"], "pos": t["pos"], "seats": t["seats"], "seats_world": seats_world, "booth": t.get("booth", false)})
		focus_targets.append(t["pos"] + Vector3(0, 0.9, 0))

func _seats(t: Dictionary) -> Array:
	var seats: int = t["seats"]
	var c: Vector3 = t["pos"]
	if t.get("booth", false):
		return [{"pos": c + Vector3(-0.55, 0, -0.4), "yaw": deg_to_rad(90)},
				{"pos": c + Vector3(-0.55, 0, 0.05), "yaw": deg_to_rad(90)},
				{"pos": c + Vector3(-0.55, 0, 0.5), "yaw": deg_to_rad(90)}]
	if seats <= 2:
		return [{"pos": c + Vector3(-0.6, 0, 0), "yaw": deg_to_rad(90)}, {"pos": c + Vector3(0.6, 0, 0), "yaw": deg_to_rad(-90)}]
	return [
		{"pos": c + Vector3(-0.7, 0, -0.25), "yaw": deg_to_rad(90)},
		{"pos": c + Vector3(-0.7, 0, 0.25), "yaw": deg_to_rad(90)},
		{"pos": c + Vector3(0.7, 0, -0.25), "yaw": deg_to_rad(-90)},
		{"pos": c + Vector3(0.7, 0, 0.25), "yaw": deg_to_rad(-90)},
	]

func _host_and_waiting() -> void:
	host_pos = Vector3(3.4, 0, 3.6)
	place("FURN_HostStand", host_pos, 200)
	place("FURN_WaitBench", Vector3(5.3, 0, 4.2), -90)
	place("ENV_Plant", Vector3(6.0, 0, 3.4))
	place("ENV_MenuBoard", Vector3(6.24, 1.4, 2.2), -90)
	for i in 4:
		waiting_slots.append(Vector3(2.6 - i * 0.55, 0, 4.0))
	focus_targets.append(host_pos + Vector3(0, 1.2, 0))

func _decor() -> void:
	# warm pendant lights over the dining clusters
	for p in [Vector3(-3.0, 2.6, 1.4), Vector3(0.0, 2.6, 1.4), Vector3(-3.0, 2.6, -1.0), Vector3(4.8, 2.6, 0.0)]:
		place("ENV_PendantLight", p)
		var o := OmniLight3D.new()
		o.position = p + Vector3(0, -0.2, 0)
		o.light_color = Color("ffcf9a"); o.light_energy = 4.0; o.omni_range = 6.0
		o.omni_attenuation = 1.2
		add_child(o); pendants.append(o)
	place("ENV_Plant", Vector3(-6.0, 0, 3.6))
	place("ENV_WallArt", Vector3(-6.14, 1.7, 1.0), 90)
	place("ENV_WallArt", Vector3(-6.14, 1.7, -1.5), 90)
	place("ENV_Plant", Vector3(-6.0, 0, -3.5))
	place("FURN_ServiceStation", Vector3(3.2, 0, 1.2), 0)
	place("FURN_BusTub", Vector3(3.6, 0, -0.2), 0)

# ---------------------------------------------------------------- helpers ---
func _m(c: Color, rough := 0.8) -> StandardMaterial3D:
	var m := StandardMaterial3D.new(); m.albedo_color = c; m.roughness = rough; m.metallic = 0.0
	return m

func _wall(center: Vector3, size: Vector3, color: Color) -> void:
	var w := MeshInstance3D.new(); var b := BoxMesh.new(); b.size = size
	w.mesh = b; w.material_override = _m(color, 0.9); w.position = center
	add_child(w)

func _floor_patch(pos: Vector3, size: Vector2, color: Color) -> void:
	var p := MeshInstance3D.new(); var pm := PlaneMesh.new(); pm.size = size
	p.mesh = pm; p.material_override = _m(color, 0.7); p.position = pos
	add_child(p)
