using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

namespace SoDMods.GrassShader;

/// <summary>
/// A readable copy of a mesh that isn't readable (Vanaheim's, the Dreadfall farm's: their bundles leave no copy in memory),
/// read back from the graphics card. Only what the grass needs: positions, normals, the two UVs and each submesh's triangles.
/// </summary>
internal static class Shape
{
    private static readonly Dictionary<Mesh, Mesh> copies = new();

    /// <summary><paramref name="mesh"/> itself if it's readable, else a copy (one per mesh), or null if it can't be read.</summary>
    internal static Mesh Readable(Mesh mesh)
    {
        if (mesh == null || mesh.isReadable) return mesh;
        if (copies.TryGetValue(mesh, out Mesh copy) && copy != null) return copy;
        try { copy = Copy(mesh); }
        catch (Exception e) { Plugin.Log.LogWarning($"can't read {mesh.name}: {e.Message}"); copy = null; }
        return copies[mesh] = copy;
    }

    /// <summary>Drops the copies of meshes that are gone (the zone they were in), or all of them.</summary>
    internal static void Clear(bool all = false)
    {
        foreach (Mesh gone in copies.Keys.Where(m => all || m == null).ToList())
        {
            if (copies[gone] != null) UnityEngine.Object.Destroy(copies[gone]);
            copies.Remove(gone);
        }
    }

    private static Mesh Copy(Mesh mesh)
    {
        int n = mesh.vertexCount;
        var streams = new byte[mesh.vertexBufferCount][];
        var strides = new int[streams.Length];
        for (int s = 0; s < streams.Length; s++)
        {
            using GraphicsBuffer b = mesh.GetVertexBuffer(s);
            strides[s] = b.stride;
            streams[s] = new byte[b.count * b.stride];
            b.GetData(streams[s]);
        }
        var positions = new Vector3[n];
        var normals = new Vector3[n];
        var uv = new Vector2[n];
        Vector2[] uv2 = null;
        foreach (VertexAttributeDescriptor a in mesh.GetVertexAttributes())
        {
            int offset = mesh.GetVertexAttributeOffset(a.attribute);
            byte[] data = streams[a.stream];
            int stride = strides[a.stream];
            switch (a.attribute)
            {
                case VertexAttribute.Position: Read(data, stride, offset, a, positions); break;
                case VertexAttribute.Normal: Read(data, stride, offset, a, normals); break;
                case VertexAttribute.TexCoord0: Read(data, stride, offset, a, uv); break;
                case VertexAttribute.TexCoord1: Read(data, stride, offset, a, uv2 = new Vector2[n]); break;
            }
        }

        int[] indices;
        using (GraphicsBuffer ib = mesh.GetIndexBuffer())
        {
            indices = new int[ib.count];
            if (mesh.indexFormat == IndexFormat.UInt16)
            {
                var shorts = new ushort[ib.count];
                ib.GetData(shorts);
                for (int i = 0; i < shorts.Length; i++) indices[i] = shorts[i];
            }
            else ib.GetData(indices);
        }

        var copy = new Mesh { name = mesh.name + " (read back)", indexFormat = n > 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16, hideFlags = HideFlags.DontSave };
        copy.vertices = positions;
        copy.normals = normals;
        copy.uv = uv;
        if (uv2 != null) copy.uv2 = uv2;
        copy.subMeshCount = mesh.subMeshCount;
        for (int s = 0; s < mesh.subMeshCount; s++)
        {
            SubMeshDescriptor d = mesh.GetSubMesh(s);
            var t = new int[d.indexCount];
            for (int i = 0; i < t.Length; i++) t[i] = indices[d.indexStart + i] + d.baseVertex;
            copy.SetTriangles(t, s, false);
        }
        copy.bounds = mesh.bounds;
        copy.UploadMeshData(false);
        return copy;
    }

    private static float Value(byte[] data, int at, VertexAttributeFormat format) => format switch
    {
        VertexAttributeFormat.Float32 => BitConverter.ToSingle(data, at),
        VertexAttributeFormat.Float16 => Mathf.HalfToFloat(BitConverter.ToUInt16(data, at)),
        VertexAttributeFormat.UNorm16 => BitConverter.ToUInt16(data, at) / 65535f,
        VertexAttributeFormat.SNorm16 => Mathf.Max(BitConverter.ToInt16(data, at) / 32767f, -1),
        VertexAttributeFormat.UNorm8 => data[at] / 255f,
        VertexAttributeFormat.SNorm8 => Mathf.Max((sbyte)data[at] / 127f, -1),
        _ => throw new NotSupportedException("vertex format " + format),
    };

    private static int Size(VertexAttributeFormat format) => format switch
    {
        VertexAttributeFormat.Float32 => 4,
        VertexAttributeFormat.Float16 or VertexAttributeFormat.UNorm16 or VertexAttributeFormat.SNorm16 => 2,
        _ => 1,
    };

    private static void Read(byte[] data, int stride, int offset, VertexAttributeDescriptor a, Vector3[] to)
    {
        int size = Size(a.format);
        for (int i = 0; i < to.Length; i++)
        {
            int at = i * stride + offset;
            to[i] = new Vector3(Value(data, at, a.format), a.dimension > 1 ? Value(data, at + size, a.format) : 0, a.dimension > 2 ? Value(data, at + 2 * size, a.format) : 0);
        }
    }

    private static void Read(byte[] data, int stride, int offset, VertexAttributeDescriptor a, Vector2[] to)
    {
        int size = Size(a.format);
        for (int i = 0; i < to.Length; i++)
        {
            int at = i * stride + offset;
            to[i] = new Vector2(Value(data, at, a.format), a.dimension > 1 ? Value(data, at + size, a.format) : 0);
        }
    }
}
