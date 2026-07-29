extends Node3D
## V0 sandbox root — Phase A scaffold stub.
## The full procedural sandbox (restaurant + cameras + scripted service +
## overlays) is assembled here in Phase B. This stub only proves the project
## opens, the V0 config autoload resolves, and the scale lock is readable.
func _ready() -> void:
	print("[V0] %s — scaffold OK. Scale lock: 1 unit = %.1f m." % [V0.TRACK_NAME, V0.SCALE_UNIT_M])
	print("[V0] Data kind: %s (owns no gameplay truth)." % V0.DATA_KIND)
