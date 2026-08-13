extends Node3D
## Loop 3 integration: animated rigged actors in the restaurant, playing role clips per a
## Mock snapshot, so the service reads through MOTION. Healthy vs kitchen-bottleneck.
## VisualOnly; owns no gameplay truth. Args: --scenario=1 --rec_orbit=0

const GEN := "res://assets/generated/%s.glb"
var restaurant: CorrectedRestaurant
var rig: CameraRig
var scenario := 1
var _walkers := []   # {node, path, wp, speed}

const ROLE := {
	"customer": Color("d9c7a3"), "cook": Color("f2f2ee"), "server": Color("3a86ff"),
	"host": Color("2ec4b6"), "busser": Color("52b788"),
}

func _ready() -> void:
	scenario = int(_arg("scenario", "1"))
	_warm()
	restaurant = CorrectedRestaurant.new(); add_child(restaurant); restaurant.build()
	rig = CameraRig.new(); add_child(rig); rig.interactive = false
	rig.set_mode(CameraRig.Mode.ORBIT_B)
	rig.frame(Vector3(-0.6, 0.7, 0.4), 26.0, 33.0, 12.8)
	_populate(MockService.snapshot(scenario, MockService.peak_time(scenario)))

func _char(clip: String, pos: Vector3, yaw_deg: float, role: String, prop := "") -> Node3D:
	var packed = load(GEN % "CHAR_Base_Average")
	var a = packed.instantiate()
	a.position = pos; a.rotation.y = deg_to_rad(yaw_deg)
	add_child(a)
	_tint(a, ROLE.get(role, Color.WHITE))
	var ap := _find(a, "AnimationPlayer") as AnimationPlayer
	if ap and ap.has_animation(clip):
		ap.get_animation(clip).loop_mode = Animation.LOOP_LINEAR
		ap.play(clip); ap.seek(randf_from(pos) * 2.0, true)
	if prop == "toque":
		var t := _box(Vector3(0.28, 0.22, 0.28), Color.WHITE); t.position = Vector3(0, 1.9, 0); a.add_child(t)
	elif prop == "tray":
		var tr := _box(Vector3(0.34, 0.04, 0.28), Color("cfd8e3")); tr.position = Vector3(0, 1.15, -0.34); a.add_child(tr)
	elif prop == "clipboard":
		var c := _box(Vector3(0.18, 0.02, 0.24), Color("2b3a44")); c.position = Vector3(0.18, 1.15, -0.2); a.add_child(c)
	return a

func _populate(snap: Dictionary) -> void:
	var S := V0.TableState
	var states: Dictionary = snap["tables"]
	# seated customers (Sit) at occupied tables
	for t in restaurant.tables:
		var st: int = states.get(t["id"], S.AVAILABLE)
		if st in [S.OCCUPIED, S.WAITING_ORDER, S.WAITING_FOOD, S.EATING, S.NEEDS_PAYMENT]:
			var seats: Array = t["seats_world"]
			for seat in seats:
				var yaw := rad_to_deg(atan2(t["pos"].x - seat["pos"].x, t["pos"].z - seat["pos"].z))
				_char("Sit", seat["pos"], yaw, "customer")
	# cooks (Cook) at active stations; a cluster at a congested grill
	var arr: Array = snap["stations"]
	for i in restaurant.stations.size():
		var s: Dictionary = restaurant.stations[i]
		var sstate: int = arr[i][0]; var q: int = arr[i][1]
		if q > 0 or sstate in [V0.StationState.NORMAL, V0.StationState.CONGESTED, V0.StationState.FOOD_READY]:
			_char("Cook", s["pos"] + Vector3(0, 0, 0.55), 0, "cook", "toque")
		if sstate == V0.StationState.CONGESTED:
			_char("Cook", s["pos"] + Vector3(0.55, 0, 0.55), 0, "cook", "toque")
	# host
	_char("Idle", restaurant.host_pos, 200, "host", "clipboard")
	# servers: walkers in the dining aisle + one at the pass
	var srv: Array = snap["servers"]
	var waiting_at_pass := 0
	for tgt in srv:
		if tgt == "pass" or tgt == "overloaded":
			waiting_at_pass += 1
	for w in max(1, waiting_at_pass):
		_char("Carry" if waiting_at_pass == 0 else "Idle", restaurant.pass_pos + Vector3(0.6 * w - 0.6, -0.9, 0.8), 180, "server", "tray")
	# a couple of walking servers to give the room motion (fewer if kitchen-starved)
	var n_walk := 1 if waiting_at_pass >= 2 else 2
	for i in n_walk:
		var s := _char("Walk", Vector3(-3.0 + i * 2.5, 0, 1.2), 90, "server")
		_walkers.append({"node": s, "path": [Vector3(-3.5, 0, 1.2), Vector3(2.5, 0, 1.2), Vector3(2.5, 0, -1.0), Vector3(-3.5, 0, -1.0)], "wp": i, "speed": 1.3})
	# busser (Wipe) at a dirty table, else walking
	var bt = snap.get("busser", "idle")
	if bt != "idle":
		_char("Wipe", _tpos(bt) + Vector3(0.7, 0, 0.5), 200, "busser")
	else:
		var b := _char("Walk", Vector3(3.0, 0, -0.5), 180, "busser")
		_walkers.append({"node": b, "path": [Vector3(3.2, 0, -1.0), Vector3(3.2, 0, -3.6), Vector3(-4.0, 0, -1.0)], "wp": 0, "speed": 1.1})

