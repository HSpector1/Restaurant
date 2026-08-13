extends Node3D
## Loop 6 — physical table-state lineup: five tables in a row, one per lifecycle state, so the
## non-colour (silhouette/prop) language can be checked and greyscaled. VisualOnly, scripted.
## States L->R: AVAILABLE, OCCUPIED, DIRTY, BEING-CLEANED, RESET/READY.
const GEN := "res://assets/generated/%s.glb"
const STATES := ["available", "occupied", "dirty", "cleaning", "reset"]
const LABELS := ["AVAILABLE", "OCCUPIED", "DIRTY", "BEING CLEANED", "RESET / READY"]

func _ready() -> void:
	_warm()
	var floor := MeshInstance3D.new(); var pm := PlaneMesh.new(); pm.size = Vector2(16, 6); floor.mesh = pm
	floor.material_override = _mat(Color("6b4a30")); add_child(floor)
	var x := -6.0
	for i in STATES.size():
		_table(Vector3(x, 0, 0), STATES[i], i)
		_lab(LABELS[i], Vector3(x, 2.1, 0))
		x += 3.0
	var cam := Camera3D.new(); add_child(cam); cam.current = true
	cam.position = Vector3(0, 2.7, 5.2); cam.look_at(Vector3(0, 0.55, -0.15))

func _table(c: Vector3, state: String, idx: int) -> void:
	var top := 0.75
	# table top + a pedestal
	_boxp(Vector3(c.x, top, c.z), Vector3(1.0, 0.06, 0.8), Color("8a6a44"))
	_boxp(Vector3(c.x, top * 0.5, c.z), Vector3(0.12, top, 0.12), Color("6b4a30"))
	var seats: Array[Vector3] = [c + Vector3(-0.62, 0, 0), c + Vector3(0.62, 0, 0)]
	# chairs (tucked unless dirty/cleaning)
	for s in seats:
		var pushed := state == "dirty" or state == "cleaning"
		var dir := (s - c); dir.y = 0; dir = dir.normalized()
		var cp: Vector3 = s + (dir * 0.30 if pushed else Vector3.ZERO)
		var yaw := (0.6 if pushed else 0.0)
		var seat := _boxp(Vector3(cp.x, 0.45, cp.z), Vector3(0.34, 0.05, 0.34), Color("6b4a30")); seat.rotation.y = yaw
		var back := _boxp(Vector3(cp.x - dir.x * 0.16, 0.66, cp.z - dir.z * 0.16), Vector3(0.34, 0.36, 0.05), Color("5c3f28")); back.rotation.y = yaw
	if state == "available" or state == "reset":
		for s in seats:
			var d := (c - s).normalized() * 0.28
			_disc(Vector3(s.x + d.x, top + 0.04, s.z + d.z), 0.10, Color("efe9dc"))
			_boxp(Vector3(s.x + d.x + 0.14, top + 0.04, s.z + d.z), Vector3(0.05, 0.02, 0.08), Color("d8d2c2"))
		if state == "reset":
			var pip := _disc(Vector3(c.x, top + 0.16, c.z), 0.05, Color("00b4d8")); pip.rotation_degrees.x = 90  # restrained ready marker
	elif state == "occupied":
		for i in seats.size():
			_spawn(["CHAR_Hybrid_Customer_V1", "CHAR_Hybrid_Customer_V4"][i], seats[i], (90 if i == 0 else -90) + 180, ["Sitting_Idle", "Eat"][i])
			var d2 := (c - seats[i]).normalized() * 0.28
			_disc(Vector3(seats[i].x + d2.x, top + 0.04, seats[i].z + d2.z), 0.10, Color("e6ddc8"))
			_cylp(Vector3(seats[i].x + d2.x, top + 0.08, seats[i].z + d2.z), 0.03, 0.06, Color("b5651d"))
	elif state == "dirty" or state == "cleaning":
		_cylp(Vector3(c.x - 0.06, top + 0.10, c.z + 0.04), 0.11, 0.12, Color("6f6250"))   # stacked plates
		for i in 3:
			var a := TAU * float(i) / 3.0 + 0.6
			var off := Vector3(cos(a) * 0.28, 0, sin(a) * 0.2)
			_disc(Vector3(c.x + off.x, top + 0.04, c.z + off.z), 0.09, Color("7d6f5a"), 18.0 + i * 9)
			_cylp(Vector3(c.x + off.x * 1.1, top + 0.10, c.z + off.z * 1.1), 0.03, 0.12, Color("5f7078"))
		if state == "cleaning":
			var busser := _spawn("CHAR_Hybrid_Busser_Average", c + Vector3(0, 0, 0.95), 0, "Wipe")
			var sk := _find(busser, "Skeleton3D") as Skeleton3D
			if sk:
				var socket := BoneAttachment3D.new(); sk.add_child(socket); socket.bone_name = "hand_r"
				var cloth := _cloth(); cloth.position = Vector3(0, 0.02, 0.06); socket.add_child(cloth)
			_tub_beside(c + Vector3(0.75, 0.42, 0.5), true)

