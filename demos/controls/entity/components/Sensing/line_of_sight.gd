extends Node2D
class_name LineOfSight

@export var resource : LineOfSightResource

@onready var raycast = $"RayCast2D"
@onready var timer : Timer = $"Timer"

var data : RaycastSweepData
var raycasts_count : float
var half : int

func _ready():
	raycasts_count = resource.raycast_spread_range_degrees / resource.degrees_per_raycast

	half = floori(raycasts_count / 2.0)

	data = RaycastSweepData.new(raycasts_count)

	timer.timeout.connect(sweep)

func sweep():
	data.clear(raycast.global_position)

	var r : LineOfSightResource = resource

	for dg in range(half):
		for dir in [-1, 1]:

			var current_dg = (dg + 1) * dir * r.degrees_per_raycast
			await check_ray(current_dg)

	#print(data)

func check_ray(dg : float):

	raycast.rotation_degrees = dg
	raycast.force_raycast_update()
	if raycast.is_colliding():
		data.add_value(dg, raycast)

class RaycastSweepData:
	var SIZE : int

	var dict : Dictionary[float, RaycastSweepData.DataEntry]
	var objects_in_sight : Array[CollisionObject2D]
	var ray_start : Vector2

	func _init(size_ : float):
		SIZE = floori(size_)

	func clear(ray_start_ : Vector2):
		for v in dict.values():
			(v as Object).free()

		dict.clear()
		objects_in_sight.clear()

		ray_start = ray_start_


	func add_value(dg : float, ray : RayCast2D):
		var c = ray.get_collider()
		dict[dg] = DataEntry.new(ray.get_collision_point(), c)
		if not(c in objects_in_sight):
			objects_in_sight.append(c)

	class DataEntry extends Object:
		var point : Vector2
		var collider : CollisionObject2D
		
		func _init(p : Vector2, c : CollisionObject2D):
			overwrite(p, c)

		func overwrite(p : Vector2, c : CollisionObject2D):
			point = p
			collider = c		

		func _to_string() -> String:
			return "Collision at {0}, with {1}".format([point, collider])

	func get_entry(dg) -> RaycastSweepData.DataEntry:
		return dict.get(dg)

	func get_entries_by_obj(obj : CollisionObject2D) -> Array:
		## could be made more efficient

		var correct_keys = []
		for key in dict.keys():
			if dict[key].collider == obj:
				correct_keys.append(key)
		return correct_keys
 

	func _to_string() -> String:

		var f = func(x, _i): return str(x) + "\n" 

		return ArrayUtil.sum(
			ArrayUtil.iterate(
				ArrayUtil.zip(
					dict.keys(),
					dict.values(),
				),
				f
			)
		)

	
