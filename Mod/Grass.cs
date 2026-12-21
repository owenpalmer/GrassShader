using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BepInEx.Configuration;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace SoDMods.GrassShader;

/// <summary>
/// Finds the game's grassy ground (<see cref="Models"/>) and draws grass on it. The game's ground itself isn't touched:
/// its renderer is part of a static batch, so the shape comes from its MeshCollider's mesh, and the textures, mask and
/// lightmap from its renderer. Every frame, before a game camera culls, the chunks near it are drawn for that camera
/// only (Graphics.DrawMesh): nothing is added to the scene, and cameras that other mods render by hand (WaterShader's
/// reflection) don't get any grass. Scans for 15 s after each scene load, since scenery can appear after the scene.
/// </summary>
public static class Grass
{
    private const string BundleName = "grassshader", ShaderName = "GrassShader/Geometry Grass", SpaceShaderName = "GrassShader/Space Above",
        PaintedGround = "JS Games/Terrain Bumped", PlainGrass = "BerkGrass";
    private const string UndoKey = "GrassShader.undo";
    private static readonly int SampleReach = Shader.PropertyToID("_GrassSampleReach");

    /// <summary>The ground models that get grass: Old Berk's paths, which share one material and mask, and the cliff the
    /// Great Hall stands on, whose terraces are a material of their own that's all grass.</summary>
    private static readonly string[] Models =
        { "BerkPathTop", "BerkPathPlaza", "BerkPathMiddle", "BerkPathSide", "BerkBottom", "BerkPathBGIsland", "BerkRockCliffs03" };

    private sealed class Field
    {
        internal Renderer Ground;
        internal int Slot;              // which of its materials is the grassy one
        internal Matrix4x4 ToWorld;
        internal Material Material;
        internal List<Mesh> Chunks;
        internal List<Bounds> Bounds;   // world space
        internal int Pieces;
        internal RenderTexture Space;   // free height above the ground
        internal int Standing;          // how many objects are in it
        internal Texture2D Plain;       // the ground's grass image as one colour
        internal MaterialPropertyBlock Before;   // the ground's own properties, while its image is off
    }

    private static Shader shader, spaceShader;
    private static Texture2D noise;
    private static readonly List<Field> fields = new();
    private static float scanUntil, nextScan;

    /// <summary>Not drawn while true (for measuring: `sod eval 'SoDMods.GrassShader.Grass.Paused = true'`).</summary>
    public static bool Paused;

    /// <summary>Undo whatever version is installed (its own undo), then install this one.</summary>
    public static string Install(ConfigFile cfg)
    {
        Uninstall();
        Settings.Bind(cfg);
        shader = LoadShader(out string problem);
        if (shader == null)
        {
            Plugin.Log.LogError(problem);
            return problem;
        }
        noise = Wind.Noise(256, 5);

        Camera.CameraCallback preCull = PreCull;
        UnityAction<Scene, LoadSceneMode> loaded = (_, _) => ScanSoon();
        EventHandler<SettingChangedEventArgs> changed = (_, _) => { foreach (Field f in fields) Apply(f); };
        Camera.onPreCull += preCull;
        SceneManager.sceneLoaded += loaded;
        cfg.SettingChanged += changed;
        AppDomain.CurrentDomain.SetData(UndoKey, (Action)(() =>
        {
            Camera.onPreCull -= preCull;
            SceneManager.sceneLoaded -= loaded;
            cfg.SettingChanged -= changed;
            Clear(_ => true);
            Destroy(noise);
            shader = null;
        }));
        ScanSoon();
        return Scan();
    }

    /// <summary>Stop drawing grass (whichever version installed it).</summary>
    public static void Uninstall()
    {
        if (AppDomain.CurrentDomain.GetData(UndoKey) is not Action undo) return;
        AppDomain.CurrentDomain.SetData(UndoKey, null);
        try { undo(); }
        catch (Exception e) { Plugin.Log.LogWarning("undoing the previous install: " + e); }
    }

    /// <summary>Where grass grows right now.</summary>
    public static string State => fields.Count == 0 ? "no grass here"
        : string.Join("; ", fields.Select(f => $"{(f.Ground != null ? f.Ground.name : "(gone)")}: {f.Pieces} pieces in {f.Chunks.Count} chunks"));

    /// <summary>The materials, for trying values with `sod eval`.</summary>
    public static IEnumerable<Material> Materials => fields.Select(f => f.Material);

    private static void ScanSoon()
    {
        scanUntil = Time.realtimeSinceStartup + 15;
        nextScan = 0;
    }

