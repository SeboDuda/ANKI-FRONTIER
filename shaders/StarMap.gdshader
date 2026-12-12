shader_type canvas_item;

uniform vec4 bg_color : source_color = vec4(0.0, 0.0, 0.0, 1.0);
uniform vec4 star_color : source_color = vec4(1.0, 1.0, 1.0, 1.0);
uniform float grid_size = 32.0; // smaller number = more stars, bigger number = fewer stars
uniform float star_density = 0.34;   // 0.0 to 1.0 chance of a star per cell
uniform float twinkle_speed = 1.0;   // set to 0.0 to stop twinkle
uniform vec2 camera_offset = vec2(0.0);

// pseudo random hash
float hash(vec2 p) {
	p = fract(p * vec2(123.34, 456.21));
	p += dot(p, p + 45.32);
	return fract(p.x * p.y);
}

void fragment() {
	// Called for every pixel the material is visible on.
	// snap to pixel grid, sharp stars
	vec2 pixel_pos = floor(FRAGCOORD.xy + camera_offset);
	vec2 cell = floor(pixel_pos	/ grid_size);
	vec2 local_pos = mod(pixel_pos, grid_size);
	
	float r = hash(cell);
	vec3 col = bg_color.rgb;
	
	if (r < star_density) {
		vec2 star_pos = floor(vec2(hash(cell +1.3), hash(cell + 7.9)) * grid_size);
		if (local_pos == star_pos){
			float twinkle = 0.65 + 0.35 * sin(TIME * twinkle_speed + r * 62.8);
			col = mix(bg_color.rgb, star_color.rgb, twinkle);
		}
	}
	COLOR = vec4(col, 1.0);
}