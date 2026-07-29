class_name ServiceView
extends Node3D
## Renderer for a MockService snapshot (§15 presentation layer). It reads a per-beat
## snapshot of facts and only chooses HOW to show them — actor placement, disc/bar
## colours, overlays, HUD. It decides no gameplay truth. VisualOnly.

enum Overlay { OFF, MINIMAL, FULL, SELECTION }

var restaurant: Restaurant
var overlay_mode: int = Overlay.MINIMAL
var _selected := ""

# actor pools
var _cust: Array = []          # customer capsules
var _servers: Array = []       # 3
var _cooks: Array = []         # 4
var _host: Node3D
var _busser: Node3D

# overlay element pools / groups
var _pips: Array = []          # patience pips (parallel to _cust)
var _rings: Array = []         # workload rings (staff)
var _plates: Array = []        # pass plates
var _qlabels: Array = []       # station queue-count labels
var _paths := Node3D.new()     # server->target hint lines
var _overlay_root := Node3D.new()

# HUD
var _hud: CanvasLayer
var _hud_title: Label
var _hud_clock: Label
var _hud_head: Label
var _hud_mode: Label

func setup(r: Restaurant) -> void:
	restaurant = r
	add_child(_overlay_root)
	_overlay_root.name = "Overlays"
	_overlay_root.add_child(_paths)
	_build_staff()
	_build_station_overlays()
	_build_hud()

# ---- construction ---------------------------------------------------------

func _build_staff() -> void:
	_host = Placeholder.person(V0.Role.HOST)
	_host.position = restaurant.host_pos
	_host.rotation.y = PI
	add_child(_host)
	_busser = Placeholder.person(V0.Role.BUSSER)
	_busser.position = restaurant.dish_pos
	add_child(_busser)
	_rings.append(_ring())      # host ring
	_rings.append(_ring())      # busser ring
	for i in 3:
		var s := Placeholder.person(V0.Role.SERVER)
		s.position = restaurant.pass_center + Vector3(0.6 * i - 0.6, 0, 0.9)
		add_child(s)
		_servers.append(s)
		_rings.append(_ring())
	for st in restaurant.stations:
		var c := Placeholder.person(V0.Role.COOK)
		c.position = st["pos"] + Vector3(0, 0, 0.9)
		c.rotation.y = 0
		add_child(c)
		_cooks.append(c)

func _build_station_overlays() -> void:
	for st in restaurant.stations:
		var lbl := Placeholder.label("", 0.26, Color.WHITE)
		lbl.position = st["pos"] + Vector3(0, 2.55, 0)
		_overlay_root.add_child(lbl)
		_qlabels.append(lbl)

func _ring(color := V0.C_IDLE) -> MeshInstance3D:
	var mi := MeshInstance3D.new()
	var tm := TorusMesh.new()
	tm.inner_radius = 0.42
	tm.outer_radius = 0.55
	mi.mesh = tm
	mi.material_override = MatLib.flat(color, false, 0.7)
	mi.position.y = 0.03
	mi.visible = false
	_overlay_root.add_child(mi)
	return mi

func _get_customer(i: int) -> Node3D:
	while _cust.size() <= i:
		var c := Placeholder.person(V0.Role.CUSTOMER)
		add_child(c)
		_cust.append(c)
		var pip := _pip()
		_pips.append(pip)
	return _cust[i]

func _pip() -> MeshInstance3D:
	var mi := MeshInstance3D.new()
	var sm := SphereMesh.new()
	sm.radius = 0.13
	sm.height = 0.26
	mi.mesh = sm
	mi.material_override = MatLib.flat(V0.C_CALM, false, 0.7)
	mi.visible = false
	_overlay_root.add_child(mi)
	return mi

func _plate(i: int) -> MeshInstance3D:
	while _plates.size() <= i:
		var p := Placeholder.box(Vector3(0.28, 0.06, 0.28), V0.C_READY, false)
		p.material_override = MatLib.flat(V0.C_READY, false, 0.5)
		p.visible = false
		_overlay_root.add_child(p)
		_plates.append(p)
	return _plates[i]

# ---- apply a snapshot -----------------------------------------------------

func apply(snap: Dictionary) -> void:
	_apply_tables(snap)
	_apply_stations(snap)
	_apply_customers(snap)
	_apply_staff(snap)
	_apply_pass(snap)
	_hud_update(snap)
	_apply_overlay_visibility()

