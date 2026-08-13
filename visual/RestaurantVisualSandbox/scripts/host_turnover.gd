extends Node3D
## Loop 6 — Host + Busser operational language. Scripted VisualOnly choreography.
## NO production AI / pathfinding / seating logic / authoritative table availability.
## The scripted snapshot controls every visual state.
## Args:
##   --scenario=healthy|overload   which choreography to stage
##   --hud=off|presentation|readability   HUD layer (default off — physical scene must read alone)
##   --cam=overview|host|turn      camera framing (default overview = the management camera)
##   --t=SECONDS                   pre-advance the small looping motions
const GEN := "res://assets/generated/%s.glb"
var restaurant: CorrectedRestaurant
var rig: CameraRig
var _movers := []          # {node, path, wp, speed}
var _elapsed := 0.0
var _hud: CanvasLayer
var _cust := ["CHAR_Hybrid_Customer_V1", "CHAR_Hybrid_Customer_V2", "CHAR_Hybrid_Customer_V3",
	"CHAR_Hybrid_Customer_V4", "CHAR_Hybrid_Customer_V5", "CHAR_Hybrid_Customer_V6"]

# per-table state plan for each scenario: id -> state
# states: available / occupied / dirty / cleaning
const PLAN := {
	"healthy": {"T1": "occupied", "T2": "occupied", "T3": "available", "T4": "occupied",
		"T5": "cleaning", "T6": "available", "T7": "occupied", "T8": "available",
		"T9": "occupied", "T10": "available"},
	"overload": {"T1": "dirty", "T2": "dirty", "T3": "occupied", "T4": "dirty",
		"T5": "cleaning", "T6": "dirty", "T7": "occupied", "T8": "dirty",
		"T9": "occupied", "T10": "dirty"},
}

func _ready() -> void:
	var scenario := _arg("scenario", "healthy")
	var hud_mode := _arg("hud", "off")
	restaurant = CorrectedRestaurant.new(); add_child(restaurant); restaurant.build()
	_elapsed = float(_arg("t", "2.0"))
	_dim_ambient()
	var plan: Dictionary = PLAN[scenario]
	var ci := 0
	for t in restaurant.tables:
		var st: String = plan.get(t["id"], "available")
		ci = _apply_table_state(t, st, ci)
	_setup_host(scenario)
	_setup_busser(scenario)
	_setup_queue(scenario)
	_setup_kitchen_context()
	if hud_mode != "off":
		_build_hud(hud_mode, scenario, plan)
	_setup_camera(_arg("cam", "overview"))
	if _arg("rec", "") != "":
		get_tree().create_timer(3.0).timeout.connect(func(): get_tree().quit())

# ---- table physical state -------------------------------------------------
func _apply_table_state(t: Dictionary, state: String, ci: int) -> int:
	var c: Vector3 = t["pos"]
	var seats: Array = t["seats_world"]
	if state == "occupied":
		for sw in seats:
			_spawn(_cust[ci % _cust.size()], sw["pos"], rad_to_deg(sw["yaw"]) + 180.0, ["Sitting_Idle", "Eat"][ci % 2]); ci += 1
		_plates(c, seats, "food")
	elif state == "available":
		_plates(c, seats, "clean")       # env chairs stay tucked (aligned) — no proxy doubling
	elif state == "dirty":
		_plates(c, seats, "dirty")
		_displaced_chair(t)              # one chair clearly left pulled out
	elif state == "cleaning":
		_plates(c, seats, "dirty_partial")
		_displaced_chair(t)
	return ci

