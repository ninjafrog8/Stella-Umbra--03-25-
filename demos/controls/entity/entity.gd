extends PhysicsBody2D
class_name Entity



@export var entity_resource : EntityResource


func _process(_delta: float) -> void:
	Signals.entity_location.emit(global_position, self)

func deal_damage(damage_to_deal: float) -> void:
	if entity_resource:
		entity_resource.health -= damage_to_deal
		if entity_resource.health <= 0:
			queue_free()
	else:
		print("EntityResource not set for entity: ", self.name)