func _apply_tables(snap: Dictionary) -> void:
	var states: Dictionary = snap["tables"]
	for t in restaurant.tables:
		var state: int = states.get(t["id"], V0.TableState.AVAILABLE)
		var disc: MeshInstance3D = t["disc"]
		var col: Color = V0.TABLE_STATE_COLOR[state]
		if t["id"] == _selected and overlay_mode == Overlay.SELECTION:
			col = col.lightened(0.35)
		disc.material_override = MatLib.flat(col, false, 0.9)
		# tint the tabletop itself so state reads from the management view (§22/§23)
		var top: MeshInstance3D = t["node"].get_node_or_null("Top")
		if top:
			if state == V0.TableState.AVAILABLE:
				top.material_override = MatLib.flat(Color("6b7078"))
			else:
				top.material_override = MatLib.flat(col.darkened(0.1), false, 0.15)
		t["_state"] = state

func _apply_stations(snap: Dictionary) -> void:
	var arr: Array = snap["stations"]
	for i in restaurant.stations.size():
		var st: Dictionary = restaurant.stations[i]
		var sstate: int = arr[i][0]
		var q: int = arr[i][1]
		var bar: MeshInstance3D = st["bar"]
		var col: Color = V0.STATION_STATE_COLOR[sstate]
		bar.material_override = MatLib.flat(col, false, 0.7)
		var fill: float = clampf(0.18 + q * 0.16, 0.18, 1.0)
		bar.scale.y = fill
		_qlabels[i].text = ("queue %d" % q) if q > 0 else ""
		_qlabels[i].modulate = col

func _apply_customers(snap: Dictionary) -> void:
	var idx := 0
	# seated customers at occupied tables
	var states: Dictionary = snap["tables"]
	for t in restaurant.tables:
		var s: int = states.get(t["id"], V0.TableState.AVAILABLE)
		if s in [V0.TableState.OCCUPIED, V0.TableState.WAITING_ORDER, V0.TableState.WAITING_FOOD, V0.TableState.EATING, V0.TableState.NEEDS_PAYMENT]:
			var seats := _seat_world(t)
			var n: int = min(int(t["seats"]), seats.size())
			for k in n:
				var c := _get_customer(idx)
				c.visible = true
				c.position = seats[k]
				# an unhappy table (waiting too long) shows a red pip in FULL
				var p := 0.9
				if s == V0.TableState.WAITING_FOOD:
					p = 0.35
				elif s == V0.TableState.NEEDS_PAYMENT:
					p = 0.6
				_set_pip(idx, c.position, p, s == V0.TableState.WAITING_FOOD)
				idx += 1
	# waiting parties at the host queue
	var waiting: int = snap["waiting"]
	for w in waiting:
		var c := _get_customer(idx)
		c.visible = true
		var slot: Vector3 = restaurant.waiting_slots[min(w, restaurant.waiting_slots.size() - 1)]
		c.position = slot + Vector3(0, 0, w * 0.5)
		var p: float = clampf(0.85 - 0.14 * w - (0.28 if snap["scenario"] == 3 else 0.0), 0.08, 1.0)
		_set_pip(idx, c.position, p, true)
		idx += 1
	# customers walking out (abandon)
	var leaving: int = snap.get("leaving", 0)
	for l in leaving:
		var c := _get_customer(idx)
		c.visible = true
		c.position = restaurant.entrance_pos + Vector3(-0.8 - l, 0, 0.6)
		_set_pip(idx, c.position, 0.05, true)
		idx += 1
	# hide the rest
	for j in range(idx, _cust.size()):
		_cust[j].visible = false
		_pips[j].visible = false

func _apply_staff(snap: Dictionary) -> void:
	# host
	_host.position = restaurant.host_pos if snap["host"] != "greet" else restaurant.host_pos + Vector3(-0.8, 0, 0.4)
	_set_ring(0, restaurant.host_pos, snap["host"] == "overloaded", snap["host"] == "idle")
	# servers
	for i in _servers.size():
		var target = snap["servers"][i] if i < snap["servers"].size() else "idle"
		var pos := _target_pos(target, i)
		_servers[i].position = pos
		var overloaded: bool = (int(snap.get("overload_server", -1)) == i) or (target == "overloaded")
		_set_ring(2 + i, pos, overloaded, target == "idle")
		_path_line(i, pos, target)
	# busser
	var bt = snap.get("busser", "idle")
	_busser.position = _target_pos(bt, 0) if bt != "idle" else restaurant.dish_pos
	_set_ring(1, _busser.position, false, bt == "idle")