func _plates(c: Vector3, seats: Array, kind: String) -> void:
	var top := 0.76
	if kind == "clean":
		for sw in seats:
			var d: Vector3 = c - sw["pos"]; d.y = 0; var p: Vector3 = sw["pos"] + d.normalized() * 0.34
			_disc(Vector3(p.x, top, p.z), 0.09, Color("efe9dc"))                    # neat plate
			_boxp(Vector3(p.x + 0.12, top, p.z), Vector3(0.05, 0.02, 0.07), Color("d8d2c2"))  # folded napkin
	elif kind == "food":
		for sw in seats:
			var d2: Vector3 = c - sw["pos"]; d2.y = 0; var p2: Vector3 = sw["pos"] + d2.normalized() * 0.34
			_disc(Vector3(p2.x, top, p2.z), 0.09, Color("e6ddc8"))
			_cylp(Vector3(p2.x, top + 0.03, p2.z), 0.03, 0.06, Color("b5651d"))     # food
			_cylp(Vector3(p2.x + 0.13, top + 0.04, p2.z), 0.028, 0.09, Color("9cc4d6"))  # drink
	elif kind == "dirty" or kind == "dirty_partial":
		# a DARK, TALL, cluttered pile so "dirty" reads at overview and survives greyscale
		var n: int = seats.size() if kind == "dirty" else max(1, seats.size() - 2)
		var stack := _cylp(Vector3(c.x - 0.06, top + 0.05, c.z + 0.04), 0.10, 0.10, Color("6f6250"))  # stacked used plates
		for i in n:
			var a := TAU * float(i) / float(max(1, n)) + 0.6
			var off := Vector3(cos(a) * 0.30, 0, sin(a) * 0.22)
			_disc(Vector3(c.x + off.x, top, c.z + off.z), 0.09, Color("7d6f5a"), 16.0 + i * 9)      # tilted dark used plate
			_cylp(Vector3(c.x + off.x * 1.15, top + 0.06, c.z + off.z * 1.15), 0.03, 0.12, Color("5f7078"))  # tall dirty glass
			_boxp(Vector3(c.x - off.x * 0.6, top + 0.02, c.z - off.z * 0.6), Vector3(0.08, 0.03, 0.06), Color("9c9484"), 24.0)  # crumpled napkin

func _displaced_chair(t: Dictionary) -> void:
	# one chair clearly pulled away from the table + angled: "someone just left"
	var sw: Dictionary = t["seats_world"][0]
	var out: Vector3 = sw["pos"] - t["pos"]; out.y = 0; out = out.normalized()
	var pos: Vector3 = sw["pos"] + out * 0.34
	var yaw: float = sw["yaw"] + deg_to_rad(38)
	var seat := _boxp(Vector3(pos.x, 0.45, pos.z), Vector3(0.36, 0.06, 0.36), Color("6b4a30"))
	seat.rotation.y = yaw
	var back := _boxp(Vector3(pos.x - sin(yaw) * 0.16, 0.66, pos.z - cos(yaw) * 0.16), Vector3(0.36, 0.38, 0.05), Color("5c3f28"))
	back.rotation.y = yaw

func _align_chairs(t: Dictionary, aligned: bool) -> void:
	# add a state chair-proxy per seat: tucked (aligned) or pushed-out+angled (dirty/occupied-left)
	for i in t["seats_world"].size():
		var sw: Dictionary = t["seats_world"][i]
		var out: Vector3 = sw["pos"] - t["pos"]; out.y = 0; out = out.normalized()
		var pos: Vector3 = sw["pos"] + (Vector3.ZERO if aligned else out * 0.22)
		var yaw: float = sw["yaw"] + (0.0 if aligned else deg_to_rad(28 + i * 9))
		var seat := _boxp(Vector3(pos.x, 0.45, pos.z), Vector3(0.34, 0.05, 0.34), Color("7a5638"))
		seat.rotation.y = yaw
		var back := _boxp(Vector3(pos.x, 0.66, pos.z), Vector3(0.34, 0.36, 0.05), Color("6b4a30"))
		back.rotation.y = yaw
		back.position += Vector3(-sin(yaw), 0, -cos(yaw)) * 0.15

# ---- actors ---------------------------------------------------------------
func _spawn(name: String, pos: Vector3, yaw: float, clip: String) -> Node3D:
	var packed = load(GEN % name)
	if packed == null: return Node3D.new()
	var n = packed.instantiate(); n.position = pos; n.rotation.y = deg_to_rad(yaw); add_child(n)
	_play(n, clip)
	return n

func _play(n: Node3D, clip: String) -> void:
	var ap := _find(n, "AnimationPlayer") as AnimationPlayer
	if ap == null: return
	var real := clip
	if not ap.has_animation(real):
		for a in ap.get_animation_list():
			if String(a).findn(clip) >= 0: real = a; break
	if ap.has_animation(real):
		ap.get_animation(real).loop_mode = Animation.LOOP_LINEAR
		ap.play(real); ap.seek(fmod(_elapsed, 1.4) + 0.2, true)

