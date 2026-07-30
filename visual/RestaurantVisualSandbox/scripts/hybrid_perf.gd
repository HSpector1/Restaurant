extends Node
func _ready():
	DisplayServer.window_set_vsync_mode(DisplayServer.VSYNC_DISABLED); Engine.max_fps=0
	get_window().size=Vector2i(1920,1080)
	var out="/tmp/hp.csv"
	for a in OS.get_cmdline_user_args():
		if a.begins_with("--out="): out=a.substr(6)
	var inst=load("res://scenes/diagnostics/HybridRuntime.tscn").instantiate(); add_child(inst)
	for i in 40: await get_tree().process_frame
	var draw=RenderingServer.get_rendering_info(RenderingServer.RENDERING_INFO_TOTAL_DRAW_CALLS_IN_FRAME)
	var prims=RenderingServer.get_rendering_info(RenderingServer.RENDERING_INFO_TOTAL_PRIMITIVES_IN_FRAME)
	var vram=RenderingServer.get_rendering_info(RenderingServer.RENDERING_INFO_VIDEO_MEM_USED)/1048576.0
	var sk=_c(inst,"Skeleton3D")
	var row="hybrid_runtime,skeletons=%d,draw_calls=%d,primitives=%d,vram_mb=%.1f" % [sk,draw,prims,vram]
	print("[hp] ",row)
	var f=FileAccess.open(out,FileAccess.WRITE); if f: f.store_string(row+"\n"); f.close()
	get_tree().quit()
func _c(n,t):
	var k=1 if n.get_class()==t else 0
	for ch in n.get_children(): k+=_c(ch,t)
	return k
