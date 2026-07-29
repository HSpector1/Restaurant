extends Node
## Performance probe for the CORRECTED scene (richer: kit meshes, characters, props,
## multiple lights + shadows). vsync OFF for headroom. VisualOnly / Prototype.
const SETTLE := 24
const SAMPLE := 120

func _ready() -> void:
	DisplayServer.window_set_vsync_mode(DisplayServer.VSYNC_DISABLED)
	Engine.max_fps = 0
	get_window().size = Vector2i(1920, 1080)
	var out := "/tmp/corr_perf.csv"
	for a in OS.get_cmdline_user_args():
		if a.begins_with("--out="):
			out = a.substr(6)
	var packed: PackedScene = load("res://scenes/sandbox/Corrected.tscn")
	var rows := ["scenario,mesh_instances,draw_calls,primitives,avg_fps,worst_fps,avg_frame_ms,worst_frame_ms,video_mem_mb"]
	var names := ["healthy", "kitchen", "foh", "host"]
	for sc in 4:
		var inst := packed.instantiate()
		add_child(inst)
		await get_tree().process_frame
		await get_tree().process_frame
		inst.capture_configure({"scenario": sc, "seek": "peak", "hud_mode": "readability"})
		for i in SETTLE:
			await get_tree().process_frame
		var acc := 0.0
		var worst := 0.0
		for i in SAMPLE:
			await get_tree().process_frame
			var dt := get_process_delta_time()
			acc += dt; worst = maxf(worst, dt)
		var avg := acc / SAMPLE
		var draw := RenderingServer.get_rendering_info(RenderingServer.RENDERING_INFO_TOTAL_DRAW_CALLS_IN_FRAME)
		var prims := RenderingServer.get_rendering_info(RenderingServer.RENDERING_INFO_TOTAL_PRIMITIVES_IN_FRAME)
		var vmem := RenderingServer.get_rendering_info(RenderingServer.RENDERING_INFO_VIDEO_MEM_USED)
		var meshes := _count(inst)
		rows.append("%s,%d,%d,%d,%.0f,%.0f,%.2f,%.2f,%.1f" % [
			names[sc], meshes, draw, prims, 1.0 / avg, 1.0 / worst, avg * 1000.0, worst * 1000.0, vmem / 1048576.0])
		print("[cperf] ", rows[-1])
		inst.queue_free()
		await get_tree().process_frame
	var f := FileAccess.open(out, FileAccess.WRITE)
	if f:
		f.store_string("\n".join(rows) + "\n"); f.close()
		print("[cperf] wrote ", out)
	get_tree().quit()

func _count(n: Node) -> int:
	var c := 1 if (n is MeshInstance3D and (n as MeshInstance3D).is_visible_in_tree()) else 0
	for ch in n.get_children():
		c += _count(ch)
	return c
