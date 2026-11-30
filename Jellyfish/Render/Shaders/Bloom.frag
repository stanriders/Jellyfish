#version 460
layout(binding=0) uniform sampler2D scene;   // smaller level being upsampled
layout(binding=1) uniform sampler2D current; // same-size downsample level to combine with

out vec3 FragColor;
in vec2 TexCoords;

uniform float filterRadius; // in texels of the source (smaller) level
uniform int hasCurrent;

void main()
{
    vec2 texelSize = 1.0 / vec2(textureSize(scene, 0));

    // Radius is in source texels, so the footprint scales with each mip level
    float x = (texelSize * filterRadius).x;
    float y = (texelSize * filterRadius).y;

    // Take 9 samples around current texel:
    // a - b - c
    // d - e - f
    // g - h - i
    // === ('e' is the current texel) ===
    vec3 a = texture(scene, vec2(TexCoords.x - x, TexCoords.y + y)).rgb;
    vec3 b = texture(scene, vec2(TexCoords.x,     TexCoords.y + y)).rgb;
    vec3 c = texture(scene, vec2(TexCoords.x + x, TexCoords.y + y)).rgb;

    vec3 d = texture(scene, vec2(TexCoords.x - x, TexCoords.y)).rgb;
    vec3 e = texture(scene, vec2(TexCoords.x,     TexCoords.y)).rgb;
    vec3 f = texture(scene, vec2(TexCoords.x + x, TexCoords.y)).rgb;

    vec3 g = texture(scene, vec2(TexCoords.x - x, TexCoords.y - y)).rgb;
    vec3 h = texture(scene, vec2(TexCoords.x,     TexCoords.y - y)).rgb;
    vec3 i = texture(scene, vec2(TexCoords.x + x, TexCoords.y - y)).rgb;

    // Apply weighted distribution, by using a 3x3 tent filter:
    //  1   | 1 2 1 |
    // -- * | 2 4 2 |
    // 16   | 1 2 1 |
    vec3 upsample = e*4.0;
    upsample += (b+d+f+h)*2.0;
    upsample += (a+c+g+i);
    upsample *= 1.0 / 16.0;

    // Average with the same-size level so the sharp core survives;
    // 0.5 keeps the total energy at 1 across the chain
    if (hasCurrent != 0)
        upsample = mix(texture(current, TexCoords).rgb, upsample, 0.5);

    FragColor = upsample;
}
