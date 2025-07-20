extends Node2D
class_name SimpleSensing

@onready var los = $"LOS"
const DataEntry = LineOfSight.RaycastSweepData.DataEntry

var object_detected_location : Vector2 

func detection_chance(obj : CollisionObject2D) -> float:

	var dgs : Array = [] 
	for o in los.data.objects_in_sight:
		if o == obj:
			dgs = colliding_with_object(obj)
			break

	if dgs.size() == 0:
		return 0.0

	var entries = dgs.map(func(x): return los.data.get_entry(x))
	
	var weighted = ArrayUtil.iterate(dgs, func(dg, i_):
		var c: Curve = los.resource.ray_detection_falloff
		var x = abs(dg) / (los.resource.raycast_spread_range_degrees / 2.0)

		return clamp(c.sample(x), 0, 1) 	
	)

	## inpure, needs fix
	object_detected_location = obj.global_position

	return weighted.max()

	#const RAY_PROPORTION_FOR_POTENTIAL_MAX = 0.1
	#return clamp(weighted / (los.raycasts_count * RAY_PROPORTION_FOR_POTENTIAL_MAX), 0.0, 1.0)

func colliding_with_object(obj : CollisionObject2D) -> Array:
	return los.data.get_entries_by_obj(obj) 
