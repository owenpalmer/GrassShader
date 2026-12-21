// Draws a map, seen from straight above, of how much free height there is over the ground (metres): stones, stairs and
// house floors lying on it leave none. Mod/Space.cs draws the ground, then what stands on it; the grass shader leaves
// out blades without enough space above their root.
Shader "GrassShader/Space Above"
{
    Properties { _MainTex ("Blit's source (it only sets a declared one)", 2D) = "white" {} }

    CGINCLUDE
    #include "UnityCG.cginc"
    float4 _Rect;       // world x and z of the map's corner, 1 / its size in metres
    float _BaseY;

    struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float y : TEXCOORD1; };

    v2f vert(float4 vertex : POSITION)
    {
        v2f o;
        float3 world = mul(unity_ObjectToWorld, float4(vertex.xyz, 1)).xyz;
        o.uv = (world.xz - _Rect.xy) * _Rect.zw;
        o.y = world.y - _BaseY;
        o.pos = float4(o.uv * 2 - 1, 0.5, 1);
        #if UNITY_UV_STARTS_AT_TOP
            o.pos.y = -o.pos.y;
        #endif
        return o;
    }
    ENDCG

    SubShader
    {
        Cull Off ZWrite Off ZTest Always

        Pass    // 0: the ground's height
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            float4 frag(v2f i) : SV_Target { return i.y; }
            ENDCG
        }

        Pass    // 1: the lowest surface over the ground (what's under the ground doesn't count)
        {
            Blend One One
            BlendOp Min

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            sampler2D _GroundHeight;
            float4 frag(v2f i) : SV_Target
            {
                float space = i.y - tex2Dlod(_GroundHeight, float4(i.uv, 0, 0)).r;
                clip(space);
                return space;
            }
            ENDCG
        }

        Pass    // 2: everything a texel bigger, so no blade stands right on a stone's rim
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float4 frag(v2f_img i) : SV_Target
            {
                float space = 1000;
                for (int x = -1; x <= 1; x++)
                    for (int y = -1; y <= 1; y++)
                        space = min(space, tex2Dlod(_MainTex, float4(i.uv + float2(x, y) * _MainTex_TexelSize.xy, 0, 0)).r);
                return space;
            }
            ENDCG
        }
    }
}
