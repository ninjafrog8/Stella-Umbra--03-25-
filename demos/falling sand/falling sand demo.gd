extends Node2D

const TIME_STEP_INTERVAL := (1.0 / 120.0)
var time_passed : float = 0.0
var steps : int = 0

const PIXEL_SIZE = 5
var PIXEL_SHAPE : RectangleShape2D = RandomUtil.make_rectangle_shape(Vector2i(PIXEL_SIZE, PIXEL_SIZE))

var PIXEL_SIM := Chunk.new() 

const GRAVITY := 9.8

var pixels : Array[Pixel] = []

#class PixelSim extends Chunk:
#
#	var chunks : Array[Chunk] = []
#
#	func 
#
#	func step():
#		for pixel in pixels:
#			pixel.update()


class Chunk extends SubChunk:
	var sub_chunks : Array

	var sub_chunk_size : int 

	var collision_bodies : Array[Body] = []

	func _init():

		sub_chunks = []
		for x in range(CHUNK_ELEMENT_COUNT):
			var row : Array[SubChunk] = []
			for y in range(CHUNK_ELEMENT_COUNT):
				row.append(SubChunk.new())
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

	func add_pixel(sim_pixel : SimPixel):
		var chunk = get_chunk_at_position(sim_pixel.pixel.pos)

		# Make it sort?
		chunk.pixels.append(sim_pixel.pixel)

	func global_position_from_chunk_position(pos : Vector2i, chunk_pos : Vector2i):
		return (chunk_pos * sub_chunk_size) + pos

	func update():
		var chunks_to_merge : Array = []

		var sim_sub_chunks = ArrayUtil.create_square_grid(CHUNK_ELEMENT_COUNT, null)

		var y := 0
		for row in sub_chunks:
			var x := 0
			for sub_chunk in row:
				if sub_chunk.awake:
					var sim_pixels = sub_chunk.update_movement(self)

					var sub_chunk_index = Vector2i(x, y)

					var sim_chunk = SimSubChunk.new(sub_chunk, sim_pixels, sub_chunk_index)
					ArrayUtil.access_grid_at(sim_sub_chunks, sub_chunk_index, sim_chunk)

					for sim_pixel in sub_chunk.queue_remove:
						var start = sim_pixel.get_global(self, sub_chunk_index)
						var end = start + sim_pixel.movement

						var target_chunk_index = pixel_position_to_chunk_index(end)

						chunks_to_merge.append([sub_chunk_index, target_chunk_index])

				x += 1
			y += 1

		merge_chunks(chunks_to_merge, sim_sub_chunks)

	func merge_chunks(chunks_to_merge : Array, sim_sub_chunks : Array):
		var sim_chunks_grid : Array = ArrayUtil.create_square_grid(CHUNK_ELEMENT_COUNT, null)

		var simulation_chunks : Array[SimChunk] = []

		var iterate : Callable = func (x, y):
			var index = Vector2i(x, y)

			# Get all values that are in the same sub arrays|groups
			var merge_with = ArrayUtil.get_siblings_of_multi(chunks_to_merge, index)

			var sim_sub : SimSubChunk = ArrayUtil.access_grid_at(sim_sub_chunks, index)

			var sub_chunk : SubChunk = get_chunk_at_index(index)

			# If the simulation sub chunk was asleep but is merging, create it with unsimulated pixels
			if sim_sub == null:
				sim_sub = SimSubChunk.new(sub_chunk, sub_chunk.pixels, index)

			#If the simulation sub chunk is merging with another
			if (merge_with.size > 0):  

				# Get the simulation chunk of sibling
				var current : SimChunk = ArrayUtil.access_grid_at(sim_chunks_grid, merge_with[0])

				# If there is not already a simulation chunk, create it
				if current == null:
					var sim_chunk = SimChunk.new([sim_sub], self)
					simulation_chunks.append(sim_chunk)
					ArrayUtil.set_grid_at(sim_chunks_grid, index, sim_chunk)

				# Otherwise, add the simulation sub chunk to the existing simulation chunk
				else:
					current.chunk_batch.append(sim_sub)

			# Otherwise, only simulate it if it's awake
			else:
				if sub_chunk.awake:
					# Create the lonely simulation chunk, it does not need to be added to the grid as it is never accessed
					var sim_chunk = SimChunk.new([sim_sub], self)

					# Add the simulation chunk to the list of simulation chunks
					simulation_chunks.append(sim_chunk)

		for y in range(CHUNK_ELEMENT_COUNT):
			for x in range(CHUNK_ELEMENT_COUNT):
				iterate.call(x, y)

		for sim_chunk in simulation_chunks:
			sim_chunk.resolve_collisions()

