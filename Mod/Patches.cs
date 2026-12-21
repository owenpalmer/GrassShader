using System.Collections.Generic;
using UnityEngine;

namespace SoDMods.GrassShader;

/// <summary>
/// Cuts a ground mesh into even pieces for the tessellator: the game's triangles are anything up to 16000 m2 (the islands
/// around Berk), and the graphics card can only cut one so far and drops only whole ones that are out of sight. The pieces
/// are grouped in cubes of the world, each its own mesh. A cube is only cut when it's needed (<see cref="Cut"/>): all of
/// Berk's surroundings would be a million pieces.
/// </summary>
internal sealed class Patches
{
    private const float MaxEdge = 2f;    // metres: longest side of a piece
    private const float CubeSize = 16f;
    private const float Slack = 0.01f;   // for rounding, when asking whether a triangle touches a cube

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

    // Reused for every cube: they're cut while the player moves, and lists made anew each time had the game stop for a
    // garbage collection (70 ms) every few seconds.
    private static readonly List<Vector3> positions = new(), normals = new();
    private static readonly List<Vector2> uv = new(), uv1 = new();
    private static readonly List<int> index = new();
    private static readonly Stack<(Corner, Corner, Corner)> work = new();

    private readonly string name;
    private readonly Corner[] corners;   // in the world
    private readonly int[] triangles;
    private readonly float minUp;

    /// <summary>Whether a piece's middle may have grass (a terrain's: only where nothing covers it); null: everywhere.</summary>
    internal System.Func<Vector3, bool> Open;

    /// <summary>Where no grass grows (in the world's x and z): the farm's grid, when grass on farms is off.</summary>
    internal static readonly List<Rect> Bare = new();

    /// <summary>The cubes with ground in them, and which of its triangles touch each.</summary>
    internal readonly Dictionary<Vector3Int, List<int>> Cubes = new();

    /// <summary>One material's part of <paramref name="ground"/> (readable). Ground steeper than <paramref name="minUp"/> (its normal's y) is left out.</summary>
    internal Patches(Mesh ground, int slot, Matrix4x4 toWorld, float minUp)
    {
        name = ground.name;
        this.minUp = minUp;
        Vector3[] p = ground.vertices, n = ground.normals;
        Vector2[] t = ground.uv, t1 = ground.uv2;
        if (t1.Length != p.Length) t1 = t;
        Matrix4x4 turn = toWorld.inverse.transpose;
        corners = new Corner[p.Length];
        for (int i = 0; i < p.Length; i++)
            corners[i] = new Corner { Position = toWorld.MultiplyPoint3x4(p[i]), Normal = turn.MultiplyVector(n[i]).normalized, Uv = t[i], Uv1 = t1[i] };
        triangles = ground.GetTriangles(slot);
        for (int i = 0; i < triangles.Length; i += 3)
        {
            Corner a = corners[triangles[i]], b = corners[triangles[i + 1]], c = corners[triangles[i + 2]];
            if (a.Normal.y <= 0 && b.Normal.y <= 0 && c.Normal.y <= 0) continue;    // no part of it faces up
            Vector3 across = Vector3.Cross(b.Position - a.Position, c.Position - a.Position).normalized;
            float reach = CubeSize / 2 * (Mathf.Abs(across.x) + Mathf.Abs(across.y) + Mathf.Abs(across.z)) + Slack;
            Vector3Int from = Cube(Min(a, b, c) - Vector3.one * Slack), to = Cube(Max(a, b, c) + Vector3.one * Slack);
            for (int x = from.x; x <= to.x; x++)
                for (int y = from.y; y <= to.y; y++)
                    for (int z = from.z; z <= to.z; z++)
                    {
                        var cube = new Vector3Int(x, y, z);
                        Vector3 centre = (cube + Vector3.one / 2) * CubeSize;
                        if (Mathf.Abs(Vector3.Dot(across, centre - a.Position)) > reach) continue;  // its plane passes the cube by
                        if (!Cubes.TryGetValue(cube, out List<int> inside)) Cubes[cube] = inside = new List<int>();
                        inside.Add(i);
                    }
        }
    }

    /// <summary>A cube's corner, and how far the pieces in it can stick out.</summary>
    internal static Bounds Around(Vector3Int cube) => new((cube + Vector3.one / 2) * CubeSize, Vector3.one * (CubeSize + 2 * MaxEdge));

    /// <summary>The pieces (triangles) with their middle in this cube, as a mesh in world space; null if there are none.</summary>
    internal Mesh Cut(Vector3Int cube)
    {
        positions.Clear();
        normals.Clear();
        uv.Clear();
        uv1.Clear();
        Vector3 low = (Vector3)cube * CubeSize - Vector3.one * Slack, high = low + Vector3.one * (CubeSize + 2 * Slack);
        foreach (int i in Cubes[cube])
        {
            work.Push((corners[triangles[i]], corners[triangles[i + 1]], corners[triangles[i + 2]]));
            while (work.Count > 0)
            {
                var (a, b, c) = work.Pop();
                Vector3 min = Min(a, b, c), max = Max(a, b, c);
                if (min.x > high.x || min.y > high.y || min.z > high.z || max.x < low.x || max.y < low.y || max.z < low.z) continue;
                float ab = (a.Position - b.Position).sqrMagnitude, bc = (b.Position - c.Position).sqrMagnitude,
                    ca = (c.Position - a.Position).sqrMagnitude, longest = Mathf.Max(ab, Mathf.Max(bc, ca));
                if (longest > MaxEdge * MaxEdge)
                {
                    // halve the longest side; both halves keep the winding. Every cube cuts a triangle the same way
                    while (ab < longest) { (a, b, c) = (b, c, a); (ab, bc, ca) = (bc, ca, ab); }
                    Corner m = Corner.Middle(a, b);
                    work.Push((a, m, c));
                    work.Push((m, b, c));
                    continue;
                }
                Vector3 middle = (a.Position + b.Position + c.Position) / 3;
                if (a.Normal.y + b.Normal.y + c.Normal.y <= 3 * minUp || Cube(middle) != cube || IsBare(middle) || Open != null && !Open(middle)) continue;
                Add(a);
                Add(b);
                Add(c);
            }
        }
        if (positions.Count == 0) return null;

        var mesh = new Mesh { name = $"GrassShader {name} {cube}", hideFlags = HideFlags.DontSave };
        mesh.SetVertices(positions);
        mesh.SetNormals(normals);
        mesh.SetUVs(0, uv);
        mesh.SetUVs(1, uv1);
        for (int i = index.Count; i < positions.Count; i++) index.Add(i);
        mesh.SetTriangles(index, 0, positions.Count, 0, true);
        mesh.UploadMeshData(true);
        return mesh;
    }

    private static void Add(in Corner k)
    {
        positions.Add(k.Position);
        normals.Add(k.Normal);
        uv.Add(k.Uv);
        uv1.Add(k.Uv1);
    }

    private static bool IsBare(Vector3 at)
    {
        foreach (Rect r in Bare)
            if (r.Contains(new Vector2(at.x, at.z))) return true;
        return false;
    }

    private static Vector3Int Cube(Vector3 at) => Vector3Int.FloorToInt(at / CubeSize);
    private static Vector3 Min(in Corner a, in Corner b, in Corner c) => Vector3.Min(a.Position, Vector3.Min(b.Position, c.Position));
    private static Vector3 Max(in Corner a, in Corner b, in Corner c) => Vector3.Max(a.Position, Vector3.Max(b.Position, c.Position));
}