    private static string Scan()
    {
        Clear(f => f.Ground == null);
        foreach (MeshRenderer r in UnityEngine.Object.FindObjectsOfType<MeshRenderer>())
        {
            if (!Models.Contains(r.name) || fields.Any(f => f.Ground == r)) continue;
            int slot = Array.FindIndex(r.sharedMaterials, Grassy);
            var collider = r.GetComponent<MeshCollider>();
            if (slot < 0 || collider == null || collider.sharedMesh == null || !collider.sharedMesh.isReadable || slot >= collider.sharedMesh.subMeshCount) continue;
            if (r.lightmapIndex < 0 || r.lightmapIndex >= LightmapSettings.lightmaps.Length) continue;
            Field f = Grow(r, slot, collider.sharedMesh);
            fields.Add(f);
            Plugin.Log.LogInfo($"grass on {r.name}: {f.Pieces} pieces in {f.Chunks.Count} chunks");
        }
        foreach (Field f in fields) KeepClear(f);
        return State;
    }

    private static bool Grassy(Material m) => m != null && m.shader != null && (m.shader.name == PaintedGround || m.name.StartsWith(PlainGrass));

    private static Field Grow(MeshRenderer r, int slot, Mesh shape)
    {
        Material ground = r.sharedMaterials[slot];
        var m = new Material(shader) { name = "GrassShader " + r.name, hideFlags = HideFlags.DontSave };
        m.SetTexture("_GroundTexture", ground.GetTexture("_MainTex"));
        m.SetTextureScale("_GroundTexture", ground.GetTextureScale("_MainTex"));
        m.SetTextureOffset("_GroundTexture", ground.GetTextureOffset("_MainTex"));
        m.SetTexture("_GrassMask", ground.HasProperty("_BlendMap") ? ground.GetTexture("_BlendMap") : Texture2D.blackTexture);   // black: all grass
        Texture2D lightmap = LightmapSettings.lightmaps[r.lightmapIndex].lightmapColor;
        m.SetTexture("_GroundLightmap", lightmap);
        m.SetVector("_GroundLightmapST", r.lightmapScaleOffset);
        // how Unity packs lightmaps, by format: DXT5 is RGBM (up to 5 in gamma space), DXT1 is half brightness
        m.SetFloat("_LightmapRange", lightmap.format == TextureFormat.DXT5 ? 5 : 0);
        m.SetTexture("_WindDistortionMap", noise);
        var f = new Field { Ground = r, Slot = slot, ToWorld = r.transform.localToWorldMatrix, Material = m, Plain = Average(ground.GetTexture("_MainTex")) };
        f.Chunks = Patches.Cut(shape, slot, out f.Pieces);
        f.Bounds = f.Chunks.Select(c => World(c.bounds, f.ToWorld)).ToList();
        Apply(f);
        return f;
    }

    /// <summary>The settings, into a field's grass and its ground.</summary>
    private static void Apply(Field f)
    {
        Settings.Push(f.Material);
        ShowImage(f, Settings.GroundImage.Value);
    }

    /// <summary>
    /// The ground's grass image, or one plain colour in its place. A property block on the renderer (for this
    /// material only), so the game's material stays as it is. The blades keep taking their colour from the image.
    /// </summary>
    private static void ShowImage(Field f, bool show)
    {
        if (f.Ground == null || show == (f.Before == null)) return;
        if (show)
        {
            f.Ground.SetPropertyBlock(f.Before.isEmpty ? null : f.Before, f.Slot);
            f.Before = null;
            return;
        }
        f.Ground.GetPropertyBlock(f.Before = new MaterialPropertyBlock(), f.Slot);
        var plain = new MaterialPropertyBlock();
        f.Ground.GetPropertyBlock(plain, f.Slot);
        plain.SetTexture("_MainTex", f.Plain);
        f.Ground.SetPropertyBlock(plain, f.Slot);
    }

    /// <summary>A texture's average colour, as a texture (from its smallest mip: the game's can't be read).</summary>
    private static Texture2D Average(Texture t)
    {
        RenderTexture one = RenderTexture.GetTemporary(1, 1, 0, RenderTextureFormat.ARGB32), was = RenderTexture.active;
        Graphics.Blit(t, one);
        RenderTexture.active = one;
        var plain = new Texture2D(1, 1, TextureFormat.RGBA32, false) { name = "GrassShader plain ground", hideFlags = HideFlags.DontSave };
        plain.ReadPixels(new Rect(0, 0, 1, 1), 0, 0);
        plain.Apply(false, true);
        RenderTexture.active = was;
        RenderTexture.ReleaseTemporary(one);
        return plain;
    }

