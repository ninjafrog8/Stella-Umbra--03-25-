extends Node2D
class_name CircleConstraintGD

var particles : Array[CustomPhysicsBodyGD] = []

@export var child_particle : CustomPhysicsBodyGD
@export var child_constraint : DistanceConstraintGD
@export var radius : float = 50
@export var point_count : int = 10
@export var start_dg : float = 0.0

var desired_area : float 
@export var scaling_coefficient : float = 0.01

func _ready() -> void:
	var start = Vector2.UP.rotated(deg_to_rad(start_dg)) * radius

	for i in range(point_count):
		var new_particle = child_particle.duplicate()
		new_particle.position = start

		start = start.rotated(2 * PI / point_count)
		
		add_child(new_particle)

		particles.append(new_particle)

	var particle_distance = particles[1].global_position.distance_to(particles[2].global_position) 

	for i in range(point_count):
		var b1 = particles[i - 1]
		var b2 = particles[i]

		var constraint = child_constraint.duplicate()
		constraint.body1 = b1
		constraint.body2 = b2
		constraint.on = true
		constraint.constraint_length = particle_distance 

		get_tree().get_root().add_child.call_deferred(constraint)


	child_particle.queue_free()
	child_constraint.queue_free()

	var points = get_points()
	desired_area = SolverMath.area_of_polygon2(points)

	PhysicsManager.physics_constraint_process.connect(constraint_process)
	PhysicsManager.physics_object_process.connect(object_process)

	var largest_point : Vector2 = points.max()

	p.uv = points.map(func(x): return x )

func constraint_process(delta):
	dilation(delta)

func object_process(_delta):
	if Input.is_mouse_button_pressed(MOUSE_BUTTON_LEFT):
		var target = get_global_mouse_position()
		var avg_pos = get_center()

		var dir = avg_pos.direction_to(target)

		apply_force(dir * 2000)


@onready var p : Polygon2D = get_parent().get_node("Polygon2D")

func _process(delta: float) -> void:
	p.polygon = get_points()

func dilation(delta : float):
	var points = get_points()
	var current_area = SolverMath.area_of_polygon2(points)

	var scale_multiplicand = scaling_coefficient * (desired_area - current_area)

	#SolverMath.print_num_list([desired_area, current_area])

	for i in range(particles.size()):
		scale_particle(i, scale_multiplicand, delta)

func scale_particle(index : int, scale_multiplicand : float, _delta : float):
	var next = particles[wrap_particle_index(index + 1)].global_position
	var before = particles[index - 1].global_position

	var from_to = SolverMath.vector_from_to(before, next)
	var normal = from_to.normalized()

	var perp = normal.rotated(deg_to_rad(-90))

	particles[index].constraint_adjustments.append(perp * scale_multiplicand)


func wrap_particle_index(index : int):
	return index % particles.size()


func apply_force(force : Vector2):
	for p in particles:
		p.apply_force(force)

func get_points():
	return SolverMath.node_positions(particles)

func get_center():
	return SolverMath.average(get_points(), Vector2.ZERO)
