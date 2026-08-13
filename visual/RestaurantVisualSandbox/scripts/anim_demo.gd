extends Node3D
## Locomotion demo: a rigged character walks a waypoint loop at the management camera,
## facing movement, feet on the floor, playing the Walk clip. VisualOnly.
## Args: --clip=Walk --speed=1.4 --rec_orbit=0

var actor: Node3D
var ap: AnimationPlayer
var path := [Vector3(-2.5, 0, -1.5), Vector3(2.5, 0, -1.5), Vector3(2.5, 0, 1.5), Vector3(-2.5, 0, 1.5)]
var wp := 0
var speed := 1.4
var rig: CameraRig

func _ready() -> void:
	_warm()
	var floor := Placeholder.floor_tile(Vector2(9, 7), Color("2f2620"))
	add_child(floor)
	_grid()
	var packed = load("res://assets/generated/CHAR_Base_Average.glb")
	actor = packed.instantiate()
	actor.position = path[0]
	add_child(actor)
	ap = _find(actor, "AnimationPlayer")
	var clip := _arg("clip", "Walk")
	speed = _arg("speed", "1.4").to_float()
	if ap and ap.has_animation(clip):
		var a := ap.get_animation(clip)
		a.loop_mode = Animation.LOOP_LINEAR
		ap.play(clip)
	rig = CameraRig.new(); add_child(rig); rig.interactive = false
	rig.set_mode(CameraRig.Mode.ORBIT_B)
	rig.frame(Vector3(0, 0.6, 0), 24.0, 24.0, 8.5)

func _process(dt: float) -> void:
	if not actor:
		return
	var target: Vector3 = path[wp]
	var to := target - actor.position
	to.y = 0.0
	if to.length() < 0.15:
		wp = (wp + 1) % path.size()
	else:
		var dir := to.normalized()
		actor.position += dir * speed * dt
		actor.position.y = 0.0
		actor.rotation.y = atan2(dir.x, dir.z)

func _grid() -> void:
	var mat := StandardMaterial3D.new(); mat.albedo_color = Color("3a2f26"); mat.flags_unshaded = true
	for i in range(-4, 5):
		var m := MeshInstance3D.new(); var b := BoxMesh.new(); b.size = Vector3(0.02, 0.001, 7)
		m.mesh = b; m.material_override = mat; m.position = Vector3(i, 0.01, 0); add_child(m)

func _warm() -> void:
	var we := WorldEnvironment.new(); var e := Environment.new()
	e.background_mode = Environment.BG_COLOR; e.background_color = Color("1e222a")
	e.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	e.ambient_light_color = Color("b4bccb"); e.ambient_light_energy = 0.6
	e.tonemap_mode = Environment.TONE_MAPPER_ACES; e.ssao_enabled = true
	we.environment = e; add_child(we)
	var sun := DirectionalLight3D.new(); sun.rotation_degrees = Vector3(-45, -40, 0)
	sun.light_energy = 1.3; sun.shadow_enabled = true; add_child(sun)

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
