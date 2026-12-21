using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Logging;

namespace SoDMods.GrassShader;

/// <summary>
/// Grass blades on ground with the game's grass texture, where its own mask says grass. The shader (unity/Assets/GrassShader,
/// compiled into bundle/grassshader by build-bundle.sh and embedded in this DLL) grows them on the GPU from the
/// ground's mesh. See <see cref="Grass"/>.
/// </summary>
[BepInPlugin(Guid, Name, Version)]
public class Plugin : BaseUnityPlugin
{
    public const string Guid = "sodmods.grassshader";
    public const string Name = "GrassShader";
    public const string Version = "0.1.0";

    private static ManualLogSource log;
    /// <summary>Works in a hot-reloaded copy too (whose Awake never runs).</summary>
    internal static ManualLogSource Log => log ??= BepInEx.Logging.Logger.CreateLogSource(Name);

    private void Awake()
    {
        log = Logger;
        Grass.Install(Config);
    }

    // Mods tab: hide the windows' backgrounds while these settings are open, to see the grass change
    private const bool SeeThroughSettings = true;

    // Mods tab switch
    private void OnModDisable() => Grass.Uninstall();

    private void OnModEnable() => Grass.Install(Config);
}

/// <summary>`sod reload GrassShader`: undo the previous version (its own undo), install this one.</summary>
public static class HotReload
{
    public static string Run() => Grass.Install(Chainloader.PluginInfos[Plugin.Guid].Instance.Config);
}
