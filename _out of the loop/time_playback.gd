extends Node

@onready var timer : Timer = $Timer

signal record_add (recording : Recording)
signal record_remove (recording : Recording)
signal playback (recording : Recording)


var time_record : Array[Recording] = []

func _ready() -> void:
	record_add.connect(func (recording : Recording):  
		time_record.append(recording)
	)
	record_remove.connect(func (recording : Recording):
		time_record.erase(recording)
	)

class Recording: 
	enum  { RECORD, PLAY }
	var state : int = RECORD

	var target : Node2D
	var duplicate : Node2D

	var snapshot_cursor : int = 0
	var snapshots : Array[Transform2D] = []

	func _init(node_ : Node2D):
		target = node_

	func update():
		if state == RECORD:
			var transform = target.global_transform
			snapshots.append(transform)

		elif state == PLAY:
			if snapshots.size() > 0:
				var transform = snapshots[snapshot_cursor]
				duplicate.global_transform = transform
				snapshot_cursor = (snapshot_cursor + 1) % snapshots.size()

	func playback():
		state = PLAY
		if duplicate == null:
			duplicate = target.duplicate()
			duplicate.real = false

			target.get_parent().add_child(duplicate)


func _process(delta):
	for recording in time_record:
		recording.update()
