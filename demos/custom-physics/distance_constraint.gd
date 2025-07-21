extends Node2D

@export var constraint_length : float = 100
@export var on : bool = true

@onready var line = $"Line2D"

@export_node_path var body1_path
@export_node_path var body2_path

@onready var children_bodies : Array[CustomPhysicsBody] = [get_node(body1_path), get_node(body2_path)]

func _ready() -> void:
	assert((null in children_bodies) == false, "missing child body")

func _physics_process(_delta: float) -> void:
	if on == false:
		return

	var current_points : Array = children_bodies.map(func (x): return x.global_position)
	var p1 : Vector2 = current_points[0]
	var p2 : Vector2 = current_points[1]

	var midpoint = (p1 + p2) * 0.5 
	var dir = p1.direction_to(p2)

	var midpint_to_target = (dir * constraint_length * 0.5)

	var t1 = midpoint - midpint_to_target
	var t2 = midpoint + midpint_to_target

	var targets = [t1, t2]

	for i in range(2):
		var b = children_bodies[i]

		b.global_position = targets[i]
		#b.move_and_collide(SolverMath.vector_from_to(b.global_position, targets[i]))

		#children_bodies[0].move_and_collide(SolverMath.vector_from_to(children_bodies[0].global_position, t1) * delta)
		#children_bodies[1].move_and_collide(SolverMath.vector_from_to(children_bodies[1].global_position, t2) * delta)
	
	line.points = children_bodies.map(func (x): return x.global_position)

	print(targets)
