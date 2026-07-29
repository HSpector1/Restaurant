class_name CorrectedView
extends Node3D
## Renders a MockService snapshot with the kit: seats customers, dresses tables with props,
## staffs stations, piles plates at the pass, hangs tickets — so bottlenecks read PHYSICALLY.
## HUD modes: presentation (no answer) / readability (subtle pips) / debug (labels+numbers).
## VisualOnly; owns no gameplay truth.

const GEN := "res://assets/generated/%s.glb"
var r: CorrectedRestaurant
var mode := "presentation"
var _pools := {}
var _cursor := {}
var _packed := {}
# readability pips + debug labels
var _pips := Node3D.new()
var _dbg := Node3D.new()
var hud: CanvasLayer
var _clock: Label
var _pressure: Label
var _mode_lbl: Label

func setup(rest: CorrectedRestaurant) -> void:
	r = rest
	add_child(_pips); _pips.name = "Pips"
	add_child(_dbg); _dbg.name = "Debug"
	_build_hud()

func _packed_get(name: String):
	if not _packed.has(name):
		_packed[name] = load(GEN % name)
	return _packed[name]

func _spawn(name: String, pos: Vector3, yaw := 0.0) -> Node3D:
	if not _pools.has(name):
		_pools[name] = []
		_cursor[name] = 0
	var pool: Array = _pools[name]
	var i: int = _cursor[name]
	if i >= pool.size():
		var p = _packed_get(name)
		var inst = p.instantiate() if p else Node3D.new()
		add_child(inst); pool.append(inst)
	var node: Node3D = pool[i]
	node.visible = true
	node.position = pos
	node.rotation.y = deg_to_rad(yaw)
	_cursor[name] += 1
	return node

func _begin() -> void:
	for name in _pools:
		for n in _pools[name]:
			n.visible = false
		_cursor[name] = 0
	for c in _pips.get_children():
		c.queue_free()
	for c in _dbg.get_children():
		c.queue_free()

# ---- apply a snapshot -----------------------------------------------------
func apply(snap: Dictionary) -> void:
	_begin()
	_tables(snap)
	_kitchen(snap)
	_pass(snap)
	_servers(snap)
	_waiting_and_host(snap)
	_busser(snap)
	_hud_update(snap)
	_apply_mode()

func _tables(snap: Dictionary) -> void:
	var S := V0.TableState
	var states: Dictionary = snap["tables"]
	var alt := 0
	for t in r.tables:
		var st: int = states.get(t["id"], S.AVAILABLE)
		var seats: Array = t["seats_world"]
		var center: Vector3 = t["pos"]
		var occupied := st in [S.OCCUPIED, S.WAITING_ORDER, S.WAITING_FOOD, S.EATING, S.NEEDS_PAYMENT]
		# dress the table by state (physical storytelling)
		for sidx in seats.size():
			var seat = seats[sidx]
			var setpos: Vector3 = center.lerp(seat["pos"], 0.42) + Vector3(0, 0.79, 0)
			match st:
				S.EATING:
					_spawn("PROP_PlateFood", setpos)
				S.NEEDS_PAYMENT:
					_spawn("PROP_PlateFood", setpos)
				S.DIRTY, S.CLEANING:
					_spawn("PROP_PlateDirty", setpos)
				S.AVAILABLE, S.PREPARING:
					if sidx < 2: _spawn("PROP_PlaceSetting", setpos)
				_:
					_spawn("PROP_PlaceSetting", setpos)
		if st == S.NEEDS_PAYMENT:
			_spawn("PROP_BillFolder", center + Vector3(0.2, 0.79, 0))
		if not occupied and not t.get("booth", false) and st == S.AVAILABLE:
			_spawn("PROP_Centerpiece", center + Vector3(0, 0.79, 0))
		# seat guests
		if occupied:
			for seat in seats:
				var who := "CHAR_Customer_Sit_A" if alt % 2 == 0 else "CHAR_Customer_Sit_B"
				alt += 1
				_spawn(who, seat["pos"], rad_to_deg(seat["yaw"]))
		# readability pip (subtle) — only in readability mode, added in _apply_mode via _pip
		t["_state"] = st

func _kitchen(snap: Dictionary) -> void:
	var K := V0.StationState
	var arr: Array = snap["stations"]
	var total_q := 0
	for i in r.stations.size():
		var st: Dictionary = r.stations[i]
		var sstate: int = arr[i][0]
		var q: int = arr[i][1]
		total_q += q
		var active := q > 0 or sstate in [K.CONGESTED, K.FOOD_READY, K.QUEUE]
		if active or sstate == K.NORMAL:
			_spawn("CHAR_Cook_Cook", st["pos"] + Vector3(0, 0, 0.55), 180)
		if sstate == K.CONGESTED:  # extra hands piling on the overwhelmed station
			_spawn("CHAR_Cook_Cook", st["pos"] + Vector3(0.6, 0, 0.55), 180)
	# tickets pile on the rail with kitchen pressure
	var tickets: int = clampi(total_q, 0, 7)
	for j in tickets:
		_spawn("PROP_TicketStrip", Vector3(0.2 + j * 0.14, 1.42, -3.36))

func _pass(snap: Dictionary) -> void:
	var n: int = snap["pass"]
	for i in n:
		_spawn("PROP_PlateFood", r.pass_pos + Vector3(-1.0 + i * 0.42, 0.02, 0.0))

