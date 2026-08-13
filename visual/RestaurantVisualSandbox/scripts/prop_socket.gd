extends Node3D
## Loop-5 prop sockets: attach a tray (server, cupped hand) or a tool/utensil (cook, closed
## fist) to hand_r via BoneAttachment3D so the prop tracks the hand and sits in the grip.
## Args: --char --clip=carry|hold --prop=tray|tool --closeup=1 --ox/--oy/--oz --rx/--ry/--rz
const GEN := "res://assets/generated/%s.glb"
const CLIP := {"idle": "Idle", "walk": "Walk", "reach": "PickUp_Table", "sit": "Sitting_Idle",
	"carry": "ServeCarry", "hold": "CookHold", "walkcarry": "WalkCarry", "eat": "Eat",
	"checklist": "CheckList", "greet": "Greet", "gesture": "GestureDining", "apologetic": "Apologetic",
	"tubhold": "TubHold", "tubcarry": "TubCarry", "wipe": "Wipe"}

func _ready() -> void:
	_warm()
	add_child(Placeholder.floor_tile(Vector2(6, 4), Color("2c2620")))
	var char: String = _arg("char", "CHAR_Hybrid_Server_Average")
	var clip: String = CLIP.get(_arg("clip", "carry"), "ServeCarry")
	var prop: String = _arg("prop", "tray")
	var packed = load(GEN % char)
	var n = packed.instantiate(); add_child(n)
	var sk := _find(n, "Skeleton3D") as Skeleton3D
	var ap := _find(n, "AnimationPlayer") as AnimationPlayer
	if sk:
		var bone := _arg("bone", "hand_r")
		var socket := BoneAttachment3D.new(); socket.name = "SOCKET_" + bone
		sk.add_child(socket); socket.bone_name = bone
		var item: Node3D
		var dox := "0.0"; var doy := "0.02"; var doz := "0.0"; var drx := "0"; var dry := "0"
		if prop == "tool":
			item = _tool(); doz = "0.06"
		elif prop == "food":
			item = _food(); dox = "0.0"; doy = "0.04"; doz = "0.10"
		elif prop == "clipboard":
			item = _clipboard(); doy = "0.06"; doz = "0.10"; drx = "-55"
		elif prop == "cloth":
			item = _cloth(); doy = "0.02"; doz = "0.06"
		elif prop == "tub":
			item = _tub(true)   # socketed to a torso bone (spine_02) via --bone=spine_02
			dox = "0.0"; doy = "-0.18"; doz = "0.34"
		else:
			item = _tray(); doy = "0.03"; doz = "0.14"; drx = "-20"   # rest tray level, forward on the hand
		item.position = Vector3(_f("ox", dox), _f("oy", doy), _f("oz", doz))
		item.rotation_degrees = Vector3(_f("rx", drx), _f("ry", dry), _f("rz", "0"))
		socket.add_child(item)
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
		cam.position = Vector3(0.62, 1.2, 1.15); cam.look_at(Vector3(0.0, 1.02, 0.28))
	else:
		cam.position = Vector3(0.4, 1.15, 3.0); cam.look_at(Vector3(0, 0.95, 0))

func _tray() -> Node3D:
	var g := Node3D.new()
	var t := _box(Vector3(0.30, 0.02, 0.24), Color("cfd8e3")); g.add_child(t)
	var plate := _cyl(0.07, 0.02, Color("f0efe9")); plate.position = Vector3(-0.06, 0.03, 0); g.add_child(plate)
	var glass := _cyl(0.03, 0.09, Color("bfe0e8")); glass.position = Vector3(0.08, 0.06, 0.03); g.add_child(glass)
	return g

func _clipboard() -> Node3D:
	var g := Node3D.new()
	var board := _box(Vector3(0.19, 0.012, 0.25), Color("b98a52")); g.add_child(board)
	var paper := _box(Vector3(0.15, 0.004, 0.20), Color("f4f1e8")); paper.position = Vector3(0, 0.009, 0.005); g.add_child(paper)
	var clasp := _box(Vector3(0.07, 0.018, 0.025), Color("9aa0a6")); clasp.position = Vector3(0, 0.013, 0.10); g.add_child(clasp)
	return g

func _cloth() -> Node3D:
	var g := Node3D.new()
	var c := _box(Vector3(0.12, 0.018, 0.12), Color("dfe2e8")); g.add_child(c)
	var fold := _box(Vector3(0.12, 0.012, 0.05), Color("cfd3da")); fold.position = Vector3(0, 0.014, 0.02); g.add_child(fold)
	return g

func _tub(loaded: bool) -> Node3D:
	# open bus tub carried two-handed by its side handles; loaded => dirty dishes above the rim.
	# ~0.5 m wide so the hands grip the end handles where the arms naturally hang.
	var g := Node3D.new(); var col := Color("41454b")
	var fl := _box(Vector3(0.50, 0.02, 0.27), col); fl.position = Vector3(0, -0.09, 0); g.add_child(fl)
	for sx in [-1, 1]:
		var w := _box(Vector3(0.02, 0.18, 0.27), col); w.position = Vector3(sx * 0.25, 0, 0); g.add_child(w)
		var handle := _box(Vector3(0.05, 0.03, 0.12), Color("2b2e33")); handle.position = Vector3(sx * 0.275, 0.05, 0); g.add_child(handle)
	for sz in [-1, 1]:
		var w2 := _box(Vector3(0.50, 0.18, 0.02), col); w2.position = Vector3(0, 0, sz * 0.135); g.add_child(w2)
	if loaded:
		var p1 := _cyl(0.075, 0.02, Color("e8e4d8")); p1.position = Vector3(-0.12, 0.06, 0.02); g.add_child(p1)
		var p2 := _cyl(0.065, 0.02, Color("ded9cc")); p2.position = Vector3(0.04, 0.05, -0.03); g.add_child(p2)
		var gl := _cyl(0.028, 0.09, Color("bfe0e8")); gl.position = Vector3(0.14, 0.10, 0.05); g.add_child(gl)
	return g

func _food() -> Node3D:
	# a fork held in the hand with a food morsel on the tines — makes "eating" unambiguous
	var g := Node3D.new()
	var handle := _cyl(0.008, 0.16, Color("d8d8dc")); handle.rotation_degrees = Vector3(90, 0, 0); g.add_child(handle)
	var tines := _box(Vector3(0.03, 0.006, 0.05), Color("d8d8dc")); tines.position = Vector3(0, 0, 0.10); g.add_child(tines)
	var morsel := _sphere(0.022, Color("b5651d")); morsel.position = Vector3(0, 0.02, 0.11); g.add_child(morsel)
	return g

func _sphere(r: float, c: Color) -> MeshInstance3D:
	var mi := MeshInstance3D.new(); var sm := SphereMesh.new(); sm.radius = r; sm.height = r * 2.0; mi.mesh = sm
	var m := StandardMaterial3D.new(); m.albedo_color = c; mi.material_override = m; return mi

func _tool() -> Node3D:
	# a spatula/ladle: a thin handle held THROUGH the fist + a head at the end
	var g := Node3D.new()
	var handle := _cyl(0.014, 0.34, Color("6b4a2a")); handle.rotation_degrees = Vector3(90, 0, 0); g.add_child(handle)
	var head := _box(Vector3(0.07, 0.012, 0.10), Color("b8b8bc")); head.position = Vector3(0, 0, 0.22); g.add_child(head)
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
func _f(k: String, d: String) -> float:
	return float(_arg(k, d))
