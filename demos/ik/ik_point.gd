extends Node2D
class_name IKPoint

@export var debug_color : Color

func _process(delta):
	pass

func _draw() -> void:
	draw_circle(position, 5, debug_color)

func apply_constraint_to(next_pos : Vector2, length : float):
	var dir = next_pos.direction_to(global_position)

	var new_pos = next_pos + (dir * length)

	global_position = new_pos
