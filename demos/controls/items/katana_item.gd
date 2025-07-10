extends WeaponItem
class_name Katana 



func do_attack_cycle(cycle: int, position: Vector2, direction: Vector2, enemies):
	if cycle == 0:
		stab(position, direction, enemies)


func stab(position: Vector2, direction: Vector2, enemies):
	hand.position += direction * 5

	hand.look_at(position)
	hand.rotate(deg_to_rad(90))