    /// <summary>Map the free height above the ground, again when more scenery has appeared on it.</summary>
    private static void KeepClear(Field f)
    {
        if (spaceShader == null) return;
        List<MeshRenderer> standing = Space.Standing(f.Ground);
        if (f.Space != null && f.Space.IsCreated() && f.Standing == standing.Count) return;
        Release(f.Space);
        Bounds all = f.Bounds[0];
        foreach (Bounds b in f.Bounds) all.Encapsulate(b);
        f.Space = Space.Map(spaceShader, f.Chunks, f.ToWorld, all, standing, f.Ground, f.Slot, out Vector4 rect);
        f.Standing = standing.Count;
        f.Material.SetTexture("_Space", f.Space);
        f.Material.SetVector("_SpaceRect", rect);
        Plugin.Log.LogInfo($"{f.Ground.name}: grass kept off {f.Standing} objects ({f.Space.width}x{f.Space.height})");
    }

    private static Bounds World(Bounds b, Matrix4x4 m)
    {
        var w = new Bounds(m.MultiplyPoint3x4(b.center), Vector3.zero);
        for (int i = 0; i < 8; i++)
            w.Encapsulate(m.MultiplyPoint3x4(b.center + Vector3.Scale(b.extents, new Vector3((i & 1) * 2 - 1, (i & 2) - 1, (i & 4) / 2 - 1))));
        return w;
    }

    private static void Clear(Predicate<Field> which)
    {
        foreach (Field f in fields.Where(f => which(f)))
        {
            ShowImage(f, true);
            Destroy(f.Plain);
            Release(f.Space);
            Destroy(f.Material);
            foreach (Mesh m in f.Chunks) Destroy(m);
        }
        fields.RemoveAll(which);
    }

    private static void PreCull(Camera cam)
    {
        if (shader == null) return;
        float now = Time.realtimeSinceStartup;
        if (now < scanUntil && now >= nextScan)
        {
            nextScan = now + 1;
            Scan();
        }
        // cameras other mods render by hand (reflections, masks) are disabled ones
        if (Paused || fields.Count == 0 || !cam.isActiveAndEnabled || cam.cameraType != CameraType.Game || cam.orthographic) return;
        // The game's camera draws straight to the screen, which has the quality setting's MSAA (whatever allowMSAA says).
        // D3D11's sample positions: 2x is a quarter pixel off the middle, 4x up to 3/8, 8x 7/16.
        int samples = cam.targetTexture != null ? cam.targetTexture.antiAliasing : QualitySettings.antiAliasing;
        Shader.SetGlobalFloat(SampleReach, samples <= 1 ? 0 : samples == 2 ? 0.25f : samples == 4 ? 0.375f : 0.4375f);
        // DrawMesh from here lasts for this one render of the camera
        Vector3 eye = cam.transform.position;
        float far = Settings.DrawDistance.Value, reach = Settings.Reach;
        foreach (Field f in fields)
        {
            if (f.Ground == null || !f.Ground.enabled || !f.Ground.gameObject.activeInHierarchy) continue;
            int layer = f.Ground.gameObject.layer;
            if ((cam.cullingMask & 1 << layer) == 0) continue;
            for (int i = 0; i < f.Chunks.Count; i++)
            {
                if (f.Bounds[i].SqrDistance(eye) > (far + reach) * (far + reach)) continue;
                Graphics.DrawMesh(f.Chunks[i], f.ToWorld, f.Material, layer, cam, 0, null, ShadowCastingMode.Off, true, null, LightProbeUsage.Off);
            }
        }
    }

    private static Shader LoadShader(out string problem)
    {
        problem = null;
        using Stream s = typeof(Grass).Assembly.GetManifestResourceStream(BundleName);
        if (s == null)
        {
            problem = "no shader bundle in the DLL (run build-bundle.sh, then rebuild)";
            return null;
        }
        var bytes = new byte[s.Length];
        for (int read = 0, n; read < bytes.Length && (n = s.Read(bytes, read, bytes.Length - read)) > 0; read += n) { }
        foreach (AssetBundle old in AssetBundle.GetAllLoadedAssetBundles().ToList())
            if (old.name == BundleName) old.Unload(false);
        AssetBundle bundle = AssetBundle.LoadFromMemory(bytes);
        if (bundle == null)
        {
            problem = "couldn't load the shader bundle";
            return null;
        }
        try
        {
            Shader[] all = bundle.LoadAllAssets<Shader>();
            Shader found = all.FirstOrDefault(x => x.name == ShaderName);
            spaceShader = all.FirstOrDefault(x => x.name == SpaceShaderName);
            if (found == null) problem = ShaderName + " isn't in the bundle";
            else if (!found.isSupported) problem = $"{ShaderName} doesn't run on {SystemInfo.graphicsDeviceType} (it needs tessellation and geometry shaders)";
            return problem == null ? found : null;
        }
        finally { bundle.Unload(false); }   // the shader stays; a reload can load the bundle again
    }

    private static void Release(RenderTexture t)
    {
        if (t != null) t.Release();
        Destroy(t);
    }

    private static void Destroy(UnityEngine.Object o)
    {
        if (o != null) UnityEngine.Object.Destroy(o);
    }
}
