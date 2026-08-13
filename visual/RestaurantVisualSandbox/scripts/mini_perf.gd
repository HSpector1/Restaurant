extends Node
## Loop-5 performance probe (WINDOWED so RenderingServer counters + measured GPU time are
## real, not the headless-0 path). Spawns a fixed cast: 1 server + 1 cook + 4 customers, all
## playing clips, and reports draw calls / primitives / vram / measured GPU ms / fps.
## Args: --lod=0|1  --out=PATH
const GEN := "res://assets/generated/%s.glb"

func _ready() -> void:
	DisplayServer.window_set_vsync_mode(DisplayServer.VSYNC_DISABLED); Engine.max_fps = 0
	get_window().size = Vector2i(1600, 900)
	var lod := "0"; var out := "/tmp/mp.csv"
	for a in OS.get_cmdline_user_args():
		if a.begins_with("--lod="): lod = a.substr(6)
		if a.begins_with("--out="): out = a.substr(6)
	_warm()
	var floor := MeshInstance3D.new(); var pm := PlaneMesh.new(); pm.size = Vector2(12, 8); floor.mesh = pm
	var fmat := StandardMaterial3D.new(); fmat.albedo_color = Color("2c2620"); floor.material_override = fmat; add_child(floor)
	var cam := Camera3D.new(); add_child(cam); cam.current = true
	cam.position = Vector3(0, 1.6, 5.2); cam.look_at(Vector3(0, 0.9, 0))
	var cast := "loop5"
	for a in OS.get_cmdline_user_args():
		if a.begins_with("--cast="): cast = a.substr(7)
	var custv := "CHAR_Hybrid_Customer_V1_LOD1" if lod == "1" else "CHAR_Hybrid_Customer_V1"
	_spawn("CHAR_Hybrid_Server_Average", Vector3(-2.4, 0, 0), "ServeCarry")
	_spawn("CHAR_Hybrid_Cook_Average", Vector3(-1.2, 0, 0), "CookHold")
	if cast == "loop6":
		# Loop 6 cast: + host + busser + 6 customers (vs Loop 5's server+cook+4cust)
		_spawn("CHAR_Hybrid_Host_Average", Vector3(-3.6, 0, 0), "CheckList")
		_spawn("CHAR_Hybrid_Busser_Average", Vector3(-4.8, 0, 0), "TubCarry")
		var cx6 := [0.2, 1.1, 2.0, 2.9, 3.8, 4.7]
		var cc6 := ["Sitting_Idle", "Eat", "SeekAttention", "Impatient", "Idle", "Sitting_Idle"]
		for i in 6:
			_spawn(custv, Vector3(cx6[i], 0, 0), cc6[i])
	else:
		var cx := [0.2, 1.1, 2.0, 2.9]
		var cclip := ["Sitting_Idle", "Eat", "SeekAttention", "Impatient"]
		for i in 4:
			_spawn(custv, Vector3(cx[i], 0, 0), cclip[i])
	var vp := get_viewport()
	RenderingServer.viewport_set_measure_render_time(vp.get_viewport_rid(), true)
	for i in 90: await get_tree().process_frame
	var draw := RenderingServer.get_rendering_info(RenderingServer.RENDERING_INFO_TOTAL_DRAW_CALLS_IN_FRAME)
	var prims := RenderingServer.get_rendering_info(RenderingServer.RENDERING_INFO_TOTAL_PRIMITIVES_IN_FRAME)
	var vram := RenderingServer.get_rendering_info(RenderingServer.RENDERING_INFO_VIDEO_MEM_USED) / 1048576.0
	var gpu := RenderingServer.viewport_get_measured_render_time_gpu(vp.get_viewport_rid())
	var cpu := RenderingServer.viewport_get_measured_render_time_cpu(vp.get_viewport_rid())
	var fps := Engine.get_frames_per_second()
	var tris := _count_tris(self)  # authoritative in-engine geometry cost (render-independent)
	var skels := _count_nodes(self, "Skeleton3D")
	var players := _count_nodes(self, "AnimationPlayer")
	var castname := "host+busser+server+cook+6cust" if cast == "loop6" else "server+cook+4cust"
	var row := "lod=%s,cast=%s,characters=%d,skeletons=%d,anim_players=%d,scene_tris=%d,draw_calls=%d,primitives=%d,vram_mb=%.1f,gpu_ms=%.3f,cpu_ms=%.3f,fps=%d" % [lod, castname, skels, skels, players, tris, draw, prims, vram, gpu, cpu, fps]
	print("[mp] ", row)
	var f := FileAccess.open(out, FileAccess.WRITE)
	if f: f.store_string(row + "\n"); f.close()
	get_tree().quit()

func _spawn(name: String, pos: Vector3, clip: String) -> void:
	var packed = load(GEN % name)
	if packed == null: return
	var n = packed.instantiate(); n.position = pos; add_child(n)
	var ap := _find(n, "AnimationPlayer") as AnimationPlayer
	if ap:
		var real := clip
		if not ap.has_animation(real):
			for a in ap.get_animation_list():
				if String(a).findn(clip) >= 0: real = a; break
		if ap.has_animation(real):
			ap.get_animation(real).loop_mode = Animation.LOOP_LINEAR; ap.play(real)

func _warm() -> void:
	var we := WorldEnvironment.new(); var e := Environment.new()
	e.background_mode = Environment.BG_COLOR; e.background_color = Color("20242b")
	e.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR; e.ambient_light_color = Color("b4bccb"); e.ambient_light_energy = 0.6
	e.tonemap_mode = Environment.TONE_MAPPER_ACES; we.environment = e; add_child(we)
	var sun := DirectionalLight3D.new(); sun.rotation_degrees = Vector3(-45, -35, 0); sun.light_energy = 1.2; sun.shadow_enabled = true; add_child(sun)

func _count_nodes(n: Node, cls: String) -> int:
	var k := 1 if n.get_class() == cls else 0
	for c in n.get_children():
		k += _count_nodes(c, cls)
	return k

func _count_tris(n: Node) -> int:
	var total := 0
	if n is MeshInstance3D and n.mesh != null:
		total += n.mesh.get_faces().size() / 3
	for c in n.get_children():
		total += _count_tris(c)
	return total

func _find(n, t):
	if n.get_class() == t: return n
	for c in n.get_children():
		var r = _find(c, t)
		if r: return r
	return null
