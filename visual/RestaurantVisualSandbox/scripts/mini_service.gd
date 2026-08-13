extends Node3D
## Loop-5 mini healthy-service scene. VisualOnly, NO AI / NO navigation — a purely
## scripted, deterministic timeline. Customers enter -> sit -> eat -> seek attention ->
## idle -> stand -> leave along straight paths; a cook holds at a station and a server
## carries a tray along the pass line. Staggered offsets so one frame shows every phase.
## Args: --t=SECONDS (pre-advance the timeline), --cam=front|top
const GEN := "res://assets/generated/%s.glb"
const CYCLE := 22.0
# phase table: [t_end, clip]; movement handled per-phase in _drive
const PHASES := [
	[4.0, "Walk"],           # ENTER  (door -> seat)
	[5.2, "Sitting_Enter"],  # SIT
	[9.0, "Eat"],            # EAT
	[11.0, "SeekAttention"], # SEEK attention
	[13.5, "Sitting_Idle"],  # dine/idle
	[14.6, "Sitting_Exit"],  # STAND
	[18.6, "Walk"],          # LEAVE  (seat -> door)
	[22.0, "Idle"],          # offscreen gap
]
var restaurant: CorrectedRestaurant
var rig: CameraRig
var _cust := []
var _elapsed := 0.0

func _ready() -> void:
	_warm()
	restaurant = CorrectedRestaurant.new(); add_child(restaurant); restaurant.build()
	_elapsed = float(_arg("t", "3.0"))
	rig = CameraRig.new(); add_child(rig); rig.interactive = false
	rig.set_mode(CameraRig.Mode.ORBIT_B)
	var camv := _arg("cam", "front")
	if camv == "top":
		rig.frame(Vector3(0, 0.5, -1.0), 20.0, 62.0, 13.0)
	elif camv == "hero":
		rig.frame(Vector3(-0.2, 0.55, 0.2), 22.0, 13.0, 7.2)
	else:
		rig.frame(Vector3(0, 0.6, -1.0), 14.0, 24.0, 11.0)
	# cook holding at a station
	_actor("CHAR_Hybrid_Cook_Average", restaurant.stations[0]["pos"] + Vector3(0, 0, 0.55), 0, "CookHold")
	# server carrying a tray along the pass
	var srv := _actor("CHAR_Hybrid_Server_Average", Vector3(-2.6, 0, -2.2), 90, "Walk")
	_socket_tray(srv)
	_cust.append({"node": srv, "server": true, "path": [Vector3(-2.6, 0, -2.2), Vector3(1.4, 0, -2.2)], "wp": 1, "speed": 1.0})
	# six customers, staggered across the service cycle so all phases show at once
	var chars := ["CHAR_Hybrid_Customer_V1", "CHAR_Hybrid_Customer_V2", "CHAR_Hybrid_Customer_V3",
		"CHAR_Hybrid_Customer_V4", "CHAR_Hybrid_Customer_V5", "CHAR_Hybrid_Customer_V6"]
	var door := Vector3(2.6, 0, 4.2)
	for i in chars.size():
		var tbl: Dictionary = restaurant.tables[[1, 3, 5, 7, 9, 11][i] % restaurant.tables.size()]
		var seat: Vector3 = tbl["seats_world"][0]["pos"]
		var n := _actor(chars[i], door, 180, "Idle")
		_cust.append({"node": n, "server": false, "seat": seat, "door": door,
			"offset": (CYCLE / chars.size()) * i, "state": -1,
			"approach": seat + (door - seat).normalized() * 0.9})
	_drive(0.0)

func _actor(name: String, pos: Vector3, yaw: float, clip: String) -> Node3D:
	var packed = load(GEN % name)
	if packed == null: return Node3D.new()
	var n = packed.instantiate(); n.position = pos; n.rotation.y = deg_to_rad(yaw); add_child(n)
	_play(n, clip)
	return n

func _play(n: Node3D, clip: String) -> void:
	var ap := _find(n, "AnimationPlayer") as AnimationPlayer
	if ap == null: return
	var real := clip
	if not ap.has_animation(real):
		for a in ap.get_animation_list():
			if String(a).findn(clip) >= 0: real = a; break
	if ap.has_animation(real):
		ap.get_animation(real).loop_mode = Animation.LOOP_LINEAR
		ap.play(real); ap.seek(0.4, true)