class SimSubChunk:
	var sub_chunk : SubChunk
	var sim_pixels : Array[SimPixel]
	var position : Vector2i

	func _init(sub_chunk_ : SubChunk, sim_pixels_ : Array, position_ : Vector2i):
		position = position_
		sub_chunk = sub_chunk_
		sim_pixels = sim_pixels_

class SimChunk:
	var chunk : Chunk

	var chunk_batch : Array[SimSubChunk] = []

	var sim_pixels : Array[SimPixel] = []

	func _init(chunk_batch_, chunk_ : Chunk):
		chunk = chunk_
		chunk_batch = chunk_batch_

	func resolve():
		setup()
		resolve_collisions()

	func setup():
		if chunk_batch.size() == 1:
			sim_pixels = chunk_batch[0].sim_pixels

			ArrayUtil.iterate(sim_pixels, func (sim_pixel, _index):
				sim_pixel.global_position = sim_pixel.position
			)
		else:
			var x_lowest = ArrayUtil.find_most(ArrayUtil.iterate(chunk_batch, func (sim_sub_chunk, _index):
				return sim_sub_chunk.position.x
			), true)
			var y_lowest = ArrayUtil.find_most(ArrayUtil.iterate(chunk_batch, func (sim_sub_chunk, _index):
				return sim_sub_chunk.position.y
			), true)

			sim_pixels = ArrayUtil.iterate_extend(chunk_batch, func (sim_sub_chunk, _index):
				return ArrayUtil.iterate(sim_sub_chunk.sim_pixels, func (sim_pixel : SimPixel, _index2):
					sim_pixel.get_global(chunk, sim_sub_chunk.position - Vector2i(x_lowest, y_lowest))
					return sim_pixel
				)
			)

	func resolve_collisions():
		pass

class SubChunk:
	## Pixels in the subchunk
	var pixels : Array[Pixel] = []

	var queue_remove : Array[Pixel] = []

	## How many elements can be fit in the chunk, in x and y
	const CHUNK_ELEMENT_COUNT : int = 16
	var chunk_pixel_size : int = CHUNK_ELEMENT_COUNT
	
	var awake : bool = true

	func update_movement():
		var sim_pixels : Array[SimPixel] = []

		for pixel in pixels:
			sim_pixels.append(SimPixel.create_and_update(pixel, self))

		pixels.sort_custom(func (a : SimPixel, b : SimPixel):
			return a.position_id < b.position_id
		)
			
		awake = false
		for sim_pixel in sim_pixels:
			if sim_pixel.movement != Vector2i.ZERO:
				awake = true
				break

		for sim_pixel in sim_pixels:
			if sim_pixel.target_position_id < 0:
				queue_remove.append(sim_pixel.pixel)
			else:
				break
			
		return sim_pixels


	## Numbers the position of the pixel in the chunk, as if counting left to right, row by row
	func get_position_id(pos : Vector2i):
		if pos.x < 0 or pos.y < 0 or pos.x >= CHUNK_ELEMENT_COUNT or pos.y >= CHUNK_ELEMENT_COUNT:
			return -1

		return pos.x + (pos.y * CHUNK_ELEMENT_COUNT)

	## Returns the pixel at the given position, or null if there is none
	func pixel_at_subchunk_position(pos : Vector2i, pixels_by_id : Array[int]):
		var id = get_position_id(pos)

		var index = pixels_by_id.bsearch(id)

		if pixels_by_id[index] == id:
			return pixels[index]
		else:
			return null

