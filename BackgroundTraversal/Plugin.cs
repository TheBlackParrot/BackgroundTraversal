using System.Collections.Generic;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using SpinCore.Translation;

namespace BackgroundTraversal;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInDependency("srxd.raoul1808.spincore", "1.1.2")]
public partial class Plugin : BaseUnityPlugin
{
    // ReSharper disable once MemberCanBePrivate.Global
    internal static ManualLogSource Log = null!;
    private static readonly Harmony HarmonyInstance = new(MyPluginInfo.PLUGIN_GUID);

    private const string TRANSLATION_PREFIX = $"{nameof(BackgroundTraversal)}_";
    private static readonly Dictionary<string, string> TranslationReferences = new()
    {
        {$"{TRANSLATION_PREFIX}{nameof(BackgroundTraversal)}", "BackgroundTraversal"},
        {$"{TRANSLATION_PREFIX}GitHubButtonText", $"{nameof(BackgroundTraversal)} Releases (GitHub)"},
        {$"{TRANSLATION_PREFIX}{nameof(BackgroundOffset)}", "Background offset"}
    };

    private void Awake()
    {
        Log = Logger;
        
        foreach (KeyValuePair<string, string> entry in TranslationReferences)
        {
            TranslationHelper.AddTranslation(entry.Key, entry.Value);   
        }
        
        RegisterConfigEntries();
        CreateModPage();
        
        Log.LogInfo("Plugin loaded");
    }

    private void OnEnable()
    {
        HarmonyInstance.PatchAll();
    }
    private void OnDisable()
    {
        HarmonyInstance.UnpatchSelf();
    }
}