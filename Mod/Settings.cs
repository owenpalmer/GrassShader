using System.Collections.Generic;
using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;

namespace SoDMods.GrassShader;

/// <summary>The settings (they show in the Mods tab and apply while you drag), and pushing them into a material.
/// Two sections: green grass, and grass in snow (Snoggletog's maps), each with its own size and draw distance.</summary>
internal static class Settings
{
    internal sealed class Kind
    {
        internal ConfigEntry<bool> Show;
        internal ConfigEntry<float> Density, Height, Thickness, DrawDistance, Wind;
        /// <summary>The farthest a blade gets from its root (m): the tallest one, bent over.</summary>
        internal float Reach => Height.Value * 2f;
    }

    internal static Kind Green, Snowy;
    internal static ConfigEntry<bool> GroundImage, Farms;
    internal static ConfigEntry<float> Frost, Clumps, Weigh;
    private const float Highest = 0.8f;
    private const string GreenSection = "Green grass", SnowySection = "Snowy grass";

    internal static void Bind(ConfigFile cfg)
    {
        Green = BindKind(cfg, GreenSection, 200f, 0.4f, 6f, 90f, 1.2f);
        GroundImage = cfg.Bind(GreenSection, "Grass image on the ground", true,
            "The picture of grass on the ground itself. Off: plain green under the blades (they grow in the same places)");
        Farms = cfg.Bind(GreenSection, "Grass on farm plots", true,
            "Blades on the farm's grid, where the plots and buildings go. Off: the grid stays bare (the rest of the farm keeps its grass)");

        Snowy = BindKind(cfg, SnowySection, 200f, 0.4f, 6f, 90f, 0.5f);
        Frost = Range(cfg, SnowySection, "Frost", 1f, 0f, 1f, "How white the blades are, most at the tips");
        Weigh = Range(cfg, SnowySection, "Weighed down by snow", 1f, 0f, 1f,
            "0: the blades stand up. Higher: the snow bends them over, down to lying flat with the tips hanging");
        Clumps = Range(cfg, SnowySection, "Bare snow between tufts", 0.3f, 0f, 1f,
            "0: grass all over the snowy ground. Higher: it grows in clumps, with more and more bare snow between them (about this share of the ground)");
        foreach (string key in new[] { "Grass image on the ground", "Grass on farm plots", "Grass on farms" })
            Forget(cfg, "Grass", key);
        cfg.Save();
    }

    private static void Forget(ConfigFile cfg, string section, string key)
    {
        var def = new ConfigDefinition(section, key);
        cfg.Remove(def);
        Traverse.Create(cfg).Property("OrphanedEntries").GetValue<Dictionary<ConfigDefinition, string>>()?.Remove(def);
    }

    private static Kind BindKind(ConfigFile cfg, string section, float density, float height, float thickness, float distance, float wind)
    {
        // before there were sections the green grass's were in [Grass]: start from those
        float Old(string key, float value) => Orphaned(cfg, "Grass", key) is { } s && float.TryParse(s,
            System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float v) ? v : value;
        bool green = section == GreenSection;
        return new Kind
        {
            Show = cfg.Bind(section, "Show", true, green ? "Blades on green grass ground" : "Blades on snowy ground (Snoggletog)"),
            Density = Range(cfg, section, "Density", green ? Old("Density", density) : density, 1f, 200f, "Blades per square metre (more is slower)"),
            Height = Range(cfg, section, "Height", green ? Old("Height", height) : height, 0.05f, Highest, "How tall the grass is (metres)"),
            Thickness = Range(cfg, section, "Thickness", green ? Old("Thickness", thickness) : thickness, 0.5f, 10f, "How wide each blade is (centimetres)"),
            DrawDistance = Range(cfg, section, "Draw distance", green ? Old("Draw distance", distance) : distance, 10f, 120f,
                "How far away grass is still drawn (metres; further is slower)"),
            Wind = Range(cfg, section, "Wind", green ? Old("Wind", wind) : wind, 0f, 2f, "How much the grass moves"),
        };
    }

    /// <summary>A value left in the file from a setting that no longer exists (BepInEx keeps them as orphans), or still bound
    /// by the version a hot reload replaces; taken out of the file.</summary>
    private static string Orphaned(ConfigFile cfg, string section, string key)
    {
        var def = new ConfigDefinition(section, key);
        if (cfg.TryGetEntry(def, out ConfigEntry<float> bound))
        {
            cfg.Remove(def);
            return bound.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
        }
        var orphans = Traverse.Create(cfg).Property("OrphanedEntries").GetValue<Dictionary<ConfigDefinition, string>>();
        if (orphans == null || !orphans.TryGetValue(def, out string s)) return null;
        orphans.Remove(def);
        return s;
    }

    private static ConfigEntry<float> Range(ConfigFile cfg, string section, string key, float value, float min, float max, string what) =>
        cfg.Bind(section, key, Mathf.Clamp(value, min, max), new ConfigDescription(what, new AcceptableValueRange<float>(min, max)));

    internal static void Push(Material m, bool snowy)
    {
        Kind k = snowy ? Snowy : Green;
        m.SetFloat("_Density", k.Density.Value);
        m.SetFloat("_BladeHeight", k.Height.Value);
        m.SetFloat("_BladeWidth", k.Thickness.Value / 100);
        m.SetFloat("_DrawDistance", k.DrawDistance.Value);
        m.SetFloat("_WindStrength", k.Wind.Value);
        m.SetFloat("_Reach", k.Reach);
        if (!snowy) return;
        m.SetFloat("_Frost", Frost.Value);
        // Bare where the coarse noise is under a threshold, with a soft edge 0.15 wide: the threshold is the noise value
        // that share of the ground is under, less half the edge, so 0 takes nothing away and it grows evenly from there.
        // The small gaps between tufts inside a clump fade in over the first 40%.
        float bare = Clumps.Value;
        m.SetFloat("_Clumps", bare <= 0 ? 0 : Wind.Quantile(bare) - 0.075f);
        m.SetFloat("_ClumpFine", Mathf.Lerp(-0.25f, 0.35f, Mathf.Clamp01(bare / 0.4f)));
        m.SetFloat("_Weigh", Weigh.Value);
    }

    /// <summary>How far from the eye any grass is drawn, blades included (m).</summary>
    internal static float Farthest => Mathf.Max(Green.DrawDistance.Value + Green.Reach, Snowy.DrawDistance.Value + Snowy.Reach);
    internal const float HighestReach = Highest * 2f;
}
