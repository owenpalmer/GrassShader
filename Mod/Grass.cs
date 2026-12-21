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
/// Finds the game's painted ground (<see cref="Models"/>) and draws grass on it. The game's ground itself isn't touched:
/// its renderer is part of a static batch, so the shape comes from its MeshCollider's mesh, and the textures, mask and
/// lightmap from its renderer. Every frame, before a game camera culls, the chunks near it are drawn for that camera
/// only (Graphics.DrawMesh): nothing is added to the scene, and cameras that other mods render by hand (WaterShader's
/// reflection) don't get any grass. Scans for 15 s after each scene load, since scenery can appear after the scene.
/// </summary>
public static class Grass
{
    private const string BundleName = "grassshader", ShaderName = "GrassShader/Geometry Grass", GroundShader = "JS Games/Terrain Bumped";
    private const string UndoKey = "GrassShader.undo";

    /// <summary>The ground models that get grass (all of Old Berk's paths share one material and mask).</summary>
    private static readonly string[] Models = { "BerkPathTop" };

    private sealed class Field
    {
        internal Renderer Ground;
        internal Matrix4x4 ToWorld;
        internal Material Material;
        internal List<Mesh> Chunks;
        internal List<Bounds> Bounds;   // world space
        internal int Pieces;
    }

    private static Shader shader;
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
        EventHandler<SettingChangedEventArgs> changed = (_, _) => { foreach (Field f in fields) Settings.Push(f.Material); };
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
            Material ground = r.sharedMaterials.FirstOrDefault(m => m != null && m.shader != null && m.shader.name == GroundShader);
            var collider = r.GetComponent<MeshCollider>();
            if (ground == null || collider == null || collider.sharedMesh == null || !collider.sharedMesh.isReadable) continue;
            if (r.lightmapIndex < 0 || r.lightmapIndex >= LightmapSettings.lightmaps.Length) continue;
            fields.Add(Grow(r, ground, collider.sharedMesh));
            Plugin.Log.LogInfo("grass on " + State);
        }
        return State;
    }

    private static Field Grow(MeshRenderer r, Material ground, Mesh shape)
    {
        var m = new Material(shader) { name = "GrassShader " + r.name, hideFlags = HideFlags.DontSave };
        m.SetTexture("_GroundTexture", ground.GetTexture("_MainTex"));
        m.SetTextureScale("_GroundTexture", ground.GetTextureScale("_MainTex"));
        m.SetTextureOffset("_GroundTexture", ground.GetTextureOffset("_MainTex"));
        m.SetTexture("_GrassMask", ground.GetTexture("_BlendMap"));
        Texture2D lightmap = LightmapSettings.lightmaps[r.lightmapIndex].lightmapColor;
        m.SetTexture("_GroundLightmap", lightmap);
        m.SetVector("_GroundLightmapST", r.lightmapScaleOffset);
        // how Unity packs lightmaps, by format: DXT5 is RGBM (up to 5 in gamma space), DXT1 is half brightness
        m.SetFloat("_LightmapRange", lightmap.format == TextureFormat.DXT5 ? 5 : 0);
        m.SetTexture("_WindDistortionMap", noise);
        Settings.Push(m);
        var f = new Field { Ground = r, ToWorld = r.transform.localToWorldMatrix, Material = m };
        f.Chunks = Patches.Cut(shape, out f.Pieces);
        f.Bounds = f.Chunks.Select(c => World(c.bounds, f.ToWorld)).ToList();
        return f;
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
            Shader found = bundle.LoadAllAssets<Shader>().FirstOrDefault(x => x.name == ShaderName);
            if (found == null) problem = ShaderName + " isn't in the bundle";
            else if (!found.isSupported) problem = $"{ShaderName} doesn't run on {SystemInfo.graphicsDeviceType} (it needs tessellation and geometry shaders)";
            return problem == null ? found : null;
        }
        finally { bundle.Unload(false); }   // the shader stays; a reload can load the bundle again
    }

    private static void Destroy(UnityEngine.Object o)
    {
        if (o != null) UnityEngine.Object.Destroy(o);
    }
}
