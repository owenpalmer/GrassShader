using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using BepInEx.Configuration;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace SoDMods.GrassShader;

/// <summary>
/// Finds the ground that wears the game's grass texture (<see cref="GrassTextures"/>), in whatever zone is loaded, and draws
/// grass on it. The game's ground itself isn't touched: its renderer is part of a static batch, so the shape comes from its
/// MeshCollider's mesh, and the textures, mask and lightmap from its renderer. The grass is made cube by cube when a camera
/// gets near, and dropped a while after it has gone. Every frame, before a game camera culls, the cubes near it are drawn
/// for that camera only (Graphics.DrawMesh): nothing is added to the scene, and cameras that other mods render by hand
/// (WaterShader's reflection) don't get any grass. Scans for 15 s after each scene load, since scenery can appear after the scene.
/// </summary>
public static class Grass
{
    private const string BundleName = "grassshader", ShaderName = "GrassShader/Geometry Grass", SpaceShaderName = "GrassShader/Space Above";
    /// <summary>The pictures of grass on the game's ground (Old Berk's, which the School and others share, and New Berk's).
    /// Two kinds of material have one: all grass, or painted with a second texture, with a blend map that says which is
    /// where (0: _MainTex, red: _SecondaryTex).</summary>
    private static readonly string[] GrassTextures = { "BerkGrass", "BerkNewGrass01" };
    private const float Ahead = 12f;            // metres further than they're drawn that cubes are made
    private const float KeepFor = 20f;          // seconds a cube stays after it was last near
    private const double Budget = 1.5;          // milliseconds a frame for making them
    private const string UndoKey = "GrassShader.undo";
    private static readonly int SampleReach = Shader.PropertyToID("_GrassSampleReach");

    private sealed class Field
    {
        internal MeshRenderer Ground;
        internal int Slot;              // which of its materials is the grassy one
        internal string Image;          // which of that one's textures is the grass
        internal Mesh Shape;
        internal Patches Patches;
        internal Material Material;
        internal Bounds Bounds;
        internal Tuft[] Tufts;
        internal MaterialPropertyBlock Before;   // the ground's own properties, while its image is off
    }

    /// <summary>One cube's grass.</summary>
    private sealed class Tuft
    {
        internal Vector3Int Cube;
        internal Bounds Bounds;
        internal bool Empty;            // turned out to have no ground for grass
        internal Mesh Mesh;             // null: not made (yet)
        internal RenderTexture Space;   // free height above the ground
        internal int Standing;          // how many objects are in it
        internal MaterialPropertyBlock Properties;
        internal float Near;            // when a camera was last near
    }

