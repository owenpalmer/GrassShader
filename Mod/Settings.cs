using BepInEx.Configuration;
using UnityEngine;

namespace SoDMods.GrassShader;

/// <summary>The settings (they show in the Mods tab and apply while you drag), and pushing them into a material.</summary>
internal static class Settings
{
    internal static ConfigEntry<float> Density, Height, Thickness, DrawDistance, Wind;
    internal static ConfigEntry<bool> GroundImage, Farms;
    private const float Highest = 0.8f;

    internal static void Bind(ConfigFile cfg)
    {
        Density = Range(cfg, "Density", 60f, 1f, 200f, "Blades per square metre (more is slower)");
        Height = Range(cfg, "Height", 0.25f, 0.05f, Highest, "How tall the grass is (metres)");
        Thickness = Range(cfg, "Thickness", 2.2f, 0.5f, 10f, "How wide each blade is (centimetres)");
        DrawDistance = Range(cfg, "Draw distance", 30f, 10f, 120f, "How far away grass is still drawn (metres; further is slower)");
        Wind = Range(cfg, "Wind", 0.5f, 0f, 2f, "How much the grass moves");
        GroundImage = cfg.Bind("Grass", "Grass image on the ground", true,
            "The picture of grass on the ground itself. Off: plain green under the blades (they grow in the same places)");
        Farms = cfg.Bind("Grass", "Grass on farm plots", true,
            "Blades on the farm's grid, where the plots and buildings go. Off: the grid stays bare (the rest of the farm keeps its grass)");
    }

    private static ConfigEntry<float> Range(ConfigFile cfg, string key, float value, float min, float max, string what) =>
        cfg.Bind("Grass", key, value, new ConfigDescription(what, new AcceptableValueRange<float>(min, max)));

    internal static void Push(Material m)
    {
        m.SetFloat("_Density", Density.Value);
        m.SetFloat("_BladeHeight", Height.Value);
        m.SetFloat("_BladeWidth", Thickness.Value / 100);
        m.SetFloat("_DrawDistance", DrawDistance.Value);
        m.SetFloat("_WindStrength", Wind.Value);
        m.SetFloat("_Reach", Reach);
    }

    /// <summary>The farthest a blade gets from its root (m): the tallest one, bent over.</summary>
    internal static float Reach => Height.Value * 2f;
    internal const float HighestReach = Highest * 2f;
}
