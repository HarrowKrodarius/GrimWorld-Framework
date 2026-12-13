#version 450

#include "MaskGate.glsl"

layout(location = 0) in vec4 vColor;
layout(location = 1) in vec2 vUv;

layout(location = 0) out vec4 outColor;

layout(set = 2, binding = 0) uniform MaterialUniforms
{
    vec4 _Color;      // @color @default = vec4(1.0, 0.0, 0.0, 1.0)
    vec4 _MainTex_ST; // @default = vec4(0.0, 0.0, 1.0, 1.0)
    vec4 _ColorTwo;   // @color @default = vec4(0.0, 1.0, 0.0, 1.0)
    vec4 _ColorThree; // @color @default = vec4(0.0, 0.0, 1.0, 1.0)
} uMaterial;

layout(set = 2, binding = 1) uniform sampler2D _MainTex;
layout(set = 2, binding = 2) uniform sampler2D _MaskTex; // @default = black

void main()
{
    vec2 uv = vUv * uMaterial._MainTex_ST.zw
                   + uMaterial._MainTex_ST.xy;

    vec4 mainColor = texture(_MainTex, uv);
    vec4 maskColor = texture(_MaskTex, uv);

    maskColor.rgb *= MaskGate(maskColor);

    float r = maskColor.r;
    float g = maskColor.g;
    float b = maskColor.b;
    float a = 1.0 - r - g - b;

    vec4 col = mainColor * (
        uMaterial._Color * r +
        uMaterial._ColorTwo * g +
        uMaterial._ColorThree * b +
        vec4(a)
    );

    if (col.a < 0.5)
        discard;

    outColor = col;
}