func _spawn(name: String, pos: Vector3, yaw: float, clip: String) -> Node3D:
	var packed = load(GEN % name)
	if packed == null: return Node3D.new()
	var n = packed.instantiate(); n.position = pos; n.rotation.y = deg_to_rad(yaw); add_child(n)
	var ap := _find(n, "AnimationPlayer") as AnimationPlayer
	if ap:
		var real := clip
		if not ap.has_animation(real):
			for a in ap.get_animation_list():
				if String(a).findn(clip) >= 0: real = a; break
		if ap.has_animation(real): ap.get_animation(real).loop_mode = Animation.LOOP_LINEAR; ap.play(real); ap.seek(0.4, true)
	return n

func _tub_beside(pos: Vector3, loaded: bool) -> void:
	var col := Color("41454b")
	_boxp(pos + Vector3(0, -0.09, 0), Vector3(0.5, 0.02, 0.27), col)
	for sx in [-1, 1]:
		_boxp(pos + Vector3(sx * 0.25, 0, 0), Vector3(0.02, 0.18, 0.27), col)
	for sz in [-1, 1]:
		_boxp(pos + Vector3(0, 0, sz * 0.135), Vector3(0.5, 0.18, 0.02), col)
	if loaded:
		for i in 3:
			_cylp(pos + Vector3(-0.13 + i * 0.12, 0.06, 0), 0.07, 0.02, Color("e2ddce"))

func _disc(pos: Vector3, r: float, c: Color, tilt := 0.0) -> MeshInstance3D:
	var mi := MeshInstance3D.new(); var cm := CylinderMesh.new(); cm.top_radius = r; cm.bottom_radius = r; cm.height = 0.02; mi.mesh = cm
	mi.material_override = _mat(c); mi.position = pos; mi.rotation_degrees.z = tilt; add_child(mi); return mi
func _cylp(pos: Vector3, r: float, h: float, c: Color) -> MeshInstance3D:
	var mi := MeshInstance3D.new(); var cm := CylinderMesh.new(); cm.top_radius = r; cm.bottom_radius = r; cm.height = h; mi.mesh = cm
	mi.material_override = _mat(c); mi.position = pos; add_child(mi); return mi
func _boxp(pos: Vector3, s: Vector3, c: Color, tilt := 0.0) -> MeshInstance3D:
	var mi := MeshInstance3D.new(); var b := BoxMesh.new(); b.size = s; mi.mesh = b
	mi.material_override = _mat(c); mi.position = pos; mi.rotation_degrees.y = tilt; add_child(mi); return mi
func _cloth() -> Node3D:
	var g := Node3D.new(); var c := MeshInstance3D.new(); var cb := BoxMesh.new(); cb.size = Vector3(0.12, 0.018, 0.12); c.mesh = cb; c.material_override = _mat(Color("dfe2e8")); g.add_child(c); return g
func _mat(c: Color) -> StandardMaterial3D:
	var m := StandardMaterial3D.new(); m.albedo_color = c; m.roughness = 0.85; return m
func _lab(t: String, pos: Vector3) -> void:
	var l := Placeholder.label(t, 0.16, Color("f0e8d6")); l.position = pos; add_child(l)
func _warm() -> void:
	var we := WorldEnvironment.new(); var e := Environment.new()
	e.background_mode = Environment.BG_COLOR; e.background_color = Color("20242b")
	e.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR; e.ambient_light_color = Color("b4bccb"); e.ambient_light_energy = 0.65
	e.tonemap_mode = Environment.TONE_MAPPER_ACES; we.environment = e; add_child(we)
	var sun := DirectionalLight3D.new(); sun.rotation_degrees = Vector3(-50, -40, 0); sun.light_energy = 1.2; sun.shadow_enabled = true; add_child(sun)
func _find(n, t):
	if n.get_class() == t: return n
	for c in n.get_children():
		var r = _find(c, t)
		if r: return r
	return null
