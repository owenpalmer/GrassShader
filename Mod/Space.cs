using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

namespace SoDMods.GrassShader;

/// <summary>
/// How much free height there is over a piece of ground, as a texture seen from above, so no grass grows through the
/// stones, stairs and houses on it. Drawn by the graphics card from the visible meshes (SpaceAbove.shader): the game's
/// can't be read, and their colliders are rougher.
/// </summary>
internal static class Space
{
    private const float Texel = 0.06f;      // metres
    private const float Margin = 0.3f;      // around the ground: what's next to it counts at its edge
    private const float Free = 100f;        // nothing above
    private const string QuestScenery = "_QuestObjects";    // the game's holder for what quests put in a scene (a dragon's burrow by the Great Hall)

    /// <summary>An opaque object, with what's needed to know (asking Unity again for every cube makes garbage).</summary>
    internal sealed class Thing
    {
        internal MeshRenderer Renderer;
        internal Bounds Bounds;
        internal int Layer;
        internal Transform Root;
        internal bool Stays;        // it can't move, or it's a quest's scenery
        internal bool[] Solid;      // by material
    }

    private static readonly List<Thing> scenery = new();
    private static readonly List<Thing> standing = new();
    private static float looked = float.NegativeInfinity;

    /// <summary>List the scene's opaque objects again, if that was more than <paramref name="seconds"/> ago (leaves can have grass under them).</summary>
    internal static void Look(float seconds)
    {
        if (Time.realtimeSinceStartup - looked < seconds) return;
        looked = Time.realtimeSinceStartup;
        scenery.Clear();
        foreach (MeshRenderer r in Object.FindObjectsOfType<MeshRenderer>())
        {
            if (!r.enabled) continue;
            bool[] solid = r.sharedMaterials.Select(m => m != null && m.renderQueue < (int)RenderQueue.AlphaTest).ToArray();
            if (!solid.Contains(true)) continue;
            Transform root = r.transform.root;
            scenery.Add(new Thing
            {
                Renderer = r, Bounds = r.bounds, Layer = r.gameObject.layer, Root = root, Solid = solid,
                Stays = r.isPartOfStaticBatch || root.name == QuestScenery,
            });
        }
    }

    /// <summary>What stands on this piece of <paramref name="ground"/>: only scenery (players, dragons and markers move), and
    /// the ground model itself if it has more materials (rock between its terraces). The list is reused by the next call.</summary>
    internal static List<Thing> Standing(Renderer ground, Bounds piece)
    {
        piece.Expand(2 * Margin);
        int layer = ground.gameObject.layer;
        Transform root = ground.transform.root;
        standing.Clear();
        foreach (Thing t in scenery)
            if (t.Layer == layer && t.Bounds.Intersects(piece) && t.Renderer != null && (t.Stays || t.Root == root)
                && (t.Renderer != ground || t.Solid.Length > 1)) standing.Add(t);
        return standing;
    }

    /// <summary>The map over <paramref name="piece"/> (in world space, within <paramref name="bounds"/>), a part of <paramref name="self"/>'s material number
    /// <paramref name="slot"/>, whose whole shape is <paramref name="shape"/>; <paramref name="rect"/>: its corner's world x and z, and 1 / its size.</summary>
    internal static RenderTexture Map(Shader shader, Mesh piece, Bounds bounds, Renderer self, Mesh shape, int slot, List<Thing> things, out Vector4 rect)
    {
        bounds.Expand(2 * Margin);
        int w = Mathf.CeilToInt(bounds.size.x / Texel), h = Mathf.CeilToInt(bounds.size.z / Texel);
        rect = new Vector4(bounds.min.x, bounds.min.z, 1 / bounds.size.x, 1 / bounds.size.z);
        var m = new Material(shader) { hideFlags = HideFlags.DontSave };
        m.SetVector("_Rect", rect);
        m.SetFloat("_BaseY", bounds.min.y);
        RenderTexture height = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.RFloat, RenderTextureReadWrite.Linear);
        RenderTexture space = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.RHalf, RenderTextureReadWrite.Linear);
        var map = new RenderTexture(w, h, 0, RenderTextureFormat.RHalf, RenderTextureReadWrite.Linear)
        {
            name = "GrassShader space above", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave,
        };
        using var cmd = new CommandBuffer { name = "GrassShader space above" };
        cmd.SetRenderTarget(height);
        cmd.ClearRenderTarget(false, true, new Color(1000, 0, 0, 0));   // no ground: nothing is above it
        cmd.DrawMesh(shape, self.transform.localToWorldMatrix, m, slot, 0);     // the ground next to the piece
        cmd.DrawMesh(piece, Matrix4x4.identity, m, 0, 0);                       // the piece itself wins from a ledge above or under it
        cmd.SetGlobalTexture("_GroundHeight", height);
        cmd.SetRenderTarget(space);
        cmd.ClearRenderTarget(false, true, new Color(Free, 0, 0, 0));
        foreach (Thing t in things)
            for (int i = 0; i < t.Solid.Length; i++) if (t.Solid[i] && (t.Renderer != self || i != slot)) cmd.DrawRenderer(t.Renderer, m, i, 1);
        cmd.Blit(space, map, m, 2);
        RenderTexture was = RenderTexture.active;
        Graphics.ExecuteCommandBuffer(cmd);
        RenderTexture.active = was;
        RenderTexture.ReleaseTemporary(height);
        RenderTexture.ReleaseTemporary(space);
        Object.Destroy(m);
        return map;
    }
}
