// Tessellation programs for GeometryGrass.shader, from https://github.com/Velorexe/unity-geometry-grass-shader (public
// domain), itself after https://catlikecoding.com/unity/tutorials/advanced-rendering/tessellation/
//
// Changed from the original: it cut every triangle by the same factor, so big triangles got sparse grass. Here each patch
// gets the factor that gives _Density blades per square metre for its own area, and patches that can't show any
// (paths, cliffs, too far, off screen) are dropped before they cost anything.

sampler2D _GrassMask;           // the game's _BlendMap: red = path, dark = grass
float4 _MaskRamp;               // grass (1 - red) from x (none) to y (full)
float _Density;                 // blades per square metre
float _DrawDistance;
float _MinUp;                   // steeper ground (its normal's y under this) grows nothing
float _Reach;                   // how far from its root a blade can get (m)
float _BladeWidth;
float _DepthPixels;             // blades thinner than this many pixels are left out of the depth texture
float _DensityShare;            // of _Density (grass in snow: fewer)
float _Clumps;                  // grass in snow: where the coarse noise is under this, the ground is bare; 0: no clumps
float _ClumpFine;              // inside a clump, bare where the fine noise is under this (soft edge 0.2 wide)
float _ClumpMargin;             // how much the coarse noise can rise inside a patch past its corners, edges and middle
sampler2D _WindDistortionMap;

// Grass in snow grows in clumps: a coarse noise (one repeat is 30 m, detail down to 1 m) says where, a fine one (2.3 m,
// down to 7 cm) breaks that into tufts. Patches are dropped by the coarse one alone, before they're cut into blades.
float Coarse(float3 world) { return tex2Dlod(_WindDistortionMap, float4(world.xz / 30 + 0.67, 0, 0)).y; }
float Region(float coarse) { return saturate((coarse - _Clumps) / 0.15); }

/// 1 inside a clump, 0 on the bare ground between.
float Clump(float3 world)
{
	if (_Clumps <= 0) return 1;
	float fine = tex2Dlod(_WindDistortionMap, float4(world.xz / 2.3 + 0.31, 0, 0)).x;
	return Region(Coarse(world)) * saturate((fine - _ClumpFine) / 0.2);
}

/// How far away this pass draws blades.
float Farthest()
{
	#ifdef DEPTH_ONLY
		return min(_DrawDistance, _BladeWidth * _ScreenParams.y * unity_CameraProjection._m11 / (2 * max(_DepthPixels, 1e-3)));
	#else
		return _DrawDistance;
	#endif
}

struct vertexInput
{
	float4 vertex : POSITION;
	float3 normal : NORMAL;
	float2 uv : TEXCOORD0;
	float2 uv1 : TEXCOORD1;     // the lightmap's
};

struct controlPoint
{
	float3 world : INTERNALTESSPOS;
	float3 normal : NORMAL;
	float2 uv : TEXCOORD0;
	float2 uv1 : TEXCOORD1;
};

struct vertexOutput
{
	float3 world : TEXCOORD2;
	float3 normal : NORMAL;
	float2 uv : TEXCOORD0;
	float2 uv1 : TEXCOORD1;
	float keep : TEXCOORD3;     // share of the triangles that get a blade (the factor is a whole number, density isn't)
	float clump : TEXCOORD4;    // the patch's most clump: it was cut that much, blades are kept by Clump() / this
};

struct TessellationFactors
{
	float edge[3] : SV_TessFactor;
	float inside : SV_InsideTessFactor;
	float keep : TEXCOORD3;
	float clump : TEXCOORD4;
};

/// How much grass at this uv, 0 to 1.
float GrassAt(float2 uv, float mip)
{
	return smoothstep(_MaskRamp.x, _MaskRamp.y, 1 - tex2Dlod(_GrassMask, float4(uv, 0, mip)).r);
}

controlPoint vert(vertexInput v)
{
	controlPoint o;
	o.world = mul(unity_ObjectToWorld, float4(v.vertex.xyz, 1)).xyz;
	o.normal = UnityObjectToWorldNormal(v.normal);
	o.uv = v.uv;
	o.uv1 = v.uv1;
	return o;
}

bool OffScreen(float3 a, float3 b, float3 c)
{
	for (int i = 0; i < 4; i++)     // left, right, bottom, top
	{
		float4 p = unity_CameraWorldClipPlanes[i];
		if (dot(p, float4(a, 1)) < -_Reach && dot(p, float4(b, 1)) < -_Reach && dot(p, float4(c, 1)) < -_Reach) return true;
	}
	return false;
}

TessellationFactors patchConstantFunction(InputPatch<controlPoint, 3> p)
{
	TessellationFactors f;
	float3 across = cross(p[1].world - p[0].world, p[2].world - p[0].world);
	float area = 0.5 * length(across);
	float3 mid = (p[0].world + p[1].world + p[2].world) / 3;
	float2 uv = (p[0].uv + p[1].uv + p[2].uv) / 3;
	float size = max(distance(mid, p[0].world), max(distance(mid, p[1].world), distance(mid, p[2].world)));

	// corners, edges and middle, on a slightly blurred mask, so a narrow strip of grass isn't missed
	float grass = GrassAt(uv, 1);
	for (uint i = 0; i < 3; i++)
		grass = max(grass, max(GrassAt(p[i].uv, 1), GrassAt((p[i].uv + p[(i + 1) % 3].uv) / 2, 1)));

	float clump = 1;
	if (_Clumps > 0)
	{
		float coarse = Coarse(mid);
		for (uint j = 0; j < 3; j++)
			coarse = max(coarse, max(Coarse(p[j].world), Coarse((p[j].world + p[(j + 1) % 3].world) / 2)));
		clump = Region(coarse + _ClumpMargin);
	}
	float n = 0;
	f.keep = 0;
	f.clump = clump;
	if (grass > 0.01 && clump > 0 && area > 1e-4 && p[0].normal.y + p[1].normal.y + p[2].normal.y > 3 * _MinUp
		&& distance(mid, _WorldSpaceCameraPos) - size < Farthest() && !OffScreen(p[0].world, p[1].world, p[2].world))
	{
		// a triangle cut by a whole factor n into floor(1.5 n^2) triangles, one blade each
		float blades = _Density * _DensityShare * clump * area;
		n = clamp(ceil(sqrt(blades / 1.5)), 1, 64);
		f.keep = blades / floor(1.5 * n * n);
	}
	f.edge[0] = f.edge[1] = f.edge[2] = f.inside = n;
	return f;
}

[UNITY_domain("tri")]
[UNITY_outputcontrolpoints(3)]
[UNITY_outputtopology("triangle_cw")]
[UNITY_partitioning("integer")]
[UNITY_patchconstantfunc("patchConstantFunction")]
controlPoint hull(InputPatch<controlPoint, 3> p, uint id : SV_OutputControlPointID)
{
	return p[id];
}

[UNITY_domain("tri")]
vertexOutput domain(TessellationFactors f, OutputPatch<controlPoint, 3> p, float3 b : SV_DomainLocation)
{
	vertexOutput o;
	#define MIX(field) o.field = p[0].field * b.x + p[1].field * b.y + p[2].field * b.z;
	MIX(world)
	MIX(normal)
	MIX(uv)
	MIX(uv1)
	o.keep = f.keep;
	o.clump = f.clump;
	return o;
}
