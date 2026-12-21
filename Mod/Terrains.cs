using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

namespace SoDMods.GrassShader;

/// <summary>
/// Grass on a Unity terrain (the farms', Vanaheim's, Tradewind's, ...): blades wherever a grass layer is painted, in place
/// of the terrain's own grass billboards, which are turned off while it has blades.
/// </summary>
public static partial class Grass
{
    private const int TerrainSteps = 512;   // the most squares a side of a terrain's shape is made of

    /// <summary>A field for each of <paramref name="t"/>'s layers that is a grass of <see cref="GrassTextures"/> (Vanaheim's has two),
    /// if it's lightmapped. The billboards (where they stand) go with the first.</summary>
    private static List<Field> GrowTerrain(Terrain t)
    {
        var made = new List<Field>();
        TerrainData d = t.terrainData;
        if (d == null || t.lightmapIndex < 0 || t.lightmapIndex >= LightmapSettings.lightmaps.Length) return made;
        TerrainLayer[] layers = d.terrainLayers;
        var paints = new List<(int Layer, byte[] Pixels)>();
        float[,,] weights = null;
        for (int grass = 0; grass < layers.Length; grass++)
        {
            TerrainLayer layer = layers[grass];
            if (layer == null || layer.diffuseTexture == null || !GrassTextures.Contains(layer.diffuseTexture.name)) continue;
            weights ??= d.GetAlphamaps(0, 0, d.alphamapWidth, d.alphamapHeight);
            paints.Add((grass, Paint(d, weights, grass, paints.Count == 0)));
        }
        if (paints.Count == 0) return made;
        // the game is 32-bit, and a whole terrain is a lot of mesh (New Berk's crashed it): only where there's grass
        Mesh shape = Heights(d, paints.Select(p => p.Pixels).ToList());
        if (shape == null) return made;
        float details = t.detailObjectDensity;
        foreach (var (grass, pixels) in paints) made.Add(GrowTerrain(t, grass, shape, pixels, details));
        return made;
    }

    private static Field GrowTerrain(Terrain t, int grass, Mesh shape, byte[] pixels, float details)
    {
        TerrainData d = t.terrainData;
        TerrainLayer layer = d.terrainLayers[grass];

        var m = new Material(shader) { name = "GrassShader " + t.name, hideFlags = HideFlags.DontSave };
        Vector3 size = d.size;
        m.SetTexture("_GroundTexture", layer.diffuseTexture);
        m.SetTextureScale("_GroundTexture", new Vector2(size.x / layer.tileSize.x, size.z / layer.tileSize.y));
        m.SetTextureOffset("_GroundTexture", new Vector2(layer.tileOffset.x / layer.tileSize.x, layer.tileOffset.y / layer.tileSize.y));
        var mask = new Texture2D(d.alphamapWidth, d.alphamapHeight, TextureFormat.R8, false, true)
        {
            name = "GrassShader terrain paint", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave,
        };
        mask.SetPixelData(pixels, 0);
        mask.Apply(false, true);
        m.SetTexture("_GrassMask", mask);
        Vector4 ramp = m.GetVector("_MaskRamp");   // red is grass here
        m.SetVector("_MaskRamp", new Vector4(1 - ramp.x, 1 - ramp.y));
        Lit(m, t.lightmapIndex, t.lightmapScaleOffset);
        if (Looks.TryGetValue(layer.diffuseTexture.name, out var look))
        {
            m.SetFloat("_Bright", look.Bright);
            m.SetFloat("_Dry", look.Dry);
            m.SetFloat("_Patches", look.Patches);
        }

        Matrix4x4 toWorld = Matrix4x4.Translate(t.GetPosition());
        var f = new Field
        {
            Terrain = t, Image = "_MainTex", Shape = shape, Material = m, OwnMask = mask, ToWorld = toWorld,
            Bounds = new Bounds(t.GetPosition() + d.bounds.center, d.bounds.size),
        };
        f.Patches = new Patches(shape, 0, toWorld, m.GetFloat("_MinUp")) { Open = at => Uncovered(t, at) };
        f.Tufts = f.Patches.Cubes.Keys.Select(c => new Tuft { Cube = c, Bounds = Patches.Around(c) }).ToArray();
        f.DetailsBefore = details;
        t.detailObjectDensity = 0;
        Apply(f);
        return f;
    }

