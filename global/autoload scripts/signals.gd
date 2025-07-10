extends Node
## falling sand
signal collision_body(shape : Shape2D, transform : Transform2D)



## controls
signal interaction(position: Vector2, emitter: Object)

signal entity_location(position: Vector2, entity: Entity)