extends Node3D
## Rig/animation review: loads CHAR_Base profiles, plays a clip, renders for deformation
## inspection. Args (after --): --clip=Idle --seek=0.3 --closeup=1 --char=CHAR_Base_Average
## VisualOnly.

func _ready() -> void:
	_warm()
	var clip := _arg("clip", "Idle")
	var closeup := _arg("closeup", "") != ""
	var single := _arg("char", "")
	var chars := []
	if single != "":
		chars = [single]
	else:
		chars = ["CHAR_Base_Slim", "CHAR_Base_Average", "CHAR_Base_Broad"]
	var x := -(chars.size() - 1) * 0.9
	var i := 0
	for c in chars:
		var packed = load("res://assets/generated/%s.glb" % c)
		if packed:
			var inst = packed.instantiate()
			inst.position = Vector3(x + i * 1.8, 0, 0)
			add_child(inst)
			var ap := _find(inst, "AnimationPlayer") as AnimationPlayer
			if ap and ap.has_animation(clip):
				ap.play(clip)
				ap.seek(_arg("seek", "0.4").to_float() + i * 0.3, true)
			var lbl := Placeholder.label(c.replace("CHAR_Base_", ""), 0.14, Color("e8dcc2"))
			lbl.position = inst.position + Vector3(0, 1.95, 0)
			add_child(lbl)
		i += 1
	var floor := Placeholder.floor_tile(Vector2(8, 4), Color("2c2620"))
	add_child(floor)
	var cam := Camera3D.new(); add_child(cam); cam.current = true
	if closeup:
		cam.position = Vector3(0.9, 1.25, 1.4); cam.look_at(Vector3(0, 1.15, 0))
	else:
		cam.position = Vector3(0, 1.3, 4.2); cam.look_at(Vector3(0, 0.95, 0))

func _warm() -> void:
	var we := WorldEnvironment.new(); var e := Environment.new()
	e.background_mode = Environment.BG_COLOR; e.background_color = Color("20242b")
	e.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	e.ambient_light_color = Color("b4bccb"); e.ambient_light_energy = 0.6
	e.tonemap_mode = Environment.TONE_MAPPER_ACES; e.ssao_enabled = true
	we.environment = e; add_child(we)
	var sun := DirectionalLight3D.new(); sun.rotation_degrees = Vector3(-42, -38, 0)
	sun.light_energy = 1.35; sun.shadow_enabled = true; add_child(sun)
	var fill := DirectionalLight3D.new(); fill.rotation_degrees = Vector3(-20, 150, 0)
	fill.light_energy = 0.35; add_child(fill)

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