func _process(dt: float) -> void:
	for w in _walkers:
		var node: Node3D = w["node"]
		var target: Vector3 = w["path"][w["wp"]]
		var to := target - node.position; to.y = 0
		if to.length() < 0.2:
			w["wp"] = (w["wp"] + 1) % w["path"].size()
		else:
			var d := to.normalized()
			node.position += d * w["speed"] * dt; node.position.y = 0
			node.rotation.y = atan2(d.x, d.z)

func _tint(n: Node, c: Color) -> void:
	if n is MeshInstance3D:
		var m := StandardMaterial3D.new(); m.albedo_color = c; m.roughness = 0.7
		n.material_override = m
	for ch in n.get_children():
		_tint(ch, c)

func _box(size: Vector3, c: Color) -> MeshInstance3D:
	var mi := MeshInstance3D.new(); var b := BoxMesh.new(); b.size = size; mi.mesh = b
	var m := StandardMaterial3D.new(); m.albedo_color = c; mi.material_override = m
	return mi

func _tpos(id) -> Vector3:
	for t in restaurant.tables:
		if t["id"] == id: return t["pos"]
	return restaurant.pass_pos

func randf_from(v: Vector3) -> float:
	var h := int(abs(v.x * 73.1 + v.z * 19.7)) % 100
	return float(h) / 100.0

func _warm() -> void:
	var we := WorldEnvironment.new(); var e := Environment.new()
	e.background_mode = Environment.BG_COLOR; e.background_color = Color("1c1712")
	e.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	e.ambient_light_color = Color("caa981"); e.ambient_light_energy = 0.45
	e.tonemap_mode = Environment.TONE_MAPPER_ACES; e.ssao_enabled = true
	we.environment = e; add_child(we)
	var sun := DirectionalLight3D.new(); sun.rotation_degrees = Vector3(-48, -35, 0)
	sun.light_color = Color("ffdcae"); sun.light_energy = 1.15; sun.shadow_enabled = true; add_child(sun)
	var kit := SpotLight3D.new(); kit.position = Vector3(-1, 3.4, -3.6); kit.rotation_degrees = Vector3(-90, 0, 0)
	kit.light_color = Color("cfe0ff"); kit.light_energy = 6.0; kit.spot_range = 8.0; kit.spot_angle = 60.0; add_child(kit)

func _find(n, t):
	if n.get_class() == t: return n
	for c in n.get_children():
		var r = _find(c, t)
		if r: return r
	return null

func _arg(k: String, d: String) -> String:
	for a in OS.get_cmdline_user_args():
		if a.begins_with("--%s=" % k): return a.split("=", 1)[1]
	return d
