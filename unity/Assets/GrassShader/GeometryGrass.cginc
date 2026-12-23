// The blades (geometry program) and everything both passes of GeometryGrass.shader share. DEPTH_ONLY: just positions.

#include "UnityCG.cginc"
#include "CustomTessellation.cginc"

#define BLADE_SEGMENTS 3

sampler2D _GroundTexture;
float4 _GroundTexture_ST;
sampler2D _GroundLightmap;
float4 _GroundLightmapST;
float _LightmapRange;
sampler2D _Space;               // free height above the ground, seen from above (Mod/Space.cs)
float4 _SpaceRect;
float _BladeHeight, _BladeHeightRandom, _BladeForward, _BladeCurve;
float4 _WindDirection;
float _WindStrength;
float _Bright, _Foot, _Patches, _Dry;
// grass in snow (all off by default): blade colour in place of the ground's (alpha: how much), frost on the blades (how
// much, and its colour: alpha 0 is the ground's), height (clumps and density: CustomTessellation.cginc)
float4 _Tint, _FrostColor;
float _Frost, _HeightShare;
float _Weigh;                   // snow on the blades: 0 upright, 1 curled over flat with the tips hanging down

struct geometryOutput
{
    float4 pos : SV_POSITION;
    #ifndef DEPTH_ONLY
        // as little as possible: the blades' cost is mostly the size of what the geometry program puts out
        float3 color : TEXCOORD0;    // ground colour x blade tone (x light without shadows)
        UNITY_FOG_COORDS(1)
        #ifdef SHADOWS_SCREEN
            float3 light : TEXCOORD2;    // the ground's lightmap
            float4 screen : TEXCOORD3;   // for the sun's screen-space shadows
        #endif
    #else
        noperspective float2 inside : TEXCOORD0;    // how far inside the blade's two edges, 0 on them
    #endif
};

// Whole-number hash (pcg3d): the same blade in every pass and frame, where sin() of a large coordinate would change
// completely with the last bit.
uint3 pcg3d(uint3 v)
{
    v = v * 1664525u + 1013904223u;
    v.x += v.y * v.z; v.y += v.z * v.x; v.z += v.x * v.y;
    v ^= v >> 16u;
    v.x += v.y * v.z; v.y += v.z * v.x; v.z += v.x * v.y;
    return v;
}
float3 To01(uint3 h) { return (h >> 8) / 16777216.0; }

void Emit(inout TriangleStream<geometryOutput> stream, float3 world, float2 inside, float t, float3 color, float3 light)
{
    geometryOutput o;
    o.pos = UnityWorldToClipPos(world);
    #ifndef DEPTH_ONLY
        o.color = color * lerp(_Foot, 1.0, sqrt(t));
        #ifdef SHADOWS_SCREEN
            o.light = light;
            o.screen = ComputeScreenPos(o.pos);
        #else
            o.color *= light;
        #endif
        UNITY_TRANSFER_FOG(o, o.pos);
    #else
        o.inside = inside;
    #endif
    stream.Append(o);
}

/// A point t of the way up a blade of this length bent into an arc whose tip points `bend` radians from upright.
float3 Arc(float t, float length, float bend, float3 forward)
{
    if (bend < 0.01) return float3(0, length * t, 0);
    float a = bend * t;
    return float3(0, length * sin(a) / bend, 0) + forward * (length * (1 - cos(a)) / bend);
}