func _attach_tub(n: Node3D, loaded: bool, in_hands: bool) -> void:
	var sk := _find(n, "Skeleton3D") as Skeleton3D
	if sk == null: return
	if in_hands:
		var socket := BoneAttachment3D.new(); sk.add_child(socket); socket.bone_name = "spine_02"
		var g := _tub_mesh(loaded); g.position = Vector3(0, -0.12, 0.34); socket.add_child(g)
	else:
		var g2 := _tub_mesh(loaded); g2.position = n.position + Vector3(0.0, 0.42, 0.0); add_child(g2)  # on a stand/floor by the table

func _setup_host(scenario: String) -> void:
	var hp: Vector3 = restaurant.host_pos
	var clip := "CheckList" if scenario == "healthy" else "Apologetic"
	var host := _spawn("CHAR_Hybrid_Host_Average", hp + Vector3(-0.1, 0, 0.35), 205, clip)
	# clipboard in the left hand
	var sk := _find(host, "Skeleton3D") as Skeleton3D
	if sk:
		var socket := BoneAttachment3D.new(); sk.add_child(socket); socket.bone_name = "hand_l"
		var cb := _clipboard(); cb.position = Vector3(0.0, 0.05, 0.08); cb.rotation_degrees = Vector3(-45, 0, 0); socket.add_child(cb)
	if scenario == "healthy":
		# a second host gesture pass could go here; healthy host greets the arriving party
		_play(host, "Greet")

func _setup_busser(scenario: String) -> void:
	# the table being cleaned (T5) — busser wiping, tub beside the table
	var t5: Dictionary = _table("T5")
	var bpos: Vector3 = t5["pos"] + Vector3(-0.1, 0, 0.95)
	var clip := "Wipe" if scenario == "healthy" else "PickUp_Table"
	var busser := _spawn("CHAR_Hybrid_Busser_Average", bpos, 0, clip)
	# cleaning cloth in the right hand while wiping
	if clip == "Wipe":
		var sk := _find(busser, "Skeleton3D") as Skeleton3D
		if sk:
			var socket := BoneAttachment3D.new(); sk.add_child(socket); socket.bone_name = "hand_r"
			var cloth := _cloth(); cloth.position = Vector3(0, 0.02, 0.06); socket.add_child(cloth)
	_attach_tub(busser, scenario == "overload", false)   # tub beside table; loaded in overload
	if scenario == "overload":
		# a second busser walking a loaded tub away (turnover under pressure)
		var b2 := _spawn("CHAR_Hybrid_Busser_Average", _table("T2")["pos"] + Vector3(0, 0, 1.2), 120, "TubCarry")
		_attach_tub(b2, true, true)
		_movers.append({"node": b2, "path": [b2.position, restaurant.dish_pos + Vector3(0, 0, 1.0)], "wp": 1, "speed": 0.7})

func _setup_queue(scenario: String) -> void:
	var slots: Array = restaurant.waiting_slots
	var n: int = 2 if scenario == "healthy" else 4
	for i in n:
		var clip := "Idle" if i % 2 == 0 else "Idle_Talking"
		_spawn(_cust[(i + 2) % _cust.size()], slots[i], 180, clip)
	if scenario == "overload":
		# overflow beyond the defined slots + one party leaving after a scripted delay
		for j in 2:
			_spawn(_cust[(j + 4) % _cust.size()], slots[3] + Vector3(-0.55 * (j + 1), 0, 0.2), 180, "Idle")
		var leaver := _spawn(_cust[1], slots[3] + Vector3(-1.6, 0, 0.4), 250, "Walk")
		_movers.append({"node": leaver, "path": [leaver.position, Vector3(4.6, 0, 5.2)], "wp": 1, "speed": 1.1})

func _setup_kitchen_context() -> void:
	# kitchen stays comparatively CALM so it never reads as the bottleneck
	_spawn("CHAR_Hybrid_Cook_Average", restaurant.stations[0]["pos"] + Vector3(0, 0, 0.55), 0, "CookHold")
	_spawn("CHAR_Hybrid_Cook_Broad", restaurant.stations[2]["pos"] + Vector3(0, 0, 0.55), 0, "PickUp_Table")
	var srv := _spawn("CHAR_Hybrid_Server_Average", Vector3(-1.0, 0, -1.6), 90, "WalkCarry")
	_attach_serve_tray(srv)
	_movers.append({"node": srv, "path": [Vector3(-3.0, 0, -1.6), Vector3(0.8, 0, -1.6)], "wp": 1, "speed": 0.9})

