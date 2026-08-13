extends Node3D
## Loop-4 runtime: hybrid characters playing UAL clips INSIDE the restaurant. VisualOnly.
## Args: --rec_orbit=0
const GEN := "res://assets/generated/%s.glb"
var restaurant: CorrectedRestaurant
var rig: CameraRig
var _walkers := []

func _ready() -> void:
	_warm()
	restaurant = CorrectedRestaurant.new(); add_child(restaurant); restaurant.build()
	rig = CameraRig.new(); add_child(rig); rig.interactive = false
	rig.set_mode(CameraRig.Mode.ORBIT_B)
	rig.frame(Vector3(-2.5, 0.7, -3.2), 16.0, 26.0, 9.0)   # over the kitchen/pass
	# cooks at the two front stations (reach/cook), broad + average
	_actor("CHAR_Hybrid_Cook_Average", restaurant.stations[0]["pos"] + Vector3(0, 0, 0.55), 0, "PickUp_Table")
	_actor("CHAR_Hybrid_Cook_Broad", restaurant.stations[2]["pos"] + Vector3(0, 0, 0.55), 0, "PickUp_Table")
	# a server walking the pass line
	var s := _actor("CHAR_Hybrid_Server_Average", Vector3(-3.0, 0, -2.2), 90, "Walk")
	_walkers.append({"node": s, "path": [Vector3(-3.0, 0, -2.2), Vector3(1.5, 0, -2.2)], "wp": 1, "speed": 1.2})
	# a seated guest at a nearby table
	_actor("CHAR_Hybrid_Server_Slim", restaurant.tables[6]["seats_world"][0]["pos"], 90, "Sitting_Idle")

func _actor(name: String, pos: Vector3, yaw: float, clip: String) -> Node3D:
	var packed = load(GEN % name)
	if packed == null: return Node3D.new()
	var n = packed.instantiate(); n.position = pos; n.rotation.y = deg_to_rad(yaw); add_child(n)
	var ap := _find(n, "AnimationPlayer") as AnimationPlayer
	if ap:
		var real := clip
		if not ap.has_animation(real):
			for a in ap.get_animation_list():
				if String(a).findn(clip) >= 0: real = a; break
		if ap.has_animation(real):
			ap.get_animation(real).loop_mode = Animation.LOOP_LINEAR
			ap.play(real); ap.seek(0.5, true)
	return n

func _process(dt: float) -> void:
	for w in _walkers:
		var node: Node3D = w["node"]; var t: Vector3 = w["path"][w["wp"]]
		var to := t - node.position; to.y = 0
		if to.length() < 0.2: w["wp"] = (w["wp"] + 1) % w["path"].size()
		else:
			var d := to.normalized(); node.position += d * w["speed"] * dt; node.position.y = 0
			node.rotation.y = atan2(d.x, d.z)

func _warm() -> void:
	var we := WorldEnvironment.new(); var e := Environment.new()
	e.background_mode = Environment.BG_COLOR; e.background_color = Color("1c1712")
	e.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR; e.ambient_light_color = Color("caa981"); e.ambient_light_energy = 0.45
	e.tonemap_mode = Environment.TONE_MAPPER_ACES; e.ssao_enabled = true; we.environment = e; add_child(we)
	var sun := DirectionalLight3D.new(); sun.rotation_degrees = Vector3(-48, -35, 0); sun.light_color = Color("ffdcae"); sun.light_energy = 1.15; sun.shadow_enabled = true; add_child(sun)
	var kit := SpotLight3D.new(); kit.position = Vector3(-1, 3.4, -3.6); kit.rotation_degrees = Vector3(-90, 0, 0); kit.light_color = Color("cfe0ff"); kit.light_energy = 6.0; kit.spot_range = 8.0; kit.spot_angle = 60.0; add_child(kit)

func _find(n, t):
	if n.get_class() == t: return n
	for c in n.get_children():
		var r = _find(c, t)
		if r: return r
	return null
