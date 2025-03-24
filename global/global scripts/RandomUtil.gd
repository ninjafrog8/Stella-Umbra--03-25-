extends Object
class_name RandomUtil


static func make_rectangle_shape(size : Vector2) -> RectangleShape2D:
    var r := RectangleShape2D.new()

    r.size = size
    return r