func _apply_pass(snap: Dictionary) -> void:
	var n: int = snap["pass"]
	for i in range(0, int(max(n, _plates.size()))):
		var p := _plate(i)
		if i < n:
			p.visible = true
			var col := V0.C_READY
			if n >= 5 and i >= 3:
				col = V0.C_ALERT       # the pile is old/backed up
			elif n >= 3 and i >= 2:
				col = V0.C_WAIT_HARD
			p.material_override = MatLib.flat(col, false, 0.6)
			p.position = restaurant.pass_center + Vector3(-2.6 + i * 0.85, 0.12, 0.0)
		else:
			p.visible = false

# ---- overlay + selection --------------------------------------------------

func set_overlay_mode(m: int) -> void:
	overlay_mode = m
	_apply_overlay_visibility()

func cycle_overlay() -> void:
	set_overlay_mode((overlay_mode + 1) % 4)

func select_table(id: String) -> void:
	_selected = id

func _apply_overlay_visibility() -> void:
	var full := overlay_mode == Overlay.FULL
	var minimal := overlay_mode in [Overlay.MINIMAL, Overlay.FULL, Overlay.SELECTION]
	# table discs + station bars are the baseline signal (MINIMAL+)
	for t in restaurant.tables:
		t["disc"].visible = minimal
	for st in restaurant.stations:
		st["bar"].visible = minimal
	for l in _qlabels:
		l.visible = minimal
	# patience pips, workload rings, pass plates, paths only in FULL
	for p in _pips:
		p.visible = p.visible and full
	for r in _rings:
		if not full:
			r.visible = false
	_paths.visible = full
	if _hud_mode:
		_hud_mode.text = "overlays: %s" % Overlay.keys()[overlay_mode]

# ---- helpers --------------------------------------------------------------

func _seat_world(t: Dictionary) -> Array:
	var seats: int = t["seats"]
	var c: Vector3 = t["center"]
	var top: Vector2 = V0.TABLE_2TOP if seats <= 2 else V0.TABLE_4TOP
	var dx := top.x * 0.5 + 0.34
	if seats <= 2:
		return [c + Vector3(-dx, 0, 0), c + Vector3(dx, 0, 0)]
	return [c + Vector3(-dx, 0, -0.22), c + Vector3(-dx, 0, 0.22), c + Vector3(dx, 0, -0.22)]

func _target_pos(target, server_i: int) -> Vector3:
	if target == "pass" or target == "overloaded":
		return restaurant.pass_center + Vector3(0.7 * server_i - 0.7, 0, 0.9)
	if target == "idle":
		return restaurant.pass_center + Vector3(0.7 * server_i - 0.7, 0, 1.6)
	# a table id
	for t in restaurant.tables:
		if t["id"] == target:
			return t["center"] + Vector3(0, 0, 1.0)
	return restaurant.pass_center

func _set_pip(i: int, at: Vector3, patience: float, show: bool) -> void:
	if i >= _pips.size():
		return
	var pip: MeshInstance3D = _pips[i]
	pip.position = at + Vector3(0, 2.05, 0)
	pip.material_override = MatLib.flat(V0.patience_color(patience), false, 0.8)
	pip.visible = show

func _set_ring(ring_i: int, at: Vector3, overloaded: bool, idle: bool) -> void:
	if ring_i >= _rings.size():
		return
	var r: MeshInstance3D = _rings[ring_i]
	r.position = Vector3(at.x, 0.03, at.z)
	if overloaded:
		r.material_override = MatLib.flat(V0.C_ALERT, false, 0.9)
	elif idle:
		r.material_override = MatLib.flat(V0.C_IDLE, false, 0.5)
	else:
		r.material_override = MatLib.flat(V0.C_ACTIVE, false, 0.6)

