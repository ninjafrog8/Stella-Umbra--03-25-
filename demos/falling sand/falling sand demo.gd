extends Node2D


const TIME_STEP_INTERVAL := (1.0 / 120.0)

const PIXEL_SIZE = 5
var PIXEL_SHAPE : RectangleShape2D = RandomUtil.make_rectangle_shape(Vector2i(PIXEL_SIZE, PIXEL_SIZE))

var pixels : Array[Pixel] = []

var play_manager = PlayProperties.new()

#class PixelSim extends Chunk:
#
#	var chunks : Array[Chunk] = []
#
#	func 
#
#	func step():
#		for pixel in pixels:
#			pixel.update()

class PlayProperties:
	var paused : bool = true
	var show_borders : bool = true
	var steps : int = 0
	var PIXEL_SIM := Chunk.new() 
	
	var time_passed : float = 0.0

	var debug_sim_chunks : Array[SimChunk]

	func take_step():
		time_passed -= TIME_STEP_INTERVAL
		steps += 1

		if show_borders:
			debug_sim_chunks = PIXEL_SIM.update()
		else:
			PIXEL_SIM.update()
		
		#for pixel in pixels:
			#pixel.lone_update(play_manager.PIXEL_SIM)
	
		if steps % 20 == 0:
			#pixels.append(Pixel.random_pixel())
			PIXEL_SIM.add_pixel(Pixel.random_pixel())

	func take_step_and_draw(node_self):
		take_step()
		node_self.queue_redraw()
		

	func time_process(delta_time : float, node_self):
		if paused == false:
			time_passed += delta_time
		
			var old_steps = steps
			
			while time_passed >= TIME_STEP_INTERVAL:
				take_step()
				
			if old_steps != steps:
				node_self.queue_redraw()

	func draw(node_self):
		for row in PIXEL_SIM.sub_chunks:
			for subchunk in row:
				for pixel in subchunk.pixels:
					node_self.draw_rect(Rect2(Pixel.get_global_pos(pixel.pos, subchunk.position, subchunk.chunk_pixel_size), Vector2i(PIXEL_SIZE, PIXEL_SIZE)), pixel.color)
			
		if show_borders:
			var index = 0
			var total = len(debug_sim_chunks)

			for sim_chunk in debug_sim_chunks:
				var t = float(index) / float(total)
				var c = Color.from_hsv(t, randf_range(0.4, 0.8), 0.5, 0.2)
				for sub in sim_chunk.chunk_batch:
					node_self.draw_rect(Rect2(sub.position * sub.chunk_pixel_size, Vector2(sub.chunk_pixel_size, sub.chunk_pixel_size)), c)

				index += 1

