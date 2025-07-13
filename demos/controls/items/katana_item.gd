extends WeaponItem
class_name Katana 

enum Attacks { STAB, SWING }

@onready var pivot = $"Transform/Pivot"
@onready var anim = $"AnimationPlayer"
@onready var area = $"Transform/Pivot/Area2D"

var entities_in_item : Array[Entity]
var entities_attacked : Array[Entity]
var is_attacking = false

func _init():
	ATTACK_CYCLE_END = len(Attacks)


func _process(_delta):
	if is_attacking:
		for b in entities_in_item:
			if not(b in entities_attacked):
				entities_attacked.append(b)
				(b as Entity).deal_damage(damage_dealt)

static func same_sign(a, b):
	return (a >= 0 and b >= 0) or (a <= 0 and b <= 0)

func do_attack_cycle(cycle: int, position: Vector2, direction: Vector2, enemies):
	print(global_scale)

	## bad practice, rotation causes relevant scale to be y
	if same_sign(direction.x, global_scale.y):
		is_attacking = true

		if cycle == Attacks.STAB:
			stab(position, direction, enemies)

		if cycle == Attacks.SWING:
			swing()

		await anim.animation_finished
		anim.play("RESET")
		is_attacking = false

func stab(position: Vector2, direction: Vector2, enemies):
	anim.play("Stab")

func swing():
	anim.play("Swing")

func _on_area_2d_body_entered(body):
	if body is Entity:
		entities_in_item.append(body)

func _on_area_2d_body_exited(body):
	if body is Entity:
		entities_in_item.erase(body)
