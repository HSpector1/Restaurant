extends Node
## Performance probe (§28). Runs the sandbox under a set of load configs, samples
## frame time / draw calls / primitives / video memory with vsync OFF (to expose
## real headroom), and writes a CSV + prints a summary. VisualOnly / Prototype.

const SETTLE := 24
const SAMPLE := 120

func _ready() -> void:
	DisplayServer.window_set_vsync_mode(DisplayServer.VSYNC_DISABLED)
	Engine.max_fps = 0
	get_window().size = Vector2i(1920, 1080)
	var out := "/tmp/v0_performance.csv"
	for a in OS.get_cmdline_user_args():
		if a.begins_with("--out="):
			out = a.substr(6)

	var configs := [
		{"name": "empty_restaurant", "cam": "orbit", "pivot": Vector3(-1.5, 0.6, -0.4), "yaw": 24, "pitch": 28, "size": 26, "cfg": {"scenario": 0, "seek": 0, "overlay": "off", "hud": false}},
		{"name": "healthy_service", "cam": "orbit", "pivot": Vector3(-1.5, 0.6, -0.4), "yaw": 24, "pitch": 28, "size": 26, "cfg": {"scenario": 0, "seek": 150, "overlay": "minimal", "hud": true}},
		{"name": "peak_kitchen_full", "cam": "iso", "pivot": Vector3(-2.5, 0.7, -1.0), "yaw": 45, "pitch": 35, "size": 18, "cfg": {"scenario": 1, "seek": "peak", "overlay": "full", "hud": true}},
		{"name": "peak_foh_all_diagnostics", "cam": "iso", "pivot": Vector3(-2.5, 0.7, -1.0), "yaw": 45, "pitch": 35, "size": 18, "cfg": {"scenario": 2, "seek": "peak", "overlay": "full", "hud": true}},
		{"name": "max_zoom_out", "cam": "iso", "pivot": Vector3(-1.5, 0.6, -0.4), "yaw": 45, "pitch": 35, "size": 40, "cfg": {"scenario": 1, "seek": "peak", "overlay": "full", "hud": true}},
	]

	var rows := ["config,actors,mesh_instances,draw_calls,primitives,avg_fps,worst_fps,avg_frame_ms,worst_frame_ms,video_mem_mb"]
	var packed: PackedScene = load("res://scenes/sandbox/Sandbox.tscn")
	for c in configs:
		var inst := packed.instantiate()
		add_child(inst)
		await get_tree().process_frame
		await get_tree().process_frame
		inst.capture_configure(c["cfg"])
		var rig := _find_rig(inst)
		if rig:
			rig.interactive = false
			match c["cam"]:
				"iso": rig.set_mode(CameraRig.Mode.ISO_A)
				_: rig.set_mode(CameraRig.Mode.ORBIT_B)
			rig.frame(c["pivot"], float(c["yaw"]), float(c["pitch"]), float(c["size"]))
		for i in SETTLE:
			await get_tree().process_frame
		var acc := 0.0
		var worst := 0.0
		for i in SAMPLE:
			await get_tree().process_frame
			var dt := get_process_delta_time()
			acc += dt
			worst = maxf(worst, dt)
		var avg := acc / SAMPLE
		var draw := RenderingServer.get_rendering_info(RenderingServer.RENDERING_INFO_TOTAL_DRAW_CALLS_IN_FRAME)
		var prims := RenderingServer.get_rendering_info(RenderingServer.RENDERING_INFO_TOTAL_PRIMITIVES_IN_FRAME)
		var vmem := RenderingServer.get_rendering_info(RenderingServer.RENDERING_INFO_VIDEO_MEM_USED)
		var meshes := _count_meshes(inst)
		var actors := _count_actors(inst)
		var row := "%s,%d,%d,%d,%d,%.0f,%.0f,%.2f,%.2f,%.1f" % [
			c["name"], actors, meshes, draw, prims,
			1.0 / avg, 1.0 / worst, avg * 1000.0, worst * 1000.0, vmem / 1048576.0]
		rows.append(row)
		print("[perf] ", row)
		inst.queue_free()
		await get_tree().process_frame

	var f := FileAccess.open(out, FileAccess.WRITE)
	if f:
		f.store_string("\n".join(rows) + "\n")
		f.close()
		print("[perf] wrote ", out)
	get_tree().quit()

func _find_rig(n: Node) -> CameraRig:
	if n is CameraRig:
		return n
	for c in n.get_children():
		var r := _find_rig(c)
		if r:
			return r
	return null

func _count_meshes(n: Node) -> int:
	var c := 1 if (n is MeshInstance3D and (n as MeshInstance3D).is_visible_in_tree()) else 0
	for ch in n.get_children():
		c += _count_meshes(ch)
	return c

func _count_actors(n: Node) -> int:
	# each actor has exactly one visible capsule body — count those
	var c := 0
	if n is MeshInstance3D and n.mesh is CapsuleMesh and (n as MeshInstance3D).is_visible_in_tree():
		c = 1
	for ch in n.get_children():
		c += _count_actors(ch)
	return c