class Chunk extends SubChunk:
	var sub_chunks : Array

	var sub_chunk_size : int 

	var collision_bodies : Array[Body] = []

	func _init():		
		CHUNK_ELEMENT_COUNT = 24

		sub_chunks = []
		for y in range(CHUNK_ELEMENT_COUNT):
			var row : Array[SubChunk] = []
			for x in range(CHUNK_ELEMENT_COUNT):
				row.append(SubChunk.new(Vector2(x, y)))
			sub_chunks.append(row)

		sub_chunk_size = sub_chunks[0][0].chunk_pixel_size
		chunk_pixel_size = sub_chunk_size * CHUNK_ELEMENT_COUNT

	## Returns elements 
	func get_chunk_at_index(pos : Vector2i):
		return sub_chunks[pos.y][pos.x]

	func pixel_at_chunk_position(pos : Vector2i):
		var sub_chunk = get_chunk_at_position(pos)

		# Put in remainder of chunk size, for the sub chunk local

		return sub_chunk.pixel_at_subchunk_position(Vector2i(posmod(pos.x, sub_chunk_size), posmod(pos.y, sub_chunk_size)))

	func get_chunk_at_position(pos : Vector2i):
		return get_chunk_at_index(pixel_position_to_chunk_index(pos))

	func pixel_position_to_chunk_index(pos : Vector2i):
		return floor(pos / float(sub_chunk_size))

	func add_pixel(pixel : Pixel):
		pixels.append(pixel)

		var index = pixel_position_to_chunk_index(pixel.relative_pos)

		var subchunk = get_chunk_at_index(index)

		subchunk.insert_pixel(pixel)

	func global_position_from_chunk_position(pos : Vector2, chunk_pos : Vector2):
		return (chunk_pos * sub_chunk_size) + pos

	func update():
		var chunks_to_merge : Array = []

		#var sim_sub_chunks = ArrayUtil.create_square_grid(CHUNK_ELEMENT_COUNT, null)

		var y := 0
		for row in sub_chunks:
			var x := 0
			for sub_chunk in row:
				if sub_chunk.awake:
					sub_chunk.update_movement()

					var sub_chunk_index = Vector2(x, y)

					#var sim_chunk = SimSubChunk.new(sub_chunk, sim_pixels, sub_chunk_index)
					#ArrayUtil.access_grid_at(sim_sub_chunks, sub_chunk_index, sim_chunk)

					for pixel in sub_chunk.queue_remove:
						var start = pixel.assign_global(self, sub_chunk_index)
						var end = start + pixel.velocity

						var target_chunk_index = pixel_position_to_chunk_index(end)

						chunks_to_merge.append([sub_chunk_index, target_chunk_index])

				x += 1
			y += 1

		return merge_chunks(chunks_to_merge)

	func merge_chunks(chunks_to_merge : Array):
		var sim_chunks_grid : Array = ArrayUtil.create_square_grid(CHUNK_ELEMENT_COUNT, null)

		var simulation_chunks : Array[SimChunk] = []

		var iterate : Callable = func (x, y):
			var index = Vector2(x, y)

			# Get all values that are in the same sub arrays|groups
			var merge_with = ArrayUtil.get_siblings_of_multi(chunks_to_merge, index)

			#DELETE var sim_sub : SimSubChunk = ArrayUtil.access_grid_at(sim_sub_chunks, index)

			var sub_chunk : SubChunk = get_chunk_at_index(index)

			
			# If the simulation sub chunk was asleep but is merging, create it with unsimulated pixels
			#ALREADY CREATED if sim_sub == null:
			#ALREADY CREATED sim_sub = SimSubChunk.new(sub_chunk, sub_chunk.pixels, index)

			#If the simulation sub chunk is merging with another
			if (merge_with.size() > 0):  

				# Get the simulation chunk of sibling
				var current : SimChunk = ArrayUtil.access_grid_at(sim_chunks_grid, merge_with[0])

				# If there is not already a simulation chunk, create it
				if current == null:
					var sim_chunk = SimChunk.new([sub_chunk], self)
					simulation_chunks.append(sim_chunk)
					ArrayUtil.set_grid_at(sim_chunks_grid, index, sim_chunk)

				# Otherwise, add the simulation sub chunk to the existing simulation chunk
				else:
					current.chunk_batch.append(sub_chunk)

			# Otherwise, only simulate it if it's awake
			else:
				if sub_chunk.awake:
					# Create the lonely simulation chunk, it does not need to be added to the grid as it is never accessed
					var sim_chunk = SimChunk.new([sub_chunk], self)

					# Add the simulation chunk to the list of simulation chunks
					simulation_chunks.append(sim_chunk)

		for y in range(CHUNK_ELEMENT_COUNT):
			for x in range(CHUNK_ELEMENT_COUNT):
				iterate.call(x, y)

#		var function = func (sim_chunk_provided):
#			sim_chunk_provided.resolve_collisions()
#
#		var threads = []
#		for sim_chunk in simulation_chunks:
#			var new_thread = Thread.new()
#			threads.append(new_thread)
#
#			new_thread.start(function)
#
#		for thread in threads:
#			thread.wait_to_finish()
#
#		threads.clear()

		for sim_chunk in simulation_chunks:
			sim_chunk.resolve_collisions()

