extends RefCounted
class_name FallingSandUtil

static func should_reverse_range(is_reversed : bool, value : int):
	if is_reversed:
		return reversed_range(value)
	return range(value)

static func reversed_range(value : int):
	return range(value -1, -1, -1)
	
static func col_vec4f(col : Color):

	return Vector4(col.r, col.g, col.b, col.a)
