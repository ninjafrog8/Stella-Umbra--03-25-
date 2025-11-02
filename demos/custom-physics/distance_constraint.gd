extends Node2D
class_name DistanceConstraintGD

@export var constraint_length : float = 100
@export var on : bool = true

@onready var line = $"Line2D"

@export var body1 : CustomPhysicsBodyGD
@export var body2 : CustomPhysicsBodyGD

var children_bodies : Array[CustomPhysicsBodyGD]

#func _init(body1_, body2_, d : float) -> void:
#	if body1_ is CustomPhysicsBodyGD:
#		body1 = body1_
#	if body1_ is CustomPhysicsBodyGD:
#		body2 = body2_
#	else:
#		print(" custom physics not body recieved")

#	constraint_length = d

func _ready() -> void:
	if on == true:
		children_bodies = [body1, body2]
		if( null in children_bodies):
			print("missing child body")

		else:
			PhysicsManager.physics_constraint_process.connect(process)

func process(_delta: float) -> void:
	if on == false:
		return

	var current_points : Array = children_bodies.map(func (x): return x.global_position)
	var p1 : Vector2 = current_points[0]
	var p2 : Vector2 = current_points[1]

	var midpoint = (p1 + p2) * 0.5 
	var dir = p1.direction_to(p2)

	var midpint_to_target = (dir * constraint_length * 0.5)

	var targets = [-1, +1].map(func(x): return midpoint + (x * midpint_to_target))

	for i in range(2):
		var b = children_bodies[i]

		var relative_adjustment = SolverMath.vector_from_to(b.global_position, targets[i])
		b.constraint_adjustments.append(relative_adjustment)

## not physics calc, so only needs to be done on frame render
func _process(_delta: float) -> void:
	if line != null:
		line.points = children_bodies.map(func (x): return x.global_position)