#		var task_id = WorkerThreadPool.add_group_task(Chunk.thread_simchunk.bind(simulation_chunks), simulation_chunks.size())
#		
#		WorkerThreadPool.wait_for_group_task_completion(task_id)
#
		return simulation_chunks

	static func thread_simchunk(sim_chunks, sim_chunk_index):
		sim_chunks[sim_chunk_index].resolve_collisions()

class SimChunk:
	var chunk : Chunk

	var chunk_batch : Array[SubChunk] = []

	var sim_pixels : Array[Pixel] = []

	var moved_pixels : Array[Pixel]

	func _init(chunk_batch_ : Array[SubChunk], chunk_ : Chunk):
		chunk = chunk_
		chunk_batch = chunk_batch_

	func resolve():
		setup2()
		resolve_collisions()

	func setup2():
		moved_pixels = ArrayUtil.iterate_extend(chunk_batch, func (sub_chunk, _index):
			return ArrayUtil.iterate(sub_chunk.queue_remove, func (pixel, _index_):
				pixel.assign_global(chunk, sub_chunk.position)
				return pixel
			)	
		)

		chunk_batch.sort_custom(func (a : SubChunk, b : SubChunk): 
			return Chunk.get_position_id_from_size(a.position, chunk.CHUNK_ELEMENT_COUNT) < Chunk.get_position_id_from_size(b.position, chunk.CHUNK_ELEMENT_COUNT)
		)

	func setup():
		# only find globals for 

		if chunk_batch.size() == 1:
			sim_pixels = chunk_batch[0].pixels + chunk_batch[0].queue_remove
			moved_pixels = chunk_batch[0].queue_remove
			ArrayUtil.iterate(sim_pixels, func (sim_pixel, _index):
				sim_pixel.relative_pos = sim_pixel.position
			)

		else:

			var x_lowest = ArrayUtil.find_most(ArrayUtil.iterate(chunk_batch, func (sim_sub_chunk, _index):
				return sim_sub_chunk.position.x
			), true)
			var y_lowest = ArrayUtil.find_most(ArrayUtil.iterate(chunk_batch, func (sim_sub_chunk, _index):
				return sim_sub_chunk.position.y
			), true)

			sim_pixels = ArrayUtil.iterate_extend(chunk_batch, func (sim_chunk, _index):
				return ArrayUtil.iterate(sim_chunk.pixels + sim_chunk.queue_remove, func (pixel : Pixel, _index2):
					pixel.assign_global(chunk, sim_chunk.position - Vector2i(x_lowest, y_lowest))
					return pixel
				)
			)

			moved_pixels = ArrayUtil.iterate_extend(chunk_batch, func (sim_chunk, _index):
				return sim_chunk.queue_remove	
			)

	func resolve_collisions():
		for subchunk in chunk_batch:
			for pixel in subchunk.pixels:
				if pixel.position_index == -1:
					var new_pos = move_global_pixel(pixel)
					pixel.relative_pos = new_pos
					subchunk.pixel_moved_out(pixel)
					chunk.remove_pixel(pixel)
					chunk.add_pixel(pixel)

				else:
					move_local_pixel(pixel, subchunk)

	func move_local_pixel(pixel : Pixel, subchunk : SubChunk):
		var div = max(pixel.velocity.x, pixel.velocity.y, 1)
		
		var divided_move = pixel.velocity / div

		var pixel_pos : Vector2 = pixel.pos

		for __ in range(max(1, div)):
			var new = pixel_pos + divided_move

			if floor(pixel_pos) != floor(new):
				var collision = local_spot_available(subchunk, new) == false

				if collision:
					subchunk.move_pixel(pixel, pixel_pos)
					return

			pixel_pos = new

		subchunk.move_pixel(pixel, pixel_pos)

	func move_global_pixel(pixel : Pixel):
		var div = max(pixel.velocity.x, pixel.velocity.y, 1)
		
		var divided_move = pixel.velocity / div

		var pixel_pos : Vector2 = pixel.relative_pos

		for __ in range(max(1, div)):
			var new = pixel_pos + divided_move

			if floor(pixel_pos) != floor(new):
				var collision = global_spot_available(new) == false

				if collision:
					return pixel_pos

			pixel_pos = new

		return pixel_pos

	func global_spot_available(global_position : Vector2i):
		return chunk.pixel_at_chunk_position(global_position) == null and bodies_at_spot(global_position) == false

	func local_spot_available(subchunk : SubChunk, local_position : Vector2i):
		return subchunk.pixel_at_subchunk_position(local_position) == null and bodies_at_spot(chunk.global_position_from_chunk_position(local_position, subchunk.position)) == false

	func bodies_at_spot(global_pos : Vector2):
		return ArrayUtil.iterate_until_true(chunk.collision_bodies, func (body, _i) : return body.position_taken(global_pos))
 