func _path_line(i: int, from_pos: Vector3, target) -> void:
	# thin hint line from a server to the table it is serving (FULL overlay only)
	var line_name := "path_%d" % i
	var old := _paths.get_node_or_null(line_name)
	if old:
		old.free()
	if overlay_mode != Overlay.FULL:
		return
	if not (target is String) or target in ["idle", "pass", "overloaded"]:
		return
	var to_pos := _target_pos(target, i)
	var dir := to_pos - from_pos
	var length := dir.length()
	if length < 0.2:
		return
	var mid := (from_pos + to_pos) * 0.5 + Vector3(0, 0.06, 0)
	var line := Placeholder.box(Vector3(0.06, 0.03, length), V0.C_ACTIVE, false)
	line.material_override = MatLib.transparent(V0.C_ACTIVE, 0.55)
	line.position = mid
	line.rotation.y = atan2(dir.x, dir.z)   # align local +Z with the direction
	line.name = line_name
	_paths.add_child(line)

# ---- HUD (2D, CanvasLayer) ------------------------------------------------

func _build_hud() -> void:
	_hud = CanvasLayer.new()
	add_child(_hud)
	var panel := ColorRect.new()
	panel.color = Color(0, 0, 0, 0.46)
	panel.position = Vector2(24, 20)
	panel.size = Vector2(640, 156)
	_hud.add_child(panel)
	_hud_title = _mk_label(Vector2(40, 28), 27, Color.WHITE)
	_hud_clock = _mk_label(Vector2(42, 64), 20, Color("8ecae6"))
	_hud_head = _mk_label(Vector2(42, 92), 18, Color("ffd166"))
	_hud_head.custom_minimum_size = Vector2(590, 44)
	_hud_head.size = Vector2(590, 44)
	_hud_head.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	_hud_mode = _mk_label(Vector2(42, 150), 15, Color("9fb3c8"))
	var tag := _mk_label(Vector2(330, 150), 15, Color("e07a5f"))
	tag.text = "MOCK / SCRIPTED — not a simulation"
	_build_legend()

func _mk_label(pos: Vector2, sz: int, col: Color) -> Label:
	var l := Label.new()
	l.position = pos
	l.add_theme_font_size_override("font_size", sz)
	l.add_theme_color_override("font_color", col)
	_hud.add_child(l)
	return l

func _build_legend() -> void:
	var legend := VBoxContainer.new()
	legend.position = Vector2(24, 900)
	_hud.add_child(legend)
	var roles := [
		["Customer", V0.ROLE[V0.Role.CUSTOMER]["color"]],
		["Host (clipboard)", V0.ROLE[V0.Role.HOST]["color"]],
		["Server (tray)", V0.ROLE[V0.Role.SERVER]["color"]],
		["Cook (toque)", V0.ROLE[V0.Role.COOK]["color"]],
		["Busser (bin)", V0.ROLE[V0.Role.BUSSER]["color"]],
	]
	var states := [
		["available", V0.C_CALM], ["waiting food", V0.C_WAIT_HARD],
		["needs payment / ready", V0.C_READY], ["dirty", V0.C_DIRTY],
		["congested / overloaded", V0.C_ALERT], ["idle", V0.C_IDLE],
	]
	_legend_row(legend, "ROLES", roles)
	_legend_row(legend, "STATES", states)

func _legend_row(parent: VBoxContainer, title: String, items: Array) -> void:
	var t := Label.new()
	t.text = title
	t.add_theme_font_size_override("font_size", 15)
	t.add_theme_color_override("font_color", Color("cfd8e3"))
	parent.add_child(t)
	var row := HBoxContainer.new()
	row.add_theme_constant_override("separation", 12)
	parent.add_child(row)
	for it in items:
		var chip := HBoxContainer.new()
		var sw := ColorRect.new()
		sw.color = it[1]
		sw.custom_minimum_size = Vector2(16, 16)
		chip.add_child(sw)
		var lb := Label.new()
		lb.text = " " + it[0]
		lb.add_theme_font_size_override("font_size", 14)
		lb.add_theme_color_override("font_color", Color("aeb7c2"))
		chip.add_child(lb)
		row.add_child(chip)

func _hud_update(snap: Dictionary) -> void:
	if not _hud_title:
		return
	_hud_title.text = "%d — %s" % [snap["scenario"] + 1, snap["scenario_name"]]
	_hud_clock.text = "service %s" % snap["clock"]
	_hud_head.text = snap["headline"]

func set_hud_visible(v: bool) -> void:
	if _hud:
		_hud.visible = v
