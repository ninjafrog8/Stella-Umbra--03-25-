extends Node2D

@export var constraint_length : float = 100
@export var on : bool = true

@onready var line = $"Line2D"

@export_node_path var body1_path
@export_node_path var body2_path

@onready var children_bodies : Array[CustomPhysicsBody] = [get_node(body1_path), get_node(body2_path)]

func _ready() -> void:
	assert((null in children_bodies) == false, "missing child body")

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
		b.constraint_adjustments += relative_adjustment

	line.points = children_bodies.map(func (x): return x.global_position)
