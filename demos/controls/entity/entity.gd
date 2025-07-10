extends PhysicsBody2D
class_name Entity



@export var entity_resource : EntityResource


func _process(_delta: float) -> void:
	Signals.entity_location.emit(global_position, self)

func damage(damage: float) -> void:
	if entity_resource:
		entity_resource.health -= damage
		if entity_resource.health <= 0:
			queue_free()
	else:
		print("EntityResource not set for entity: ", self.name)
