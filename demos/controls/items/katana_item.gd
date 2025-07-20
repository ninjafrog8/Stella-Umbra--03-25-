extends WeaponItem
class_name Katana 

enum Attacks { STAB, SWING }

## construct animation player args automatically? (ask for name once, speed forward and backwards)
var attacks : Array[Attack] = [
	Attack.new(
		20.0,
		["Stab", -1, 1.5],
		["Stab", -1, -1, true],
		self
	),
	RestrictedAttack.new(
		10.0,
		["Swing", -1, 1.0],
		["SwingRev", -1, 1.0],
		self
	)
]

@onready var pivot = $"Transform/Pivot"
@onready var anim : AnimationPlayer = $"AnimationPlayer"
@onready var area = $"Transform/Pivot/Area2D"
@onready var transform_node : Node2D = $"Transform"

var entities_in_item : Array[Entity]
var entities_attacked : Array[Entity]
var is_attacking = false
var attack_performed = null

func _init():
	ATTACK_CYCLE_END = len(Attacks)


func _process(_delta):
	if is_attacking:
		for b in entities_in_item:
			if not(b in entities_attacked) and not(b is Player):
				entities_attacked.append(b)
				(b as Entity).deal_damage(attack_performed.damage)


func event_in_dir(dir):
	
	## bad practice, due to rotation of sprite in image, relevant scale is y
	return same_sign(dir.x, global_scale.y)

func do_attack_cycle(cycle: int, pos: Vector2, direction: Vector2, enemies):
	if event_in_dir(direction) and is_attacking == false:
		attacks[cycle].do_attack.call(pos, direction, enemies)

class Attack:
	var damage: float
	var anim_args : Array
	var anim_reset_args : Array
	var item : Katana

	func _init(d, forward, back, item_) -> void:
		damage = d
		anim_args = forward
		anim_reset_args = back
		item = item_


	func attack_end():
		await item.anim.animation_finished

		item.is_attacking = false
		item.anim.play.callv(anim_reset_args)
		#("Stab", -1.0, -1, true)
		await item.anim.animation_finished
		item.anim.play("RESET")

		if item.is_attacking == false:
			item.transform_node.rotation_degrees = 0

		item.entities_attacked = []

	func do_attack(position: Vector2, direction: Vector2, enemies):
		item.is_attacking = true
		item.attack_performed = self

		transform_item(position, direction, enemies, item.transform_node)
		#item.anim.play("Stab", -1, 2.0)
		
		item.anim.play.callv(anim_args)

		await attack_end()

	func transform_item(pos : Vector2, dir : Vector2, enemies, transform_node : Node2D):
		
		transform_node.look_at(pos)

class RestrictedAttack extends Attack:
	func transform_item(pos : Vector2, dir : Vector2, enemies, transform_node : Node2D):
		var look_at = Vector2(100, 30).normalized() 

		var left_right_dir = Vector2(-1, 1) if dir.x < 0 else Vector2(1, 1)

		var new_pos = (left_right_dir * look_at) + transform_node.global_position

		transform_node.look_at(
			new_pos
		)

func _on_area_2d_body_entered(body):
	if body is Entity:
		entities_in_item.append(body)

func _on_area_2d_body_exited(body):
	if body is Entity:
		entities_in_item.erase(body)

func defend(pos: Vector2, direction: Vector2, enemies):


	if event_in_dir(direction):
		transform_node.look_at(pos)
