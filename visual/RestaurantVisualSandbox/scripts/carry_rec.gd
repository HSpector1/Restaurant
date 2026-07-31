extends Node3D
## Loop-5 remediation: continuous tray-carry recording. Server plays WalkCarry (legs walk,
## right arm pinned in carry pose) with a tray socketed on hand_r so it stays gripped across
## the whole walk cycle. Run with: --write-movie <path> --fixed-fps 30 (auto-quits ~2.4s).
func _ready() -> void:
	_warm()
	add_child(Placeholder.floor_tile(Vector2(8, 5), Color("2c2620")))
	var n = load("res://assets/generated/CHAR_Hybrid_Server_Average.glb").instantiate()
	add_child(n)
	var sk := _find(n, "Skeleton3D") as Skeleton3D
	if sk:
		var socket := BoneAttachment3D.new(); sk.add_child(socket); socket.bone_name = "hand_r"
		var g := Node3D.new(); g.position = Vector3(0.0, 0.03, 0.14); g.rotation_degrees = Vector3(-20, 0, 0)
		var t := MeshInstance3D.new(); var bm := BoxMesh.new(); bm.size = Vector3(0.30, 0.02, 0.24); t.mesh = bm
		var m := StandardMaterial3D.new(); m.albedo_color = Color("cfd8e3"); t.material_override = m; g.add_child(t)
		var plate := MeshInstance3D.new(); var cm := CylinderMesh.new(); cm.top_radius = 0.06; cm.bottom_radius = 0.06; cm.height = 0.02; plate.mesh = cm
		plate.position = Vector3(-0.05, 0.03, 0); var pmm := StandardMaterial3D.new(); pmm.albedo_color = Color("f0efe9"); plate.material_override = pmm; g.add_child(plate)
		var glass := MeshInstance3D.new(); var gm := CylinderMesh.new(); gm.top_radius = 0.028; gm.bottom_radius = 0.028; gm.height = 0.09; glass.mesh = gm
		glass.position = Vector3(0.07, 0.06, 0.03); var gmm := StandardMaterial3D.new(); gmm.albedo_color = Color("bfe0e8"); glass.material_override = gmm; g.add_child(glass)
		socket.add_child(g)
	var ap := _find(n, "AnimationPlayer") as AnimationPlayer
	if ap and ap.has_animation("WalkCarry"):
		ap.get_animation("WalkCarry").loop_mode = Animation.LOOP_LINEAR; ap.play("WalkCarry")
	var cam := Camera3D.new(); add_child(cam); cam.current = true
	cam.position = Vector3(2.3, 1.25, 2.5); cam.look_at(Vector3(0, 1.0, 0))
	get_tree().create_timer(2.4).timeout.connect(func(): get_tree().quit())
func _warm() -> void:
	var we := WorldEnvironment.new(); var e := Environment.new()
	e.background_mode = Environment.BG_COLOR; e.background_color = Color("20242b")
	e.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR; e.ambient_light_color = Color("b4bccb"); e.ambient_light_energy = 0.6
	e.tonemap_mode = Environment.TONE_MAPPER_ACES; e.ssao_enabled = true; we.environment = e; add_child(we)
	var sun := DirectionalLight3D.new(); sun.rotation_degrees = Vector3(-42, -38, 0); sun.light_energy = 1.35; sun.shadow_enabled = true; add_child(sun)
	var fill := DirectionalLight3D.new(); fill.rotation_degrees = Vector3(-20, 150, 0); fill.light_energy = 0.35; add_child(fill)
func _find(nd, t):
	if nd.get_class() == t: return nd
	for c in nd.get_children():
		var r = _find(c, t)
		if r: return r
	return null