func _attach_serve_tray(n: Node3D) -> void:
	var sk := _find(n, "Skeleton3D") as Skeleton3D
	if sk == null: return
	var socket := BoneAttachment3D.new(); sk.add_child(socket); socket.bone_name = "hand_r"
	var g := Node3D.new(); g.position = Vector3(0.0, 0.03, 0.14); g.rotation_degrees = Vector3(-20, 0, 0)
	var t := _boxp(Vector3.ZERO, Vector3(0.28, 0.02, 0.22), Color("cfd8e3")); t.position = Vector3.ZERO; g.add_child(t)
	socket.add_child(g)

func _process(dt: float) -> void:
	_elapsed += dt
	for m in _movers:
		var node: Node3D = m["node"]; var tgt: Vector3 = m["path"][m["wp"]]
		var to := tgt - node.position; to.y = 0
		if to.length() < 0.2:
			m["wp"] = min(m["wp"] + 1, m["path"].size() - 1)
		else:
			var d := to.normalized(); node.position += d * float(m["speed"]) * dt; node.position.y = 0
			node.rotation.y = atan2(d.x, d.z)

# ---- HUD (kept SEPARATE from the physical scene) --------------------------
func _build_hud(mode: String, scenario: String, plan: Dictionary) -> void:
	_hud = CanvasLayer.new(); add_child(_hud)
	if mode == "presentation":
		# aggregate PRESSURE only (never the scenario name): dirty tables + queue length
		var dirty := 0
		for v in plan.values():
			if v == "dirty": dirty += 1
		var qn: float = 2.0 if scenario == "healthy" else 6.0
		var pressure: float = clampf((float(dirty) / 6.0) * 0.6 + (qn / 6.0) * 0.4, 0.0, 1.0)
		var bg := ColorRect.new(); bg.color = Color(0, 0, 0, 0.35); bg.size = Vector2(360, 26); bg.position = Vector2(24, 24); _hud.add_child(bg)
		var bar := ColorRect.new(); bar.size = Vector2(352 * pressure, 18); bar.position = Vector2(28, 28)
		bar.color = V0.C_CALM.lerp(V0.C_ALERT, pressure); _hud.add_child(bar)
		var cap := Label.new(); cap.text = "Front-of-house pressure"; cap.position = Vector2(28, 54); cap.add_theme_font_size_override("font_size", 13); _hud.add_child(cap)
	elif mode == "readability":
		# floating emissive table-state pips + a queue-pressure marker (the readability overlay)
		for t in restaurant.tables:
			var st: String = plan.get(t["id"], "available")
			var col: Color = {"available": V0.C_CALM, "occupied": V0.C_ACTIVE, "dirty": V0.C_DIRTY, "cleaning": V0.C_READY}[st]
			_pip(t["pos"] + Vector3(0, 1.65, 0), 0.16, col)
		var qn2: int = 2 if scenario == "healthy" else 6
		_pip(restaurant.host_pos + Vector3(-0.7, 2.0, 0), 0.22, V0.C_WAIT_HARD if qn2 > 3 else V0.C_WAIT_SOFT)

func _pip(pos: Vector3, r: float, c: Color) -> void:
	var mi := MeshInstance3D.new(); var sm := SphereMesh.new(); sm.radius = r; sm.height = r * 2.0; mi.mesh = sm
	var m := StandardMaterial3D.new(); m.albedo_color = c; m.emission_enabled = true; m.emission = c; m.emission_energy_multiplier = 1.6
	mi.material_override = m; mi.position = pos; add_child(mi)

# ---- camera ---------------------------------------------------------------
func _setup_camera(cam: String) -> void:
	rig = CameraRig.new(); add_child(rig); rig.interactive = false; rig.set_mode(CameraRig.Mode.ORBIT_B)
	if cam == "host":
		rig.frame(restaurant.host_pos + Vector3(-0.6, 0.4, -0.4), 20.0, 22.0, 6.5)
	elif cam == "turn":
		rig.frame(_table("T5")["pos"] + Vector3(0, 0.5, 0), 28.0, 20.0, 6.0)
	else:  # overview — the default management camera
		rig.frame(Vector3(-0.2, 0.55, 0.9), 23.0, 34.0, 12.2)

