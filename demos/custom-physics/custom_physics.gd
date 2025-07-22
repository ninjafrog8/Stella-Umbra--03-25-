extends PhysicsBody2D
class_name CustomPhysicsBody

var gravity : Vector2 = Vector2.DOWN * 980	
@export var bouncyness : float = 0.6

const JITTER_THRESOLD = 5

var constraint_adjustments : Array[Vector2] = []

func _ready() -> void:
	PhysicsManager.physics_object_process.connect(process)
	PhysicsManager.enforce_constraint_process.connect(enforce_constraints)

func calculate_acceleration():
	return gravity

func process(delta_time: float) -> void:
	var acceleration = calculate_acceleration()
	physics_step(delta_time, acceleration)

func enforce_constraints(delta_time : float):
	physics_constraint_step(delta_time)

@onready var last_pos : Vector2 = global_position

func physics_step(delta_time : float, acceleration : Vector2):
	var adjust = constraint_adjustments.reduce(func(accum, v): return accum + v, Vector2.ZERO) / max(1, len(constraint_adjustments))

	var start_pos : Vector2 = global_position 

	## use last delta time for more accuracy??
	var implicit_velocity = SolverMath.vector_from_to(last_pos, start_pos) / delta_time

	var delta_velocity = acceleration * delta_time
	var relative_pos = (delta_velocity + implicit_velocity) * delta_time + adjust
	
	constraint_adjustments = []

	var col : KinematicCollision2D = move_and_collide(relative_pos, false, 0.08, true)

	var end_pos : Vector2 = global_position
	
	last_pos = start_pos



	if col != null:
		#if implicit_velocity.length() < JITTER_THRESOLD:
		#	last_pos = end_pos  # Freeze motion
		#	return

		## 0.98 seems to prevent gain of height, should correct code more
		last_pos = end_pos - (relative_pos.bounce(col.get_normal()) * 0.98 * bouncyness)

	#SolverMath.print_num_list([end_pos, implicit_velocity])

func physics_constraint_step(_delta_time : float):
	var adjust = constraint_adjustments.reduce(func(accum, v): return accum + v, Vector2.ZERO) / max(1, len(constraint_adjustments))

	var relative_pos = adjust
	
	constraint_adjustments = []

	var col : KinematicCollision2D = move_and_collide(relative_pos, false, 0.08, true)

	var end_pos : Vector2 = global_position
	
	#last_pos = start_pos

	if col != null:
		pass

		## 0.98 seems to prevent gain of height, should correct code more
		
		#last_pos = end_pos - (relative_pos.bounce(col.get_normal()) * 0.98 * bouncyness)

	