class SubChunk:
	## Pixels in the subchunk
	var pixels : Array[Pixel] = []

	var queue_remove : Array[Pixel] = []

	## How many elements can be fit in the chunk, in x and y
	var CHUNK_ELEMENT_COUNT : int = 16
	var chunk_pixel_size : int = CHUNK_ELEMENT_COUNT
	
	var awake : bool = false

	var position : Vector2

	func update_movement():

		awake = false
		for pixel in pixels:
			# If any pixels are awake
			if pixel.asleep == false:
				pixel.update_velocity()
				awake = true

				if get_position_id(pixel.pos + pixel.velocity) == -1:
					queue_remove.append(pixel)

		#pixels.sort_custom(func (a : Pixel, b : Pixel):
		#	return a.position_id < b.position_id
		#)

	## Numbers the position of the pixel in the chunk, as if counting left to right, row by row
	func get_position_id(pos : Vector2i):
		return Chunk.get_position_id_from_size(pos, CHUNK_ELEMENT_COUNT)

	static func get_position_id_from_size(pos : Vector2i, size : int):
		if pos.x < 0 or pos.y < 0 or pos.x >= size or pos.y >= size:
			return -1

		return pos.x + (pos.y * size)

	func index_at_position_id(id : int):

		return pixels.bsearch_custom(Pixel.id_hold(id), func (a, b): return a.position_index < b.position_index)

	## Returns the pixel at the given position, or null if there is none
	func pixel_at_subchunk_position(pos : Vector2i):
		var id = get_position_id(pos)

		var index = index_at_position_id(id)

		# expect to be above range when it needs to be inserted ahead?
		if index < pixels.size() and pixels[index].position_index == id:
			return pixels[index]
		else:
			return null

	func insert_pixel(pixel : Pixel):
		if pixel.asleep == false:
			awake = true

		pixel.make_local(chunk_pixel_size)

		pixels.insert(index_at_position_id(pixel.position_index), pixel)

	func remove_pixel(pixel : Pixel):
		pixels.erase(pixel)

	func pixel_moved_out(pixel : Pixel):
		remove_pixel(pixel)
		queue_remove.erase(pixel)

	func move_pixel(pixel : Pixel, new_pos : Vector2):
		pixel.change_pos(new_pos, chunk_pixel_size)

	func _init(pos_ : Vector2):
		position = pos_
		

class AbstractPixel:
	pass

class Body:
	var shape : RectangleShape2D
	var transform : Transform2D

	func _init(shape_ : RectangleShape2D, transform_ : Transform2D):
		shape = shape_
		transform = transform_

	# Returns true if the pixel collides with the body
	func pixel_collides(pixel : Pixel) -> bool:
		var t = Transform2D(0.0, Vector2(1,1), 0.0, pixel.pos)
		var o = shape.collide(transform, pixel.shape, t)

		return o
	
	## Returns true if there is a pixel at the given global position
	func position_taken(pos : Vector2) -> bool:
		var p = Pixel.new(pos, Color.WHITE)

		return pixel_collides(p)


