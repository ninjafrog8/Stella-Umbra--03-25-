extends Node

var input_direction : Vector2 = Vector2.ZERO


func process_input_direction():
	input_direction = Vector2.ZERO
	if Input.is_action_pressed("right"):
		input_direction += Vector2.RIGHT
	if Input.is_action_pressed("left"):
		input_direction += Vector2.LEFT
	if Input.is_action_pressed("down"):
		input_direction += Vector2.DOWN
	if Input.is_action_pressed("up"):
		input_direction += Vector2.UP
	return input_direction
