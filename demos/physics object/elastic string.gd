extends Node2D
class_name ElasticString

@export var length : float = 100
@export var spring_constant : float = 10

@onready var START_BODY : RigidBody2D = $"Start"
@onready var END_BODY : RigidBody2D = $"End"

@onready var LINE = $"Line"

@onready var rotated = $"AnimatableBody2D"

@export var radius := 10


func _ready():
	pass

func _physics_process(_delta):
	var dif : Vector2 = diff()
	var l = dif.length()
	var n = dif.normalized()
	var start = START_BODY.global_position + (n * radius)
	var end = END_BODY.global_position + (-n * radius)
	apply(n, start, end)

	rotated.rotate(-10 * _delta)

	LINE.points[0] = START_BODY.global_position
	LINE.points[1] = END_BODY.global_position 
	LINE.width = (length / l) * radius * 1.9


func diff() -> Vector2:
	return END_BODY.global_position - START_BODY.global_position

func distance_between() -> float:
	return diff().length()  

func apply(normal : Vector2, start : Vector2, end : Vector2) -> void:
	var d = distance_between()

	var extension = max(d - length, 0)

	var force = extension * spring_constant * -1

	START_BODY.apply_force(normal * force, start) 
	END_BODY.apply_force(-normal * force, end)

