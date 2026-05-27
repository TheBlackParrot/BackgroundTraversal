using BepInEx.Configuration;
using UnityEngine;

namespace BackgroundTraversal;

public partial class Plugin
{
    internal static ConfigEntry<Vector3> BackgroundOffset = null!;

    public void RegisterConfigEntries()
    {
        BackgroundOffset =
            Config.Bind("General", nameof(BackgroundOffset), new Vector3(3f, 5f, 8f), "Position offset of chart backgrounds in the menu");
    }
}