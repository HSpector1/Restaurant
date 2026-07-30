extends Node3D
## Loop-4 prop sockets: attach a tray/plate to the hand_r bone via BoneAttachment3D so it
## tracks the hand across clips (carry / reach). Args: --char --clip=walk|reach|idle --closeup=1
const GEN := "res://assets/generated/%s.glb"
const CLIP := {"idle": "Idle", "walk": "Walk", "reach": "PickUp_Table", "sit": "Sitting_Idle"}

func _ready() -> void:
	_warm()
	add_child(Placeholder.floor_tile(Vector2(6, 4), Color("2c2620")))
	var char: String = _arg("char", "CHAR_Hybrid_Server_Average")
	var clip: String = CLIP.get(_arg("clip", "walk"), "Walk")
	var packed = load(GEN % char)
	var n = packed.instantiate(); add_child(n)
	var sk := _find(n, "Skeleton3D") as Skeleton3D
	var ap := _find(n, "AnimationPlayer") as AnimationPlayer
	# --- standardized prop socket: tray on hand_r ---
	if sk:
		var socket := BoneAttachment3D.new()
		socket.name = "SOCKET_hand_r"
		sk.add_child(socket)
		socket.bone_name = "hand_r"
		var tray := _tray()
		tray.position = Vector3(0.02, 0.02, 0.0)   # in the palm
		tray.rotation_degrees = Vector3(0, 0, 0)
		socket.add_child(tray)
	if ap:
		var real := clip
		if not ap.has_animation(real):
			for a in ap.get_animation_list():
				if String(a).findn(clip) >= 0: real = a; break
		if ap.has_animation(real):
			ap.get_animation(real).loop_mode = Animation.LOOP_LINEAR
			ap.play(real); ap.seek(0.55, true)
	var cam := Camera3D.new(); add_child(cam); cam.current = true
	if _arg("closeup", "") != "":
		cam.position = Vector3(0.7, 1.15, 1.1); cam.look_at(Vector3(0.1, 0.95, 0.15))
	else:
		cam.position = Vector3(0.4, 1.15, 3.0); cam.look_at(Vector3(0, 0.95, 0))

func _tray() -> Node3D:
	var g := Node3D.new()
	var t := _box(Vector3(0.30, 0.03, 0.24), Color("cfd8e3")); g.add_child(t)
	var plate := _cyl(0.07, 0.02, Color("f0efe9")); plate.position = Vector3(-0.06, 0.03, 0); g.add_child(plate)
	var glass := _cyl(0.03, 0.09, Color("bfe0e8")); glass.position = Vector3(0.08, 0.06, 0.03); g.add_child(glass)
	return g

func _box(s: Vector3, c: Color) -> MeshInstance3D:
	var mi := MeshInstance3D.new(); var b := BoxMesh.new(); b.size = s; mi.mesh = b
	var m := StandardMaterial3D.new(); m.albedo_color = c; mi.material_override = m; return mi
func _cyl(r: float, h: float, c: Color) -> MeshInstance3D:
	var mi := MeshInstance3D.new(); var cm := CylinderMesh.new(); cm.top_radius = r; cm.bottom_radius = r; cm.height = h; mi.mesh = cm
	var m := StandardMaterial3D.new(); m.albedo_color = c; mi.material_override = m; return mi
func _warm():
	var we := WorldEnvironment.new(); var e := Environment.new()
	e.background_mode = Environment.BG_COLOR; e.background_color = Color("20242b")
	e.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR; e.ambient_light_color = Color("b4bccb"); e.ambient_light_energy = 0.6
	e.tonemap_mode = Environment.TONE_MAPPER_ACES; e.ssao_enabled = true; we.environment = e; add_child(we)
	var sun := DirectionalLight3D.new(); sun.rotation_degrees = Vector3(-42, -38, 0); sun.light_energy = 1.35; sun.shadow_enabled = true; add_child(sun)
	var fill := DirectionalLight3D.new(); fill.rotation_degrees = Vector3(-20, 150, 0); fill.light_energy = 0.35; add_child(fill)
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