# ---- small prop meshes ----------------------------------------------------
func _disc(pos: Vector3, r: float, c: Color, tilt := 0.0) -> MeshInstance3D:
	var mi := MeshInstance3D.new(); var cm := CylinderMesh.new(); cm.top_radius = r; cm.bottom_radius = r; cm.height = 0.02; mi.mesh = cm
	mi.material_override = _mat(c); mi.position = pos; mi.rotation_degrees.z = tilt; add_child(mi); return mi
func _cylp(pos: Vector3, r: float, h: float, c: Color) -> MeshInstance3D:
	var mi := MeshInstance3D.new(); var cm := CylinderMesh.new(); cm.top_radius = r; cm.bottom_radius = r; cm.height = h; mi.mesh = cm
	mi.material_override = _mat(c); mi.position = pos; add_child(mi); return mi
func _boxp(pos: Vector3, s: Vector3, c: Color, tilt := 0.0) -> MeshInstance3D:
	var mi := MeshInstance3D.new(); var b := BoxMesh.new(); b.size = s; mi.mesh = b
	mi.material_override = _mat(c); mi.position = pos; mi.rotation_degrees.y = tilt; add_child(mi); return mi
func _mat(c: Color) -> StandardMaterial3D:
	var m := StandardMaterial3D.new(); m.albedo_color = c; m.roughness = 0.8; return m
func _tub_mesh(loaded: bool) -> Node3D:
	var g := Node3D.new(); var col := Color("41454b")
	var fl := MeshInstance3D.new(); var fb := BoxMesh.new(); fb.size = Vector3(0.50, 0.02, 0.27); fl.mesh = fb; fl.material_override = _mat(col); fl.position = Vector3(0, -0.09, 0); g.add_child(fl)
	for sx in [-1, 1]:
		var w := MeshInstance3D.new(); var wb := BoxMesh.new(); wb.size = Vector3(0.02, 0.18, 0.27); w.mesh = wb; w.material_override = _mat(col); w.position = Vector3(sx * 0.25, 0, 0); g.add_child(w)
	for sz in [-1, 1]:
		var w2 := MeshInstance3D.new(); var wb2 := BoxMesh.new(); wb2.size = Vector3(0.50, 0.18, 0.02); w2.mesh = wb2; w2.material_override = _mat(col); w2.position = Vector3(0, 0, sz * 0.135); g.add_child(w2)
	if loaded:
		for i in 3:
			var p := MeshInstance3D.new(); var pc := CylinderMesh.new(); pc.top_radius = 0.07; pc.bottom_radius = 0.07; pc.height = 0.02; p.mesh = pc; p.material_override = _mat(Color("e2ddce")); p.position = Vector3(-0.13 + i * 0.12, 0.05 + i * 0.01, 0.02 * i); g.add_child(p)
	return g
func _clipboard() -> Node3D:
	var g := Node3D.new()
	var board := MeshInstance3D.new(); var bb := BoxMesh.new(); bb.size = Vector3(0.19, 0.012, 0.25); board.mesh = bb; board.material_override = _mat(Color("b98a52")); g.add_child(board)
	var paper := MeshInstance3D.new(); var pb := BoxMesh.new(); pb.size = Vector3(0.15, 0.004, 0.20); paper.mesh = pb; paper.material_override = _mat(Color("f4f1e8")); paper.position = Vector3(0, 0.009, 0.005); g.add_child(paper)
	return g
func _cloth() -> Node3D:
	var g := Node3D.new()
	var c := MeshInstance3D.new(); var cb := BoxMesh.new(); cb.size = Vector3(0.12, 0.018, 0.12); c.mesh = cb; c.material_override = _mat(Color("dfe2e8")); g.add_child(c)
	return g

# ---- misc -----------------------------------------------------------------
func _table(id: String) -> Dictionary:
	for t in restaurant.tables:
		if t["id"] == id: return t
	return restaurant.tables[0]
func _dim_ambient() -> void:
	var sun := DirectionalLight3D.new(); sun.rotation_degrees = Vector3(-52, -40, 0); sun.light_color = Color("ffe6c4"); sun.light_energy = 1.15; sun.shadow_enabled = true; add_child(sun)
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
