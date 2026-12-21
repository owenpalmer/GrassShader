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
    private const float Free = 100f;        // nothing above
    private const string QuestScenery = "_QuestObjects";    // the game's holder for what quests put in a scene (a dragon's burrow by the Great Hall)

    /// <summary>What stands on <paramref name="ground"/>: opaque scenery (leaves can have grass under them; players, dragons
    /// and markers move), and the ground model itself if it has more materials (rock between its terraces).</summary>
    internal static List<MeshRenderer> Standing(Renderer ground)
    {
        Bounds b = ground.bounds;
        b.Expand(1);
        return Object.FindObjectsOfType<MeshRenderer>().Where(r => r.enabled && (r != ground || r.sharedMaterials.Length > 1) && r.gameObject.layer == ground.gameObject.layer
            && (r.isPartOfStaticBatch || r.transform.root == ground.transform.root || r.transform.root.name == QuestScenery) && r.bounds.Intersects(b)
            && r.sharedMaterials.Any(Solid)).ToList();
    }

    private static bool Solid(Material m) => m != null && m.renderQueue < (int)RenderQueue.AlphaTest;

    /// <summary>The map over <paramref name="bounds"/> (<paramref name="self"/>'s <paramref name="slot"/> is the ground itself); <paramref name="rect"/>: its corner's world x and z, and 1 / its size.</summary>
    internal static RenderTexture Map(Shader shader, List<Mesh> ground, Matrix4x4 toWorld, Bounds bounds, List<MeshRenderer> standing,
        Renderer self, int slot, out Vector4 rect)
    {
        int w = Mathf.Clamp(Mathf.CeilToInt(bounds.size.x / Texel), 16, 4096), h = Mathf.Clamp(Mathf.CeilToInt(bounds.size.z / Texel), 16, 4096);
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
        foreach (Mesh g in ground) cmd.DrawMesh(g, toWorld, m, 0, 0);
        cmd.SetGlobalTexture("_GroundHeight", height);
        cmd.SetRenderTarget(space);
        cmd.ClearRenderTarget(false, true, new Color(Free, 0, 0, 0));
        foreach (MeshRenderer r in standing)
        {
            Material[] mats = r.sharedMaterials;
            for (int i = 0; i < mats.Length; i++) if (Solid(mats[i]) && (r != self || i != slot)) cmd.DrawRenderer(r, m, i, 1);
        }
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
