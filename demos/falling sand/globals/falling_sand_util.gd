extends RefCounted
class_name FallingSandUtil

static func should_reverse_range(is_reversed : bool, value : int):
	if is_reversed:
		return reversed_range(value)
	return range(value)

static func reversed_range(value : int):
	return range(value -1, -1, -1)

static func iterate_rect(function : Callable, rect : Rect2i, reverse_x : bool = false, reverse_y : bool = false) -> Array:
	var output = []
	for y in should_reverse_range(reverse_y, rect.size.y):
		for x in should_reverse_range(reverse_x, rect.size.x):
			var pos = Vector2i(x, y) + rect.position
			output.append(function.call(pos))

	return output