func _phase_of(lt: float) -> int:
	for i in PHASES.size():
		if lt < PHASES[i][0]: return i
	return PHASES.size() - 1

func _drive(dt: float) -> void:
	_elapsed += dt
	for c in _cust:
		if c["server"]:
			var node: Node3D = c["node"]; var tgt: Vector3 = c["path"][c["wp"]]
			var to: Vector3 = tgt - node.position; to.y = 0
			if to.length() < 0.25: c["wp"] = (c["wp"] + 1) % c["path"].size()
			else:
				var d: Vector3 = to.normalized(); node.position += d * float(c["speed"]) * dt; node.position.y = 0
				node.rotation.y = atan2(d.x, d.z)
			continue
		var lt: float = fmod(_elapsed + c["offset"], CYCLE)
		var ph := _phase_of(lt)
		var node2: Node3D = c["node"]
		if ph != c["state"]:
			c["state"] = ph; _play(node2, PHASES[ph][1])
		# movement per phase
		if ph == 0:  # ENTER: door -> approach
			var f: float = clamp(lt / float(PHASES[0][0]), 0.0, 1.0)
			node2.position = c["door"].lerp(c["approach"], f); node2.position.y = 0
			var dd: Vector3 = c["approach"] - c["door"]; node2.rotation.y = atan2(dd.x, dd.z)
		elif ph >= 1 and ph <= 5:  # seated at the seat, facing table
			node2.position = c["seat"]; node2.position.y = 0
			node2.rotation.y = deg_to_rad(180)
		elif ph == 6:  # LEAVE: approach -> door
			var f2: float = clamp((lt - float(PHASES[5][0])) / (float(PHASES[6][0]) - float(PHASES[5][0])), 0.0, 1.0)
			node2.position = c["approach"].lerp(c["door"], f2); node2.position.y = 0
			var dd2: Vector3 = c["door"] - c["approach"]; node2.rotation.y = atan2(dd2.x, dd2.z)
		else:  # gap: park at door
			node2.position = c["door"]; node2.position.y = 0

func _process(dt: float) -> void:
	_drive(dt)

func _socket_tray(n: Node3D) -> void:
	var sk := _find(n, "Skeleton3D") as Skeleton3D
	if sk == null: return
	var socket := BoneAttachment3D.new(); sk.add_child(socket); socket.bone_name = "hand_r"
	var g := Node3D.new(); g.position = Vector3(0.02, 0.02, 0.0)
	var t := MeshInstance3D.new(); var bm := BoxMesh.new(); bm.size = Vector3(0.28, 0.03, 0.22); t.mesh = bm
	var m := StandardMaterial3D.new(); m.albedo_color = Color("cfd8e3"); t.material_override = m; g.add_child(t)
	var plate := MeshInstance3D.new(); var cm := CylinderMesh.new(); cm.top_radius = 0.06; cm.bottom_radius = 0.06; cm.height = 0.02; plate.mesh = cm
	plate.position = Vector3(-0.05, 0.03, 0); var pm := StandardMaterial3D.new(); pm.albedo_color = Color("f0efe9"); plate.material_override = pm; g.add_child(plate)
	socket.add_child(g)

func _warm() -> void:
	var we := WorldEnvironment.new(); var e := Environment.new()
	e.background_mode = Environment.BG_COLOR; e.background_color = Color("1c1712")
	e.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR; e.ambient_light_color = Color("caa981"); e.ambient_light_energy = 0.5
	e.tonemap_mode = Environment.TONE_MAPPER_ACES; e.ssao_enabled = true; we.environment = e; add_child(we)
	var sun := DirectionalLight3D.new(); sun.rotation_degrees = Vector3(-48, -35, 0); sun.light_color = Color("ffdcae"); sun.light_energy = 1.2; sun.shadow_enabled = true; add_child(sun)
	var kit := SpotLight3D.new(); kit.position = Vector3(-1, 3.4, -3.6); kit.rotation_degrees = Vector3(-90, 0, 0); kit.light_color = Color("cfe0ff"); kit.light_energy = 5.0; kit.spot_range = 8.0; kit.spot_angle = 60.0; add_child(kit)

func _arg(key: String, d: String) -> String:
	for a in OS.get_cmdline_user_args():
		if a.begins_with("--%s=" % key): return a.split("=", 1)[1]
	return d

func _find(n, t):
	if n.get_class() == t: return n
	for c in n.get_children():
		var r = _find(c, t)
		if r: return r
	return null
