extends Node3D
## Foundation decision spike: Candidate A (procedural CHAR_Base_Average) vs Candidate B
## (Quaternius UAL rigged base) vs Candidate C (customized UAL = hybrid identity test).
## Args: --mode=pair|closeup|custom  --clip=idle|walk|sit  --which=A|B
## VisualOnly. Raw UAL stays git-ignored; only rendered comparisons are committed.

const A_PATH := "res://assets/generated/CHAR_Base_Average.glb"
const B_PATH := "res://placeholders/_assetlab/UAL1_Standard.glb"
const CLIP_A := {"idle": "Idle", "walk": "Walk", "sit": "Sit"}
const CLIP_B := {"idle": "Idle", "walk": "Walk", "sit": "Sitting_Idle", "reach": "PickUp_Table"}
const ROLE := {"customer": Color("d9c7a3"), "server": Color("3a86ff")}

func _ready() -> void:
	_warm()
	var floor := Placeholder.floor_tile(Vector2(8, 5), Color("2c2620")); add_child(floor)
	var mode := _arg("mode", "pair")
	var clip := _arg("clip", "idle")
	var cam := Camera3D.new(); add_child(cam); cam.current = true
	if mode == "pair":
		var a := _spawn(A_PATH, Vector3(-0.8, 0, 0), CLIP_A.get(clip, "Idle"))
		var b := _spawn(B_PATH, Vector3(0.8, 0, 0), CLIP_B.get(clip, "Idle_Loop"))
		_label("A · procedural", Vector3(-0.8, 2.05, 0), Color("ffd166"))
		_label("B · Quaternius", Vector3(0.8, 2.05, 0), Color("8ecae6"))
		cam.position = Vector3(0, 1.15, 3.6); cam.look_at(Vector3(0, 0.95, 0))
	elif mode == "closeup":
		var which := _arg("which", "B")
		var n = _spawn(A_PATH if which == "A" else B_PATH, Vector3.ZERO, CLIP_A.get(clip, "Idle") if which == "A" else CLIP_B.get(clip, "Idle_Loop"))
		cam.position = Vector3(0.85, 1.3, 1.35); cam.look_at(Vector3(0, 1.15, 0))
	elif mode == "custom":
		# Candidate C representative: UAL rig + restaurant identity (recolor + apron + tray)
		var b := _spawn(B_PATH, Vector3(0, 0, 0), "Idle")
		_tint(b, ROLE["server"])
		var apron := _box(Vector3(0.34, 0.5, 0.06), Color("f2f0ea")); apron.position = Vector3(0, 0.62, 0.14); b.add_child(apron)
		var toque := _box(Vector3(0.2, 0.14, 0.2), Color("f7f7f4")); toque.position = Vector3(0, 1.78, 0); b.add_child(toque)
		_label("C · UAL + restaurant server identity", Vector3(0, 2.15, 0), Color("52b788"))
		cam.position = Vector3(0, 1.2, 3.2); cam.look_at(Vector3(0, 1.0, 0))

func _spawn(path: String, pos: Vector3, clip: String) -> Node3D:
	var packed = load(path)
	if packed == null:
		_label("MISSING: " + path, pos + Vector3(0, 1, 0), Color.RED); return Node3D.new()
	var n = packed.instantiate(); n.position = pos; add_child(n)
	var ap := _find(n, "AnimationPlayer") as AnimationPlayer
	if ap:
		var real := clip
		if not ap.has_animation(real):
			for a in ap.get_animation_list():
				if String(a).to_lower().findn(clip.to_lower()) >= 0:
					real = a; break
		if ap.has_animation(real):
			ap.get_animation(real).loop_mode = Animation.LOOP_LINEAR
			ap.play(real); ap.seek(0.6, true)
		else:
			print("[spike] no clip '%s' in %s" % [clip, path])
	return n

func _tint(n, c):
	if n is MeshInstance3D:
		var m := StandardMaterial3D.new(); m.albedo_color = c; m.roughness = 0.7; n.material_override = m
	for ch in n.get_children(): _tint(ch, c)

func _box(s: Vector3, c: Color) -> MeshInstance3D:
	var mi := MeshInstance3D.new(); var b := BoxMesh.new(); b.size = s; mi.mesh = b
	var m := StandardMaterial3D.new(); m.albedo_color = c; mi.material_override = m; return mi

func _label(t, pos, col):
	var l := Placeholder.label(t, 0.13, col); l.position = pos; add_child(l)

func _warm():
	var we := WorldEnvironment.new(); var e := Environment.new()
	e.background_mode = Environment.BG_COLOR; e.background_color = Color("20242b")
	e.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	e.ambient_light_color = Color("b4bccb"); e.ambient_light_energy = 0.6
	e.tonemap_mode = Environment.TONE_MAPPER_ACES; e.ssao_enabled = true
	we.environment = e; add_child(we)
	var sun := DirectionalLight3D.new(); sun.rotation_degrees = Vector3(-42, -38, 0)
	sun.light_energy = 1.35; sun.shadow_enabled = true; add_child(sun)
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