[maxvertexcount(BLADE_SEGMENTS * 2 + 1)]
void geo(triangle vertexOutput IN[3], inout TriangleStream<geometryOutput> stream)
{
    float3 centre = (IN[0].world + IN[1].world + IN[2].world) / 3;
    uint3 h = pcg3d((uint3)(int3)round(centre * 200));
    float3 r1 = To01(h);
    if (r1.x > IN[0].keep) return;
    h = pcg3d(h); float3 r2 = To01(h);
    h = pcg3d(h); float3 r3 = To01(h);

    // a random point of the triangle
    float2 b = r1.yz;
    if (b.x + b.y > 1) b = 1 - b;
    #define AT(field) (IN[0].field + (IN[1].field - IN[0].field) * b.x + (IN[2].field - IN[0].field) * b.y)
    float3 root = AT(world);
    float2 uv = AT(uv);

    float grass = GrassAt(uv, 0) * Clump(root);
    float away = distance(root, _WorldSpaceCameraPos);
    float left = 1 - smoothstep(0.35, 1, away / _DrawDistance);     // thinner from a third of the way
    float grow = saturate((left - r2.x * 0.9) / 0.1);               // each blade shrinks away at its own distance
    if (r2.y * IN[0].clump > grass || grow <= 0) return;      // the patch was cut for its most clump

    float4 broad = tex2Dlod(_WindDistortionMap, float4(root.xz / 23, 0, 0));     // patches some metres across
    float height = _BladeHeight * (1 + (r2.z * 2 - 1) * _BladeHeightRandom) * lerp(0.45, 1, grass) * lerp(0.8, 1.2, broad.y) * grow * _HeightShare;
    // nothing grows through a stone lying on the ground. Twice the blade's height: one that starts inside a stone can
    // lean out of its side
    if (tex2Dlod(_Space, float4((root.xz - _SpaceRect.xy) * _SpaceRect.zw, 0, 0)).r < height * 2 + 0.1) return;
    // at least about a pixel wide, or distant blades flicker
    float width = max(_BladeWidth * lerp(0.7, 1.3, r3.x), away * 1.1 / (_ScreenParams.y * unity_CameraProjection._m11)) * lerp(0.6, 1, grass);

    float turn = r3.y * UNITY_TWO_PI;
    float3 side = float3(cos(turn), 0, sin(turn));
    float3 lean = float3(-side.z, 0, side.x) * _BladeForward * height * r3.z;

    // gusts: the noise drifts along the wind; blades bend with it and shiver a little
    float2 gustUv = (root.xz - _WindDirection.xy * _WindDirection.z * _Time.y) / _WindDirection.w;
    float gust = tex2Dlod(_WindDistortionMap, float4(gustUv, 0, 0)).x;
    float shiver = sin(_Time.y * lerp(3, 6, r3.x) + r3.z * UNITY_TWO_PI) * 0.12;
    lean.xz += _WindDirection.xy * (gust * gust * 1.6 + shiver * gust) * _WindStrength * height;
    // weighed down by snow: the blade curls over in an arc (the same length), each a little differently; stiff, so the
    // wind and the usual lean move it less
    float bend = _Weigh * lerp(0.55, 1, r3.z) * 2.6;                                // tip angle from upright, up to 150 degrees
    float3 forward = float3(-side.z, 0, side.x);
    lean *= 1 - 0.75 * _Weigh;
    lean *= min(1, 0.95 * height / max(length(lean), 1e-4));                        // it can't reach past its own length
    float drop = min(dot(lean, lean) / max(2 * height, 1e-3), 0.6 * height);        // bending keeps its length, about

    float3 color = 0, light = 0, ground = 0;
    #ifndef DEPTH_ONLY
        // the ground's own colour here, blurred to about a blade's surroundings
        color = tex2Dlod(_GroundTexture, float4(uv * _GroundTexture_ST.xy + _GroundTexture_ST.zw, 0, 4)).rgb;
        ground = lerp(color, _FrostColor.rgb, _FrostColor.a);
        color = lerp(color, _Tint.rgb, _Tint.a);
        float tone = lerp(0.85, 1.15, r1.x / max(IN[0].keep, 1e-3)) * (1 + (broad.x * 2 - 1) * _Patches);
        float dry = saturate(_Dry * (0.4 + 2.4 * smoothstep(0.5, 0.75, broad.y)));
        float3 straw = dot(color, float3(0.3, 0.6, 0.1)) * float3(1.75, 1.45, 0.75);
        color = lerp(color, straw, r3.z < dry ? 0.8 : 0) * tone * _Bright;
        float4 baked = tex2Dlod(_GroundLightmap, float4(AT(uv1) * _GroundLightmapST.xy + _GroundLightmapST.zw, 0, 0));
        light = _LightmapRange > 0 ? baked.rgb * baked.a * _LightmapRange : baked.rgb;
    #endif

    // frost: thicker towards the tip, more on some blades than others; the green shows through lower down
    float frost = _Frost * lerp(0.75, 1, r2.z);

    // fewer vertices further off
    int segments = away < _DrawDistance * 0.25 ? BLADE_SEGMENTS : away < _DrawDistance * 0.6 ? 2 : 1;
    for (int i = 0; i < segments; i++)
    {
        float t = i / (float)segments;
        float3 at = root + Arc(t, height, bend, forward) + lean * pow(t, _BladeCurve) - float3(0, drop * t * t, 0);
        float wide = width * (1 - t * t);
        float3 c = lerp(color, ground, frost * lerp(0.4, 1, smoothstep(0, 0.8, t)));
        Emit(stream, at - side * wide * 0.5, float2(0, wide), t, c, light);
        Emit(stream, at + side * wide * 0.5, float2(wide, 0), t, c, light);
    }
    Emit(stream, root + Arc(1, height, bend, forward) + lean - float3(0, drop, 0), 0, 1, lerp(color, ground, frost), light);
}
