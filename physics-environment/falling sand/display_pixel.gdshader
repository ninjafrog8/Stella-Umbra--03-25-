shader_type canvas_item;

uniform vec4 pixel_colors[16];

const vec4 TRANSPARENT = vec4(0, 0, 0, 0);

void vertex() {
	
}

void fragment() {
	vec4 data = texture(TEXTURE, UV);

	if (data == TRANSPARENT) {
		COLOR = TRANSPARENT;
	}
	
	else {
		vec4 pixel_color = pixel_colors[int(data.a * 255.0)];
		
		COLOR = pixel_color;
	}
}

//void light() {
//	// Called for every pixel for every light affecting the CanvasItem.
//	// Uncomment to replace the default light processing function with this one.
//}
