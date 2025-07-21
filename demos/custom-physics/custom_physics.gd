extends PhysicsBody2D
class_name CustomPhysicsBody

var gravity : Vector2 = Vector2.DOWN * 980	
@export var bouncyness : float = 0.6

const JITTER_THRESOLD = 0.1

func calculate_acceleration():
	return gravity

func _physics_process(delta_time: float) -> void:
	var acceleration = calculate_acceleration()
	physics_step(delta_time, acceleration)

@onready var last_pos : Vector2 = global_position

func physics_step(delta_time : float, acceleration : Vector2):



	var start_pos : Vector2 = global_position

	## use last delta time for more accuracy??
	var implicit_velocity = SolverMath.vector_from_to(last_pos, start_pos) / delta_time

	var delta_velocity = acceleration * delta_time
	var relative_pos = (delta_velocity + implicit_velocity) * delta_time


	## use timer?
	#if implicit_velocity.length() < JITTER_THRESOLD:
	#	last_pos = start_pos  # Freeze motion
	#	return

	var col : KinematicCollision2D = move_and_collide(relative_pos, false, 0.08, true)

	var end_pos : Vector2 = global_position
	
	last_pos = start_pos

	if col != null:

		## 0.98 seems to prevent gain of height, should correct code more
		last_pos = end_pos - (relative_pos.bounce(col.get_normal()) * 0.98 * bouncyness)

	#SolverMath.print_num_list([end_pos, implicit_velocity])




	