class Pixel:
	var shape : RectangleShape2D = RandomUtil.make_rectangle_shape(Vector2i(PIXEL_SIZE, PIXEL_SIZE))
	
	var velocity : Vector2
	var color : Variant

	var asleep : bool = false

	var pos : Vector2

	var relative_pos : Vector2

	var position_index : int

	var material : Variant = null

	enum MATERIAL_TYPES { SAND }

	var MATERIALS = {
		MATERIAL_TYPES.SAND : {
			color = Color.from_hsv(0.1, 0.8, 0.8, 0.8),
			gravity = 9.8,
		}
	}
	
	## Apply gravity to velocity and return it in pixels
	func update_velocity() -> Vector2:
		velocity.y += material.gravity * TIME_STEP_INTERVAL
		return velocity


	## Update velocity, apply velocity and return movement in pixels
	func update():
		update_velocity()
		pos += velocity
		return velocity

	func lone_update(pixel_sim):
		update_velocity()
		pos.x += velocity.x

		var move_down = func ():
			pos.y += 1
			if ArrayUtil.iterate_until_true(pixel_sim.collision_bodies, func (pix, _i) : return pix.pixel_collides(self)):
				velocity = Vector2i.ZERO
				pos.y -= 1

		if velocity.y >= 1:
			for __ in range(velocity.y):
				move_down.call()

		if floor(pos.y) != floor(pos.y + velocity.y):
			move_down.call()

		return velocity
		
	func _init(pos_ : Vector2, material_type = 0, color_ : Variant = null):
		pos = pos_
		color = color_
		velocity = Vector2.ZERO

		if material_type in MATERIALS:
			material = MATERIALS[material_type]

	static func id_hold(position_id_):
		var p = Pixel.new(Vector2.ZERO, null)
		p.position_index = position_id_

		return p
		
	static func random_pixel():
		return Pixel.new(Vector2i(0, -10), Pixel.MATERIAL_TYPES.SAND, RandomUtil.random_color())

	static func get_local_pos(pixel_pos : Vector2i, chunk_pixel_size : int):
		return Vector2i(posmod(pixel_pos.x, chunk_pixel_size), posmod(pixel_pos.y, chunk_pixel_size))

	static func get_global_pos(pixel_pos : Vector2i, chunk_pos : Vector2i, chunk_pixel_size : int):
		return (chunk_pos * chunk_pixel_size) + pixel_pos

	func make_local(chunk_pixel_size : int):
		pos = Pixel.get_local_pos(relative_pos, chunk_pixel_size)
		update_local(chunk_pixel_size)

	func assign_global(chunk : Chunk, chunk_position : Vector2i):
		# Calculate and assign the global position of the pixel
		relative_pos = Pixel.get_global_pos(pos, chunk_position, chunk.sub_chunk_size)
		return relative_pos

	func update_local(chunk_pixel_size : int):
		position_index = Chunk.get_position_id_from_size(pos, chunk_pixel_size)

	func change_pos(new_pos : Vector2, chunk_size):
		pos = new_pos
		update_local(chunk_size)

func _draw():
	play_manager.draw(self)

func _ready():
	Signals.collision_body.connect(func (col_shape : Shape2D, col_transform : Transform2D):
		var collision_body = Body.new(col_shape, col_transform)
		play_manager.PIXEL_SIM.collision_bodies.append(collision_body)
	)
	
func _process(delta):

	play_manager.time_process(delta, self)


func borders_shown_toggled(toggled_on):
	play_manager.show_borders = toggled_on


func next_frame():
	play_manager.take_step_and_draw(self)


func pause_toggle(toggled_on):
	play_manager.paused = toggled_on
