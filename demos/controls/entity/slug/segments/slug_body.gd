extends ComplexEntity

@export var slug_segments_resource : SlugSegmentResource

@onready var physics_body = $"PhysicsObject"

func _ready():
	var r = slug_segments_resource

	print("loaded")

	var last_center = 0

	for s in r.segment_sizes:
		var new = physics_body.duplicate()
		add_child(new)

		var col = CollisionShape2D.new()

		var circle = CircleShape2D.new()
		circle.radius = s

		col.shape = circle

		var new_center = last_center + circle.radius * r.overlap
		col.position.x = last_center  
		col.position.y = -circle.radius

		new.add_child(col)
		last_center = new_center

		print(s)

	super()
