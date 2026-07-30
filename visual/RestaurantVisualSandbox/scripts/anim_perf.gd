extends Node
## GPU-timed perf probe for the animated scene (fixes the PR#6 review's CPU-loop-timing issue).
## Reports measured CPU + GPU render time (RenderingServer), not 1/process_delta.
const SETTLE := 30
const SAMPLE := 120
func _ready() -> void:
	DisplayServer.window_set_vsync_mode(DisplayServer.VSYNC_DISABLED)
	Engine.max_fps = 0
	get_window().size = Vector2i(1920, 1080)
	var out := "/tmp/anim_perf.csv"
	for a in OS.get_cmdline_user_args():
		if a.begins_with("--out="): out = a.substr(6)
	var vp := get_viewport().get_viewport_rid()
	RenderingServer.viewport_set_measure_render_time(vp, true)
	var packed: PackedScene = load("res://scenes/diagnostics/AnimatedService.tscn")
	var rows := ["scenario,skeletons,anim_players,mesh_instances,draw_calls,primitives,gpu_ms_avg,gpu_ms_worst,cpu_render_ms_avg,vram_mb"]
	for sc in [0, 1]:
		var inst := packed.instantiate()
		# set scenario via arg is per-process; instead re-instance reads default. Use property.
		inst.set("scenario", sc)
		add_child(inst)
		for i in SETTLE: await get_tree().process_frame
		var gsum := 0.0; var gworst := 0.0; var csum := 0.0
		for i in SAMPLE:
			await get_tree().process_frame
			var g := RenderingServer.viewport_get_measured_render_time_gpu(vp)
			var c := RenderingServer.viewport_get_measured_render_time_cpu(vp)
			gsum += g; gworst = maxf(gworst, g); csum += c
		var draw := RenderingServer.get_rendering_info(RenderingServer.RENDERING_INFO_TOTAL_DRAW_CALLS_IN_FRAME)
		var prims := RenderingServer.get_rendering_info(RenderingServer.RENDERING_INFO_TOTAL_PRIMITIVES_IN_FRAME)
		var vmem := RenderingServer.get_rendering_info(RenderingServer.RENDERING_INFO_VIDEO_MEM_USED)
		var sk := _count(inst, "Skeleton3D"); var apn := _count(inst, "AnimationPlayer"); var mi := _count(inst, "MeshInstance3D")
		rows.append("%s,%d,%d,%d,%d,%d,%.2f,%.2f,%.2f,%.1f" % [
			("healthy" if sc == 0 else "kitchen"), sk, apn, mi, draw, prims,
			gsum / SAMPLE, gworst, csum / SAMPLE, vmem / 1048576.0])
		print("[aperf] ", rows[-1])
		inst.queue_free(); await get_tree().process_frame
	var f := FileAccess.open(out, FileAccess.WRITE)
	if f: f.store_string("\n".join(rows) + "\n"); f.close(); print("[aperf] wrote ", out)
	get_tree().quit()
func _count(n, cls) -> int:
	var c := 1 if n.get_class() == cls else 0
	for ch in n.get_children(): c += _count(ch, cls)
	return c