class AbstractPixel:
	pass

class Body:
	var shape : Shape2D
	var transform : Transform2D

	func _init(shape_ : Shape2D, transform_ : Transform2D):
		shape = shape_
		transform = transform_

	# Returns true if the pixel collides with the body
	func pixel_collides(pixel : Pixel) -> bool:
		return shape.collide(transform, pixel.shape, Transform2D(0.0, pixel.pos))

class SimPixel:
	var pixel : Pixel
	var global_position : Vector2i
	var movement : Vector2i
	var target_position_id : int
	var start_position_id : int
	var sub_chunk_owner : SubChunk

	func get_global(chunk : Chunk, chunk_position : Vector2i):
		# Calculate and assign the global position of the pixel
		global_position = chunk.global_position_from_chunk_position(pixel.pos, chunk_position)
		return global_position

	func _init(pixel_ : Pixel, movement_ : Vector2i, start_position_id_, target_position_id_ : int, sub_chunk_owner_ : SubChunk):
		pixel = pixel_
		movement = movement_
		target_position_id = target_position_id_
		start_position_id = start_position_id_
		sub_chunk_owner = sub_chunk_owner_

	static func create_and_update(pixel_ : Pixel, sub_chunk_owner_ : SubChunk):
		var move := pixel_.update_velocity()

		var start_id = sub_chunk_owner_.get_position_id(pixel_.pos)
		var end_id = sub_chunk_owner_.get_position_id(pixel_.pos + move)

		return SimPixel.new(pixel_, move, start_id, end_id, sub_chunk_owner_)

class Pixel:
	var shape : RectangleShape2D = RandomUtil.make_rectangle_shape(Vector2i(PIXEL_SIZE, PIXEL_SIZE))

	
	var pos : Vector2
	var velocity : Vector2
	var color : Color
	var size : Vector2i
	
	## Apply gravity to velocity and return it in pixels
	func update_velocity() -> Vector2:
		velocity.y += GRAVITY * TIME_STEP_INTERVAL
		return velocity


	## Update velocity, apply velocity and return movement in pixels
	func update():
		update_velocity()
		pos += velocity
		return velocity

	func lone_update(pixel_sim):
		update_velocity()
		pos.x += velocity.x

		for i in range(velocity.y):
			if true in ArrayUtil.iterate(pixel_sim.collision_bodies, func (pix, _i) : pix.pixel_collides(self)):
				velocity = Vector2i.ZERO
				pos.y -= 1
				break
			else:
				pos.y += 1

			pos.y += 1

		return velocity
		
	func _init(pos_ : Vector2, color_ : Color, size_ : Vector2):
		pos = pos_
		color = color_
		size = size_
		velocity = Vector2.ZERO
		
	static func random_pixel():
		return Pixel.new(Vector2i(0, -10), Color.hex(randi_range(0, 256 ** 3)), Vector2i(5, 5))

func _draw():
	for pixel in pixels:
		draw_rect(Rect2(pixel.pos, pixel.size), pixel.color)
	
func _ready():
	Signals.collision_body.connect(func (col_shape : Shape2D, col_transform : Transform2D):
		var collision_body = Body.new(col_shape, col_transform)
		PIXEL_SIM.collision_bodies.append(collision_body)
	)
	
func _process(delta):

	time_passed += delta
	
	var old_steps = steps
	
	while time_passed >= TIME_STEP_INTERVAL:
		time_passed -= TIME_STEP_INTERVAL
		steps += 1
		#PIXEL_SIM.update()
		for pixel in pixels:
			pixel.lone_update(PIXEL_SIM)
	
		if steps % 10 == 0:
			pixels.append(Pixel.random_pixel())
			#PIXEL_SIM.add_pixel(Pixel.random_pixel())
		
	if old_steps != steps:
		queue_redraw()
