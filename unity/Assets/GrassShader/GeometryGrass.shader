// Grass blades grown on the game's own ground, one per small triangle of the tessellated ground mesh.
// From https://github.com/Velorexe/unity-geometry-grass-shader (public domain), changed for School of Dragons:
// - the mask is the game's _BlendMap (inverted: red = path) and thins and shortens the grass towards the paths;
// - blades stand at a random point of their triangle, not at its corner (which drew rows), and get wider and fewer
//   with distance instead of ending at a line;
// - light: the sun is baked into the ground's lightmap (Subtractive mixed lighting), so a blade takes the ground's
//   colour and lightmap at its foot, and only moving things' shadows are taken off that, as the game's ground does;
// - fog; no additive lights pass and no trampling.
Shader "GrassShader/Geometry Grass"
{
    Properties
    {
        [Header(Set by the mod from the ground renderer)]
        _GroundTexture ("Ground Texture", 2D) = "white" {}
        _GrassMask ("Grass Mask (red = path)", 2D) = "black" {}
        _GroundLightmap ("Ground Lightmap", 2D) = "white" {}
        _GroundLightmapST ("Lightmap scale, offset", Vector) = (1, 1, 0, 0)
        _LightmapRange ("Lightmap RGBM range (0: plain)", Float) = 5
        _MaskRamp ("Grass from, full at", Vector) = (0.25, 0.85, 0, 0)
        _Space ("Free height above the ground (m)", 2D) = "white" {}
        _SpaceRect ("Its corner (xz), 1 / size", Vector) = (0, 0, 0, 0)
        _MinUp ("Steepest ground (normal y)", Range(0, 1)) = 0.6

        [Header(Blades)]
        _Density ("Blades per square metre", Float) = 10
        _DrawDistance ("Draw distance", Float) = 30
        _DepthPixels ("In the depth texture from (pixels wide)", Float) = 1.5
        _BladeHeight ("Blade Height", Float) = 0.25
        _BladeHeightRandom ("Blade Height Random (share)", Range(0, 1)) = 0.45
        _BladeWidth ("Blade Width", Float) = 0.022
        _BladeForward ("Blade Forward Amount (share of height)", Float) = 0.45
        _BladeCurve ("Blade Curvature Amount", Range(1, 4)) = 2
        _Reach ("Farthest a blade gets from its root", Float) = 0.6

        [Header(Wind)]
        _WindDistortionMap ("Wind Distortion Map", 2D) = "grey" {}
        _WindDirection ("Direction (xz), speed, size", Vector) = (0.8, 0.6, 1.5, 14)
        _WindStrength ("Wind Strength", Float) = 0.5

        [Header(Look)]
        _Bright ("Brightness", Float) = 1.45
        _Foot ("Brightness at the ground", Range(0, 1)) = 0.5
        _Patches ("Light and dark patches", Range(0, 1)) = 0.3
        _Dry ("Dry tufts", Range(0, 1)) = 0.08
        _Tint ("Blade colour in place of the ground's (alpha: how much)", Color) = (0, 0, 0, 0)
        _Frost ("Frost on the blades", Range(0, 1)) = 0
        _FrostColor ("Frost colour (alpha 0: the ground's)", Color) = (1, 1, 1, 0)
        _Clumps ("Bare ground between clumps (coarse noise under this)", Range(0, 1)) = 0
        _ClumpFine ("Gaps between tufts (fine noise under this)", Float) = 0.35
        _ClumpMargin ("Coarse noise's rise inside a patch", Float) = 0.08
        _HeightShare ("Height (share of the setting)", Float) = 1
        _DensityShare ("Density (share of the setting)", Float) = 1
        _Weigh ("Weighed down by snow (0 upright, 1 flat)", Range(0, 1)) = 0
    }

    SubShader
    {
        // Its own RenderType: passes that redraw the scene with another shader (depth-normals) would draw the bare
        // ground mesh. IgnoreProjector: so would a projector.
        Tags { "RenderType" = "GeometryGrass" "Queue" = "Geometry+100" "IgnoreProjector" = "True" "DisableBatching" = "True" }

        Pass
        {
            Tags { "LightMode" = "ForwardBase" }
            Cull Off

            CGPROGRAM
            #pragma target 4.6
            #pragma vertex vert
            #pragma hull hull
            #pragma domain domain
            #pragma geometry geo
            #pragma fragment frag
            #pragma multi_compile _ SHADOWS_SCREEN
            #pragma multi_compile_fog
            #include "GeometryGrass.cginc"
            #include "UnityLightingCommon.cginc"

            #ifdef SHADOWS_SCREEN
                UNITY_DECLARE_SCREENSPACE_SHADOWMAP(_ShadowMapTexture);
            #endif

            fixed4 frag(geometryOutput i) : SV_Target
            {
                fixed4 col = fixed4(i.color, 1);
                #ifdef SHADOWS_SCREEN
                    float3 light = i.light;
                    // a dragon's shadow: what UnityGlobalIllumination.cginc does to lightmapped ground, normal up
                    float shadow = UNITY_SAMPLE_SCREEN_SHADOW(_ShadowMapTexture, i.screen);
                    float3 dark = max(light - saturate(_WorldSpaceLightPos0.y) * (1 - shadow) * _LightColor0.rgb, unity_ShadowColor.rgb);
                    col.rgb *= min(light, lerp(dark, light, _LightShadowData.x));
                #endif
                UNITY_APPLY_FOG(i.fogCoord, col);
                return col;
            }
            ENDCG
        }

        // Puts the blades in the camera's depth texture, which the water, ambient occlusion and the sun's shadows read.
        // The mod draws the grass with shadow casting off, so this never runs for a shadow map.
        // With MSAA on screen, a pixel at a blade's edge is part blade, part water, but the depth texture has one depth
        // for it. If that's the blade's, the water takes itself for a few centimetres deep there and turns clear, and
        // the sky below the horizon shines through as bright dots. So a blade is only put in where it fills the pixel.
        Pass
        {
            Tags { "LightMode" = "ShadowCaster" }
            Cull Off
            ColorMask 0

            CGPROGRAM
            #pragma target 4.6
            #pragma vertex vert
            #pragma hull hull
            #pragma domain domain
            #pragma geometry geo
            #pragma fragment frag
            #define DEPTH_ONLY
            #include "GeometryGrass.cginc"

            float _GrassSampleReach;    // how far MSAA's samples are from the middle of a pixel, in pixels; 0: no MSAA (set per camera)

            fixed4 frag(geometryOutput i) : SV_Target
            {
                float2 left = i.inside - _GrassSampleReach * fwidth(i.inside);
                if (_GrassSampleReach > 0) clip(min(left.x, left.y));
                return 0;
            }
            ENDCG
        }
    }
}
