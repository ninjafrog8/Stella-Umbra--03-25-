extends Node2D
class_name IKChain

var chain_points : Array[Node2D]

@export var point : IKPoint

@export var lengths : Array[float] = [50, 50, 50]
@onready var point_count = lengths.size()
@onready var end_effector = $"End Effector"
@export var line : Line2D  

var target : Vector2 = Vector2.ZERO

func _ready() -> void:
	chain_points.append(point)

	for i in range(point_count -1):
		var p = point.duplicate()
		chain_points.append(p)
		add_child(p)

	for p in chain_points:
		pass

func _process(delta):

	if Input.is_action_pressed("left_click"):
		target = get_global_mouse_position()

	end_effector.global_position = target
	chain_points[-1].global_position = target

	for i in range(point_count -2, -1, -1):
		var p = chain_points[i]
		var l = lengths[i]

		var target_pos = chain_points[i + 1].global_position

		p.apply_constraint_to(target_pos, l)

	chain_points[0].global_position = global_position

	for i in range(1, point_count, 1):
		var p = chain_points[i]
		var l = lengths[i]

		var target_pos = chain_points[i - 1].global_position

		p.apply_constraint_to(target_pos, l)

	if line != null:
		line.points = get_point_positions()


func get_point_positions():
	return SolverMath.node_positions(chain_points)
