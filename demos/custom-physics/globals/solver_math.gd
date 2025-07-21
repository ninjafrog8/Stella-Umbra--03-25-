extends Node
class_name SolverMath

static func vector_from_to(from : Vector2, to : Vector2):
	return to - from

static func print_num_list(list : Array):
	var s = " ".join(list)

	print(s)
