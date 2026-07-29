extends Node3D
## Kit review: grids every generated GLB matching --prefix under assets/generated/,
## with name labels, warm light, and an orbit camera the capture harness renders.
## Iteration tool for the visual correction. VisualOnly.

func _ready() -> void:
	_warm_stage()
	var dir := "res://assets/generated/"
	var prefix := _arg("prefix", "")
	var files := []
	var da := DirAccess.open(dir)
	if da:
		for f in da.get_files():
			if f.ends_with(".glb") and (prefix == "" or f.begins_with(prefix)):
				files.append(f)
	files.sort()
	var n := files.size()
	var cols: int = max(1, int(ceil(sqrt(float(n)))))
	var sp := 2.2
	var minx := 999.0
	var maxx := -999.0
	var maxz := -999.0
	for i in n:
		var packed = load(dir + files[i])
		var col := i % cols
		var row := i / cols
		var pos := Vector3(col * sp - (cols - 1) * sp * 0.5, 0, row * sp)
		if packed:
			var inst = packed.instantiate()
			inst.position = pos
			add_child(inst)
		var lbl := Placeholder.label(files[i].replace(".glb", ""), 0.16, Color("f0e6d2"))
		lbl.position = pos + Vector3(0, 1.7, 0)
		add_child(lbl)
		minx = minf(minx, pos.x); maxx = maxf(maxx, pos.x); maxz = maxf(maxz, pos.z)
	var floor := Placeholder.floor_tile(Vector2((maxx - minx) + sp * 2.0, (maxz + sp * 2.0) + 2.0), Color("2e2620"))
	floor.position = Vector3((minx + maxx) * 0.5, 0.0, (maxz) * 0.5)
	add_child(floor)

	var rig := CameraRig.new()
	rig.interactive = false
	add_child(rig)
	rig.set_mode(CameraRig.Mode.ORBIT_B)
	var span: float = maxf((maxx - minx), maxz) + sp
	rig.frame(Vector3((minx + maxx) * 0.5, 0.5, (maxz) * 0.5), 22.0, 24.0, span * 1.1 + 4.0)

func _warm_stage() -> void:
	var we := WorldEnvironment.new()
	var env := Environment.new()
	env.background_mode = Environment.BG_COLOR
	env.background_color = Color("241c16")
	env.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	env.ambient_light_color = Color("c8b48c")
	env.ambient_light_energy = 0.55
	env.tonemap_mode = Environment.TONE_MAPPER_ACES
	env.tonemap_white = 6.0
	env.ssao_enabled = true
	we.environment = env
	add_child(we)
	var sun := DirectionalLight3D.new()
	sun.rotation_degrees = Vector3(-52, -42, 0)
	sun.light_color = Color("ffe4be")
	sun.light_energy = 1.5
	sun.shadow_enabled = true
	add_child(sun)
	var fill := DirectionalLight3D.new()
	fill.rotation_degrees = Vector3(-24, 130, 0)
	fill.light_color = Color("bcd0ff")
	fill.light_energy = 0.3
	add_child(fill)

func _arg(key: String, def: String) -> String:
	for a in OS.get_cmdline_user_args():
		if a.begins_with("--%s=" % key):
			return a.split("=", 1)[1]
	return def
