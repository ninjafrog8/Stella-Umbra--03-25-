extends PhysicsBody2D
class_name Entity

@export var entity_resource : EntityResource
@onready var health = entity_resource.max_health
var alive = true

func _ready():
	entity_resource = entity_resource.duplicate()

func _process(_delta: float) -> void:
	Signals.entity_location.emit(global_position, self)

func deal_damage(damage_to_deal: float) -> void:
	if entity_resource:
		if alive:
			health -= damage_to_deal
			if health <= 0:
				health = min(0, health)
				die()
				alive = false
	else:
		print("EntityResource not set for entity: ", self.name)

func die():
	queue_free()


func get_player() -> Player:
	return Player.get_player_from_node(self)