func _servers(snap: Dictionary) -> void:
	var servers: Array = snap["servers"]
	for i in servers.size():
		var target = servers[i]
		if target == "pass" or target == "overloaded":
			# empty-handed at the pass (the kitchen-bottleneck tell)
			_spawn("CHAR_Server_Idle", r.pass_pos + Vector3(0.6 * i - 0.6, -0.9, 0.7), 180)
		elif target == "idle":
			_spawn("CHAR_Server_Idle", r.pass_pos + Vector3(0.6 * i - 0.6, -0.9, 1.4), 0)
		else:
			# carrying toward a table
			var tp := _table_pos(target)
			var mid := r.pass_pos + Vector3(0, -0.9, 0)
			mid = mid.lerp(tp, 0.5)
			_spawn("CHAR_Server_Carry", mid, rad_to_deg(atan2(tp.x - mid.x, tp.z - mid.z)))

func _waiting_and_host(snap: Dictionary) -> void:
	_spawn("CHAR_Host_Stand", r.host_pos, 200)
	var waiting: int = snap["waiting"]
	for w in waiting:
		var slot: Vector3 = r.waiting_slots[min(w, r.waiting_slots.size() - 1)]
		var who := "CHAR_Customer_Wait_A" if w % 2 == 0 else "CHAR_Customer_Stand_A"
		_spawn(who, slot + Vector3(0, 0, w * 0.15), 180)
	var leaving: int = snap.get("leaving", 0)
	for l in leaving:
		_spawn("CHAR_Customer_Stand_A", Vector3(5.4, 0, r.Z1 - 0.8) + Vector3(-l * 0.5, 0, 0), 90)

func _busser(snap: Dictionary) -> void:
	var bt = snap.get("busser", "idle")
	if bt != "idle":
		_spawn("CHAR_Busser_Carry", _table_pos(bt) + Vector3(0.8, 0, 0.6), 200)
	else:
		_spawn("CHAR_Busser_Carry", r.dish_pos + Vector3(0, 0, 0.6), 180)

func _table_pos(id) -> Vector3:
	for t in r.tables:
		if t["id"] == id:
			return t["pos"]
	return r.pass_pos

# ---- HUD modes ------------------------------------------------------------
func set_hud_mode(m: String) -> void:
	mode = m
	_apply_mode()

func _apply_mode() -> void:
	_pips.visible = mode == "readability"
	_dbg.visible = mode == "debug"
	if _mode_lbl:
		_mode_lbl.text = "view: %s" % mode
	if _pressure:
		_pressure.visible = mode == "presentation"

func _pip(pos: Vector3, color: Color) -> void:
	var mi := MeshInstance3D.new()
	var m := SphereMesh.new(); m.radius = 0.09; m.height = 0.18
	mi.mesh = m
	var mat := StandardMaterial3D.new(); mat.albedo_color = color
	mat.emission_enabled = true; mat.emission = color; mat.emission_energy_multiplier = 0.8
	mi.material_override = mat
	mi.position = pos
	_pips.add_child(mi)

func _dbg_label(text: String, pos: Vector3, color: Color) -> void:
	var l := Placeholder.label(text, 0.2, color)
	l.position = pos
	_dbg.add_child(l)

func _build_hud() -> void:
	hud = CanvasLayer.new(); add_child(hud)
	var panel := ColorRect.new(); panel.color = Color(0, 0, 0, 0.36)
	panel.position = Vector2(24, 22); panel.size = Vector2(300, 78)
	hud.add_child(panel)
	_clock = _lab(Vector2(38, 30), 24, Color("ffe6c2"))
	_pressure = _lab(Vector2(38, 64), 17, Color("d8c7a8"))
	_mode_lbl = _lab(Vector2(38, 1042), 14, Color("9fb3c8"))
	var tag := _lab(Vector2(1560, 1050), 14, Color("caa07a"))
	tag.text = "MOCK / SCRIPTED"

func _lab(pos: Vector2, sz: int, col: Color) -> Label:
	var l := Label.new(); l.position = pos
	l.add_theme_font_size_override("font_size", sz)
	l.add_theme_color_override("font_color", col)
	hud.add_child(l)
	return l

func _hud_update(snap: Dictionary) -> void:
	if not _clock:
		return
	_clock.text = "service %s" % snap["clock"]
	# aggregate pressure (NOT the scenario name) for presentation mode
	var pressure := _pressure_score(snap)
	var dots := ""
	for i in 5:
		dots += "●" if i < pressure else "○"
	_pressure.text = "pressure  " + dots
	# readability pips + debug labels
	var S := V0.TableState
	for t in r.tables:
		var st: int = snap["tables"].get(t["id"], S.AVAILABLE)
		if st != S.AVAILABLE:
			_pip(t["pos"] + Vector3(0, 1.35, 0), V0.TABLE_STATE_COLOR[st])
	var arr: Array = snap["stations"]
	for i in r.stations.size():
		var q: int = arr[i][1]
		if q > 0:
			_pip(r.stations[i]["pos"] + Vector3(0, 1.9, 0.6), V0.STATION_STATE_COLOR[arr[i][0]])
			_dbg_label("q%d" % q, r.stations[i]["pos"] + Vector3(0, 2.1, 0.6), Color("ffd166"))
	_dbg_label("%d - %s" % [snap["scenario"] + 1, snap["scenario_name"]], Vector3(-0.3, 3.0, 0.2), Color("ff8c69"))

func _pressure_score(snap: Dictionary) -> int:
	var S := V0.TableState
	var p := 0
	for id in snap["tables"]:
		if snap["tables"][id] in [S.WAITING_FOOD, S.NEEDS_PAYMENT, S.DIRTY]:
			p += 1
	p += int(snap["waiting"]) + int(snap["pass"])
	for s in snap["stations"]:
		if s[0] == V0.StationState.CONGESTED:
			p += 2
	return clampi(int(round(p / 3.0)), 0, 5)
