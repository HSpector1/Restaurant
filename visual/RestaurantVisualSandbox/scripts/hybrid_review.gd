extends Node3D
## Loop-4 hybrid review. Args: --mode=lineup|clip|compare --char=NAME --clip=idle|walk|sit|reach --closeup=1
const GEN := "res://assets/generated/%s.glb"
const CLIP := {"idle": "Idle", "walk": "Walk", "sit": "Sitting_Idle", "reach": "PickUp_Table",
	"eat": "Eat", "impatient": "Impatient", "seek": "SeekAttention", "sitenter": "Sitting_Enter",
	"sitexit": "Sitting_Exit", "queue": "Idle", "carry": "ServeCarry", "hold": "CookHold",
	"checklist": "CheckList", "greet": "Greet", "gesture": "GestureDining", "apologetic": "Apologetic",
	"tubhold": "TubHold", "tubcarry": "TubCarry", "wipe": "Wipe", "walkformal": "Walk_Formal",
	"talk": "Idle_Talking", "jog": "Jog_Fwd", "kneel": "Fixing_Kneeling"}

func _ready() -> void:
	_warm()
	add_child(Placeholder.floor_tile(Vector2(8, 5), Color("2c2620")))
	var mode := _arg("mode", "lineup")
	var clip := _arg("clip", "idle")
	var cam := Camera3D.new(); add_child(cam); cam.current = true
	if mode == "reel":
		var ch := _arg("char", "CHAR_Hybrid_Host_Average")
		var clips := _arg("clips", "idle,walk").split(",")
		var x := -(clips.size() - 1) * 0.8
		for cl in clips:
			_spawn(ch, Vector3(x, 0, 0), CLIP.get(cl, "Idle")); _lab(cl, Vector3(x, 2.0, 0), Color("e8dcc2")); x += 1.6
		cam.position = Vector3(0, 1.35, 1.6 + clips.size() * 0.9); cam.look_at(Vector3(0, 1.0, 0))
		return
	if mode == "family":
		var fam := [["CHAR_Hybrid_Host_Average", "Host"], ["CHAR_Hybrid_Server_Average", "Server"],
			["CHAR_Hybrid_Cook_Average", "Cook"], ["CHAR_Hybrid_Busser_Average", "Busser"],
			["CHAR_Hybrid_Customer_V1", "Customer"]]
		var fx := -3.2
		for e in fam:
			_spawn(e[0], Vector3(fx, 0, 0), "Idle"); _lab(e[1], Vector3(fx, 2.05, 0), Color("e8dcc2")); fx += 1.6
		cam.position = Vector3(0, 1.4, 5.6); cam.look_at(Vector3(0, 0.95, 0))
		return
	if mode == "bodyline":
		var pre := _arg("prefix", "CHAR_Hybrid_Host")
		var bx := -1.8
		for suf in ["_Average", "_Slim", "_Broad"]:
			_spawn(pre + suf, Vector3(bx, 0, 0), CLIP.get(clip, "Idle")); _lab(suf.substr(1), Vector3(bx, 2.05, 0), Color("e8dcc2")); bx += 1.6
		cam.position = Vector3(0, 1.35, 4.4); cam.look_at(Vector3(0, 1.0, 0))
		return
	if mode == "pop":
		var chars := ["CHAR_Hybrid_Customer_V1", "CHAR_Hybrid_Customer_V2", "CHAR_Hybrid_Customer_V3",
			"CHAR_Hybrid_Customer_V4", "CHAR_Hybrid_Customer_V5", "CHAR_Hybrid_Customer_V6"]
		var poses := (["Idle", "Idle", "Idle", "Idle", "Idle", "Idle"] if clip == "idle"
			else ["Sitting_Idle", "Eat", "SeekAttention", "Impatient", "Sitting_Idle", "Eat"])
		var x := -3.1
		for i in chars.size():
			_spawn(chars[i], Vector3(x, 0, 0), poses[i]); _lab("V%d" % (i + 1), Vector3(x, 2.0, 0), Color("e8dcc2")); x += 1.24
		cam.position = Vector3(0, 1.5, 5.4); cam.look_at(Vector3(0, 0.9, 0))
	elif mode == "lineup":
		var chars := ["CHAR_Hybrid_Server_Average", "CHAR_Hybrid_Server_Slim", "CHAR_Hybrid_Cook_Average", "CHAR_Hybrid_Cook_Broad"]
		var x := -2.4
		for c in chars:
			_spawn(c, Vector3(x, 0, 0), "Idle"); _lab(c.replace("CHAR_Hybrid_", ""), Vector3(x, 2.1, 0), Color("e8dcc2")); x += 1.6
		cam.position = Vector3(0, 1.35, 4.6); cam.look_at(Vector3(0, 1.0, 0))
	elif mode == "compare":
		_spawn("CHAR_Base_Average", Vector3(-0.9, 0, 0), CLIP.get(clip, "Idle")); _lab("A procedural", Vector3(-0.9, 2.05, 0), Color("ffd166"))
		_spawn(_arg("char", "CHAR_Hybrid_Server_Average"), Vector3(0.9, 0, 0), CLIP.get(clip, "Idle")); _lab("C hybrid", Vector3(0.9, 2.05, 0), Color("52b788"))
		cam.position = Vector3(0, 1.15, 3.7); cam.look_at(Vector3(0, 0.95, 0))
	elif mode == "twoup":
		_spawn(_arg("a", "CHAR_Hybrid_Customer_V1"), Vector3(-0.85, 0, 0), CLIP.get(clip, "Idle")); _lab(_arg("la", "LOD0"), Vector3(-0.85, 2.05, 0), Color("ffd166"))
		_spawn(_arg("b", "CHAR_Hybrid_Customer_V1_LOD1"), Vector3(0.85, 0, 0), CLIP.get(clip, "Idle")); _lab(_arg("lb", "LOD1"), Vector3(0.85, 2.05, 0), Color("52b788"))
		cam.position = Vector3(0, 1.05, 3.4); cam.look_at(Vector3(0, 0.85, 0))
	else:
		var ch := _arg("char", "CHAR_Hybrid_Cook_Average")
		_spawn(ch, Vector3.ZERO, CLIP.get(clip, "Idle"))
		if _arg("closeup", "") != "":
			cam.position = Vector3(0.85, 1.3, 1.5); cam.look_at(Vector3(0, 1.1, 0))
		else:
			cam.position = Vector3(0, 1.1, 3.2); cam.look_at(Vector3(0, 0.95, 0))

func _spawn(name: String, pos: Vector3, clip: String) -> Node3D:
	var packed = load(GEN % name)
	if packed == null:
		_lab("MISSING " + name, pos + Vector3(0, 1, 0), Color.RED); return Node3D.new()
	var n = packed.instantiate(); n.position = pos; add_child(n)
	var ap := _find(n, "AnimationPlayer") as AnimationPlayer
	if ap:
		var real := clip
		if not ap.has_animation(real):
			for a in ap.get_animation_list():
				if String(a).findn(clip) >= 0: real = a; break
		if ap.has_animation(real):
			ap.get_animation(real).loop_mode = Animation.LOOP_LINEAR
			ap.play(real); ap.seek(0.6, true)
	return n

func _lab(t, pos, col): var l := Placeholder.label(t, 0.13, col); l.position = pos; add_child(l)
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
func _arg(key: String, d: String) -> String:
	for a in OS.get_cmdline_user_args():
		if a.begins_with("--%s=" % key): return a.split("=", 1)[1]
	return d
