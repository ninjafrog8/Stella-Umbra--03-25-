extends Node2D
class_name ComplexEntity

@export var entity_resource : EntityResource
@onready var segments : Array[EntitySegment]
var segments_max_health : float

func _ready():
	setup.call_deferred()

func setup():
	for child in get_children():
		if child is EntitySegment:
			segments.append(child)

	segments_max_health = max_health_sum()

func _process(_delta):

	should_entity_die()

func health_sum():
	return ArrayUtil.iterate_and_sum(segments, func (x, _i): return x.health)

func max_health_sum():
	return ArrayUtil.iterate_and_sum(segments, func (x, _i): return x.entity_resource.max_health)

func should_entity_die():
	print(segments_max_health, " ", health_sum())

	if (1 - (health_sum() / segments_max_health)) * 100 > entity_resource.max_health:
		die()


func die():
	queue_free()
