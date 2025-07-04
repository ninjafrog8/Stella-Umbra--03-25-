extends Object
class_name RandomUtil


static func make_rectangle_shape(size : Vector2) -> RectangleShape2D:
	var r := RectangleShape2D.new()

	r.size = size
	return r


static func random_color() -> Color:
	# Generate random values for red, green, and blue (0-255 range)
	var red = randi_range(0, 255)
	var green = randi_range(0, 255)
	var blue = randi_range(0, 255)
	
	# Combine the RGB components into a single integer
	var hex_color = int(red) << 16 | int(green) << 8 | int(blue)
	return Color.hex(hex_color)


static func find_closest(target : Vector2, array, access : Variant = null):
	var new_array = (array if access == null else ArrayUtil.iterate(array, access)) as Array[Vector2]
	
	var closest_index = null
	var closest_pos = null
	var closest_distance = INF
	for i in range(len(array)):
		var val : Vector2 = new_array[i]
		var d = (val).distance_to(target)
		if d < closest_distance:
			closest_index = i
			closest_pos = val
			closest_distance = d
			
	return [(array[closest_index] if closest_index != null else null), closest_pos, closest_distance]

static func smooth_lerp(current : float, target : float, sharpness : float, delta : float):
	return lerp(current, target, 1.0 - pow(sharpness, delta))
	
## var speed = -log(1.0 - percent) / duration  
## So if you want to reach 99% of the target in 0.5 seconds, use speed ≈ 9.21
static func formula_smooth_lerp(current : float, target : float, speed : float, delta : float):
	return lerp(current, target, 1.0 - exp(-speed * delta))
	
static func smooth_lerp_by_duration(current: float, target: float, duration: float, delta: float, percent: float = 0.99) -> float:
	if duration <= 0.0:
		return target  # snap instantly if duration is zero or negative
	var speed = -log(1.0 - percent) / duration
	
	return formula_smooth_lerp(current, target, speed, delta)
