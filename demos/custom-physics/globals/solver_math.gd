extends Node
class_name SolverMath

static func vector_from_to(from : Vector2, to : Vector2):
	return to - from

static func print_num_list(list : Array):
	var s = " ".join(list)

	print(s)



static func area_of_polygon(points : Array):
	var current_area = 0
	var count = points.size()
	
	for i in range(count):
		var p1 = points[i]
		var p2 = points[(i + 1) % count]

		var trapezoid_width = p2.x - p1.x
		var trapezoid_height = abs(p1.y + p2.y) * 0.5

		var trapezoid_area = trapezoid_width * trapezoid_height
		current_area += trapezoid_area

	return current_area

static func area_of_polygon2(points : Array):
	var area = 0.0
	var count = points.size()
	for i in count:
		var p1 = points[i]
		var p2 = points[(i + 1) % count]
		area += (p1.x * p2.y) - (p2.x * p1.y)
	return abs(area) * 0.5


static func node_positions(nodes : Array):
	return nodes.map(func (x): return x.global_position)

static func sum(array : Array, start : Variant = 0):
	return array.reduce(func(accum, x): return accum + x, start)

static func average(array : Array, start : Variant = 0):
	return sum(array, start) / max(1, len(array))