    private static Shader shader, spaceShader;
    private static Texture2D noise;
    private static readonly List<Field> fields = new();
    private static readonly Dictionary<Texture, Texture2D> plain = new();   // grass images as one colour
    private static readonly Stopwatch making = new();
    private static int makingFrame;
    private static float scanUntil, nextScan, nextSweep;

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
            foreach (Texture2D t in plain.Values) Destroy(t);
            plain.Clear();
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
        : $"{fields.Count} grounds, {fields.Sum(f => f.Tufts.Count(t => t.Mesh != null))} of {fields.Sum(f => f.Tufts.Length)} cubes made: "
            + string.Join(", ", fields.Select(f => f.Ground != null ? f.Ground.name : "(gone)"));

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
            Material[] materials = r.sharedMaterials;
            for (int slot = 0; slot < materials.Length; slot++)
            {
                if (!Grassy(materials[slot], out string image, out Texture mask, out bool painted) || fields.Any(f => f.Ground == r && f.Slot == slot)) continue;
                var collider = r.GetComponent<MeshCollider>();
                Mesh shape = collider != null ? collider.sharedMesh : null;
                // its collider has to be the same model, and what moves can't have grass
                if (!r.isPartOfStaticBatch || shape == null || !shape.isReadable || shape.subMeshCount != materials.Length || shape.uv.Length != shape.vertexCount
                    || r.lightmapIndex < 0 || r.lightmapIndex >= LightmapSettings.lightmaps.Length) continue;
                Field f = Grow(r, slot, shape, image, mask, painted);
                fields.Add(f);
                Plugin.Log.LogInfo($"grass on {r.name} ({materials[slot].name}): {f.Tufts.Length} cubes");
            }
        }
        // scenery that has appeared on grass that's already there
        Space.Look(0);
        foreach (Field f in fields)
            foreach (Tuft t in f.Tufts)
                if (t.Mesh != null) KeepClear(f, t);
        return State;
    }

    /// <summary>Whether a material shows the game's grass: in which texture, and the blend map (null: grass all over).
    /// <paramref name="painted"/>: the grass is where the map is red, not where it's dark.</summary>
    private static bool Grassy(Material m, out string image, out Texture mask, out bool painted)
    {
        image = null;
        mask = null;
        painted = false;
        if (m == null || m.shader == null) return false;
        bool Is(string property) => m.HasProperty(property) && m.GetTexture(property) is { } t && GrassTextures.Contains(t.name);
        mask = m.HasProperty("_BlendMap") ? m.GetTexture("_BlendMap") : null;
        painted = mask != null && Is("_SecondaryTex");
        image = painted ? "_SecondaryTex" : "_MainTex";
        return painted || Is("_MainTex");
    }

    private static Field Grow(MeshRenderer r, int slot, Mesh shape, string image, Texture mask, bool painted)
    {
        Material ground = r.sharedMaterials[slot];
        var m = new Material(shader) { name = "GrassShader " + r.name, hideFlags = HideFlags.DontSave };
        m.SetTexture("_GroundTexture", ground.GetTexture(image));
        m.SetTextureScale("_GroundTexture", ground.GetTextureScale(image));
        m.SetTextureOffset("_GroundTexture", ground.GetTextureOffset(image));
        m.SetTexture("_GrassMask", mask != null ? mask : Texture2D.blackTexture);   // black: all grass
        if (painted)
        {
            // the shader takes 1 - red; the same ramp for red itself
            Vector4 ramp = m.GetVector("_MaskRamp");
            m.SetVector("_MaskRamp", new Vector4(1 - ramp.x, 1 - ramp.y));
        }
        Texture2D lightmap = LightmapSettings.lightmaps[r.lightmapIndex].lightmapColor;
        m.SetTexture("_GroundLightmap", lightmap);
        m.SetVector("_GroundLightmapST", r.lightmapScaleOffset);
        // how Unity packs lightmaps, by format: DXT5 is RGBM (up to 5 in gamma space), DXT1 is half brightness
        m.SetFloat("_LightmapRange", lightmap.format == TextureFormat.DXT5 ? 5 : 0);
        m.SetTexture("_WindDistortionMap", noise);
        var f = new Field { Ground = r, Slot = slot, Image = image, Shape = shape, Material = m, Bounds = r.bounds };
        f.Patches = new Patches(shape, slot, r.transform.localToWorldMatrix, m.GetFloat("_MinUp"));
        f.Tufts = f.Patches.Cubes.Keys.Select(c => new Tuft { Cube = c, Bounds = Patches.Around(c) }).ToArray();
        Apply(f);
        return f;
    }

    private static void Make(Field f, Tuft t)
    {
        t.Mesh = f.Patches.Cut(t.Cube);
        t.Empty = t.Mesh == null;
        if (t.Empty) return;
        t.Bounds = t.Mesh.bounds;
        Bounds drawn = t.Bounds;
        drawn.Expand(2 * Settings.HighestReach);    // its blades stick out of it
        t.Mesh.bounds = drawn;
        t.Properties = new MaterialPropertyBlock();
        Space.Look(10);
        KeepClear(f, t);
    }

    /// <summary>Make all the grass around a place at once, for measuring there.</summary>
    public static string Prepare(Vector3 eye)
    {
        int made = 0;
        float near = Settings.DrawDistance.Value + Settings.Reach;
        foreach (Field f in fields)
            foreach (Tuft t in f.Tufts)
                if (t.Mesh == null && !t.Empty && Within(t.Bounds, eye, near)) { Make(f, t); made++; }
        return made + " made";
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
        var hidden = new MaterialPropertyBlock();
        f.Ground.GetPropertyBlock(hidden, f.Slot);
        Texture image = f.Ground.sharedMaterials[f.Slot].GetTexture(f.Image);
        if (!plain.TryGetValue(image, out Texture2D colour)) plain[image] = colour = Average(image);
        hidden.SetTexture(f.Image, colour);
        f.Ground.SetPropertyBlock(hidden, f.Slot);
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
    private static void KeepClear(Field f, Tuft t)
    {
        if (spaceShader == null) return;
        List<Space.Thing> standing = Space.Standing(f.Ground, t.Bounds);
        if (t.Space != null && t.Space.IsCreated() && t.Standing == standing.Count) return;
        Release(t.Space);
        t.Space = Space.Map(spaceShader, t.Mesh, t.Bounds, f.Ground, f.Shape, f.Slot, standing, out Vector4 rect);
        t.Standing = standing.Count;
        t.Properties.SetTexture("_Space", t.Space);
        t.Properties.SetVector("_SpaceRect", rect);
    }

    private static void Drop(Tuft t)
    {
        Release(t.Space);
        Destroy(t.Mesh);
        t.Space = null;
        t.Mesh = null;
    }

    private static void Clear(Predicate<Field> which)
    {
        foreach (Field f in fields.Where(f => which(f)))
        {
            ShowImage(f, true);
            Destroy(f.Material);
            foreach (Tuft t in f.Tufts) Drop(t);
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
        if (makingFrame != Time.frameCount)
        {
            makingFrame = Time.frameCount;
            making.Reset();
        }
        // DrawMesh from here lasts for this one render of the camera
        Vector3 eye = cam.transform.position;
        float far = Settings.DrawDistance.Value + Settings.Reach;
        foreach (Field f in fields)
        {
            if (f.Ground == null || !f.Ground.enabled || !f.Ground.gameObject.activeInHierarchy || !Within(f.Bounds, eye, far + Ahead)) continue;
            int layer = f.Ground.gameObject.layer;
            if ((cam.cullingMask & 1 << layer) == 0) continue;
            foreach (Tuft t in f.Tufts)
            {
                if (t.Empty || !Within(t.Bounds, eye, far + Ahead)) continue;
                t.Near = now;
                if (t.Mesh == null)
                {
                    if (making.Elapsed.TotalMilliseconds > Budget) continue;    // next frame
                    making.Start();
                    Make(f, t);
                    making.Stop();
                    if (t.Empty) continue;
                }
                if (!Within(t.Bounds, eye, far)) continue;
                Graphics.DrawMesh(t.Mesh, Matrix4x4.identity, f.Material, layer, cam, 0, t.Properties, ShadowCastingMode.Off, true, null, LightProbeUsage.Off);
            }
        }
        if (now < nextSweep) return;
        nextSweep = now + 5;
        foreach (Field f in fields)
            foreach (Tuft t in f.Tufts)
                if (t.Mesh != null && now - t.Near > KeepFor) Drop(t);
    }

    /// <summary>Bounds.SqrDistance without the call into Unity (there can be thousands of cubes).</summary>
    private static bool Within(in Bounds b, Vector3 p, float distance)
    {
        Vector3 c = b.center, e = b.extents;
        float x = Math.Max(Math.Abs(p.x - c.x) - e.x, 0), y = Math.Max(Math.Abs(p.y - c.y) - e.y, 0), z = Math.Max(Math.Abs(p.z - c.z) - e.z, 0);
        return x * x + y * y + z * z <= distance * distance;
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