    /// <summary>
    /// Whether the terrain is what's seen from above at <paramref name="at"/>. Islands like Tradewind's are mostly models
    /// laid over a terrain; the terrain under them is baked black (nothing sees it) and must stay bare.
    /// </summary>
    private static bool Uncovered(Terrain t, Vector3 at)
    {
        var collider = t.GetComponent<Collider>();   // its TerrainCollider
        if (collider == null) return true;
        return Physics.Raycast(at + Vector3.up * 300, Vector3.down, out RaycastHit hit, 302, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
            && hit.collider == collider;
    }

    /// <summary>Where layer <paramref name="index"/> is painted, and where the terrain's grass billboards stand (a metre
    /// or so around each): the mask's pixels (red), a byte each.</summary>
    private static byte[] Paint(TerrainData d, float[,,] weights, int index, bool billboards)
    {
        int w = d.alphamapWidth, h = d.alphamapHeight;
        var pixels = new byte[w * h];
        for (int z = 0; z < h; z++)
            for (int x = 0; x < w; x++)
                pixels[z * w + x] = (byte)Mathf.Clamp(Mathf.RoundToInt(weights[z, x, index] * 255), 0, 255);
        int dw = d.detailWidth, dh = d.detailHeight;
        int around = Mathf.Max(1, Mathf.RoundToInt(w / d.size.x * 0.6f));   // texels
        for (int layer = 0; billboards && layer < d.detailPrototypes.Length; layer++)
        {
            if (d.detailPrototypes[layer].renderMode == DetailRenderMode.VertexLit) continue;   // meshes, not grass
            int[,] count = d.GetDetailLayer(0, 0, dw, dh, layer);   // [z, x]
            for (int z = 0; z < dh; z++)
                for (int x = 0; x < dw; x++)
                {
                    if (count[z, x] == 0) continue;
                    int cx = x * w / dw, cz = z * h / dh;
                    for (int j = Mathf.Max(0, cz - around); j <= Mathf.Min(h - 1, cz + around); j++)
                        for (int i = Mathf.Max(0, cx - around); i <= Mathf.Min(w - 1, cx + around); i++)
                            pixels[j * w + i] = 255;
                }
        }
        return pixels;
    }

    /// <summary>The terrain's shape as a mesh (in its own space), UVs 0 to 1 over it for the paint and the lightmap; only
    /// the squares where one of <paramref name="paints"/> has grass (null if there are none).</summary>
    private static Mesh Heights(TerrainData d, List<byte[]> paints)
    {
        int res = d.heightmapResolution, step = Mathf.Max(1, Mathf.CeilToInt((res - 1) / (float)TerrainSteps));
        int n = (res - 1) / step + 1;
        int w = d.alphamapWidth, h = d.alphamapHeight;
        bool Grassy(float u, float v)
        {
            int x = Mathf.Clamp((int)(u * w), 0, w - 1), z = Mathf.Clamp((int)(v * h), 0, h - 1);
            foreach (byte[] p in paints)
                if (p[z * w + x] > 20) return true;
            return false;
        }
        float[,] heights = d.GetHeights(0, 0, res, res);   // [z, x]
        Vector3 size = d.size;
        var index = new int[n * n];
        for (int i = 0; i < index.Length; i++) index[i] = -1;
        var positions = new List<Vector3>();
        var normals = new List<Vector3>();
        var uv = new List<Vector2>();
        var triangles = new List<int>();
        int Corner(int x, int z)
        {
            int i = z * n + x;
            if (index[i] >= 0) return index[i];
            float u = x / (float)(n - 1), v = z / (float)(n - 1);
            positions.Add(new Vector3(u * size.x, heights[Mathf.Min(z * step, res - 1), Mathf.Min(x * step, res - 1)] * size.y, v * size.z));
            normals.Add(d.GetInterpolatedNormal(u, v));
            uv.Add(new Vector2(u, v));
            return index[i] = positions.Count - 1;
        }
        float cell = 1f / (n - 1);
        for (int z = 0; z < n - 1; z++)
            for (int x = 0; x < n - 1; x++)
            {
                float u = x * cell, v = z * cell;
                if (!Grassy(u, v) && !Grassy(u + cell, v) && !Grassy(u, v + cell) && !Grassy(u + cell, v + cell) && !Grassy(u + cell / 2, v + cell / 2)) continue;
                int a = Corner(x, z), b = Corner(x + 1, z), c = Corner(x, z + 1), e = Corner(x + 1, z + 1);
                triangles.Add(a); triangles.Add(c); triangles.Add(b);
                triangles.Add(b); triangles.Add(c); triangles.Add(e);
            }
        if (triangles.Count == 0) return null;
        var mesh = new Mesh { name = "GrassShader terrain", indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.DontSave };
        mesh.SetVertices(positions);
        mesh.SetNormals(normals);
        mesh.SetUVs(0, uv);
        mesh.SetUVs(1, uv);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateBounds();
        return mesh;
    }
}
