using System.Collections.Generic;
using UnityEngine;

namespace SoDMods.GrassShader;

/// <summary>
/// Cuts a ground mesh into even pieces for the tessellator: the game's triangles are anything up to 75 m2, and the
/// graphics card can only cut one so far and drops only whole ones that are out of sight. The pieces are grouped in
/// square chunks, each its own mesh, so what's far away or behind the camera isn't sent at all.
/// </summary>
internal static class Patches
{
    private const float MaxEdge = 2f;    // metres: longest side of a piece
    private const float ChunkSize = 16f;

    private struct Corner
    {
        internal Vector3 Position, Normal;
        internal Vector2 Uv, Uv1;

        internal static Corner Middle(in Corner a, in Corner b) => new()
        {
            Position = (a.Position + b.Position) / 2, Normal = (a.Normal + b.Normal).normalized,
            Uv = (a.Uv + b.Uv) / 2, Uv1 = (a.Uv1 + b.Uv1) / 2,
        };
    }

    private sealed class Chunk
    {
        internal readonly List<Vector3> Positions = new(), Normals = new();
        internal readonly List<Vector2> Uv = new(), Uv1 = new();
    }

    /// <summary>The chunks of one material's part of <paramref name="ground"/> (readable), in its own space; <paramref name="pieces"/>: how many triangles in all.</summary>
    internal static List<Mesh> Cut(Mesh ground, int slot, out int pieces)
    {
        Vector3[] p = ground.vertices, n = ground.normals;
        Vector2[] uv = ground.uv, uv1 = ground.uv2;
        if (uv1.Length != p.Length) uv1 = uv;
        int[] t = ground.GetTriangles(slot);
        var chunks = new Dictionary<Vector2Int, Chunk>();
        var work = new Stack<(Corner, Corner, Corner)>();
        Corner At(int i) => new() { Position = p[i], Normal = n[i], Uv = uv[i], Uv1 = uv1[i] };
        pieces = 0;
        for (int i = 0; i < t.Length; i += 3)
        {
            work.Push((At(t[i]), At(t[i + 1]), At(t[i + 2])));
            while (work.Count > 0)
            {
                var (a, b, c) = work.Pop();
                float ab = (a.Position - b.Position).sqrMagnitude, bc = (b.Position - c.Position).sqrMagnitude,
                    ca = (c.Position - a.Position).sqrMagnitude, longest = Mathf.Max(ab, Mathf.Max(bc, ca));
                if (longest > MaxEdge * MaxEdge)
                {
                    // halve the longest side; both halves keep the winding
                    while (ab < longest) { (a, b, c) = (b, c, a); (ab, bc, ca) = (bc, ca, ab); }
                    Corner m = Corner.Middle(a, b);
                    work.Push((a, m, c));
                    work.Push((m, b, c));
                    continue;
                }
                Vector3 mid = (a.Position + b.Position + c.Position) / 3;
                var key = new Vector2Int(Mathf.FloorToInt(mid.x / ChunkSize), Mathf.FloorToInt(mid.z / ChunkSize));
                if (!chunks.TryGetValue(key, out Chunk chunk)) chunks[key] = chunk = new Chunk();
                foreach (Corner k in new[] { a, b, c })
                {
                    chunk.Positions.Add(k.Position);
                    chunk.Normals.Add(k.Normal);
                    chunk.Uv.Add(k.Uv);
                    chunk.Uv1.Add(k.Uv1);
                }
                pieces++;
            }
        }

        var meshes = new List<Mesh>();
        foreach (var kv in chunks)
        {
            var m = new Mesh { name = $"GrassShader {ground.name} {kv.Key.x},{kv.Key.y}", hideFlags = HideFlags.DontSave };
            m.SetVertices(kv.Value.Positions);
            m.SetNormals(kv.Value.Normals);
            m.SetUVs(0, kv.Value.Uv);
            m.SetUVs(1, kv.Value.Uv1);
            var index = new int[kv.Value.Positions.Count];
            for (int i = 0; i < index.Length; i++) index[i] = i;
            m.SetTriangles(index, 0, true);
            m.UploadMeshData(true);
            meshes.Add(m);
        }
        return meshes;
    }
}
