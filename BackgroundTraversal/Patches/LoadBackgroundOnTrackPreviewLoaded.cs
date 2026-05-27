using System.Threading.Tasks;
using GameSystems.XR;
using HarmonyLib;
using UnityEngine;

namespace BackgroundTraversal.Patches;

[HarmonyPatch]
public static class LoadBackgroundOnTrackPreviewLoaded
{
	private static bool isXR => XRSystem.Connected;
	
	[HarmonyPatch(typeof(XDSelectionListMenu), nameof(XDSelectionListMenu.UpdatePreviewHandle))]
    [HarmonyPostfix]
    public static void XDSelectionListMenu_UpdatePreviewHandlePatch(XDSelectionListMenu __instance)
    {
	    _ = TrySettingTrackBackground();
    }

	[HarmonyPatch(typeof(BackgroundManager), nameof(BackgroundManager.UpdateBackgroundChunks))]
	[HarmonyPrefix]
	public static bool BackgroundManager_UpdateBackgroundChunksPatch(BackgroundManager __instance)
	{
		__instance.gameObject.transform.localPosition =
			BackgroundManager.IsUsingWorldSelectBackground ? Plugin.BackgroundOffset.Value : Vector3.zero;

		if (BackgroundManager.IsUsingWorldSelectBackground)
		{
			PlayState? playState = TrackPreviewHelper.currentPreviewPlayState;
			PlayableTrackDataHandle? trackHandle = playState?.Handle;
			
			if (trackHandle != null)
			{
				TrackTick tick = trackHandle.Data?.TrackDataSections?.GetElementOrDefault(0).startTick ?? TrackTick.Zero;
				int? backgroundIndexForTick = trackHandle.Data?.GetBackgroundIndexForTick(tick);
				
				if (backgroundIndexForTick != null)
				{
					__instance.mainLayerIndex = backgroundIndexForTick.Value.Repeat(2);
				}
			}
		}

		return !BackgroundManager.IsUsingWorldSelectBackground;
	}

    private static async Task TrySettingTrackBackground()
    {
        PlayState playState = TrackPreviewHelper.currentPreviewPlayState;
        PlayableTrackDataHandle? trackHandle = playState.Handle;
        BackgroundManager backgroundManager = BackgroundManager.Instance;
        while (!trackHandle.IsLoaded())
        {
	        await Awaitable.EndOfFrameAsync();
        }
        
		foreach (BackgroundActiveLayer backgroundActiveLayer in backgroundManager.activeLayers)
		{
			backgroundActiveLayer.RecreateIfNeeded(playState, trackHandle, playState.currentTrackTick, null);
		}
		foreach (BackgroundActiveLayer backgroundActiveLayer in backgroundManager.activeLayers)
		{
			backgroundActiveLayer.UpdateBackgroundLighting();
		}
		if (backgroundManager.MainActiveLayer)
		{
			backgroundManager.MainActiveLayer.ApplyLightingSettings();
		}
		foreach (BackgroundActiveLayer backgroundActiveLayer in backgroundManager.activeLayers)
		{
			backgroundActiveLayer.CreateRequiredObjects();
		}
    }

    [HarmonyPatch(typeof(PlaceOnWorldOffsetFromTransform), nameof(PlaceOnWorldOffsetFromTransform.LateUpdate))]
    [HarmonyPrefix]
    private static bool PlaceOnWorldOffsetFromTransform_LateUpdatePatch(PlaceOnWorldOffsetFromTransform __instance)
    {
	    Transform transform = __instance.followTransform;
	    if (!transform)
	    {
		    // needed to re-create this function as a null reference hits here on the Humanity background
		    if (__instance.defaultToWheel && 
		        (__instance.GetPlayState()?.GetWheelVisuals()?.IsNotNull(out WheelVisuals wheelVisuals) ?? false))
		    {
			    transform = wheelVisuals.transform;
		    }
		    else if(MainCamera.Instance)
		    {
			    transform = MainCamera.Instance.CurrentCamera.transform;
		    }
	    }
	    
	    SphereSizeSettings sphereSizeSettings = __instance.GetSphereSizeSettings();
	    OrientedScaledPoint point = transform.GetWorldOrientedPoint().UnwrappedAroundSphere(sphereSizeSettings);
	    
	    Vector3 vector = point.position with
	    {
		    x = (__instance.alignWithTransformX ? point.position.x : 0f),
		    y = (__instance.alignYWithDefaultTrackHeight
			    ? __instance.GetPlayableTrackDataHandle().Data.Spline.GetSimulator().GetUnwrappedPoint(0, 0f).position.y
			    : 0f)
	    } + __instance.offset;

	    point = (point with
	    {
		    position = vector,
		    rotation = Quaternion.identity
	    }).WrappedAroundSphere(sphereSizeSettings);
	    
	    __instance.transform.SetWorldOrientedPoint(point);
	    if (BackgroundManager.IsUsingWorldSelectBackground)
	    {
		    __instance.transform.localPosition += Plugin.BackgroundOffset.Value;
	    }
	    return false;
    }

    [HarmonyPatch(typeof(BackgroundActiveLayer), nameof(BackgroundActiveLayer.SetTrackTimeAndPosition))]
    [HarmonyPrefix]
    public static bool BackgroundActiveLayer_SetTrackTimeAndPositionPatch(ref TrackTick trackTick, ref float unwrappedDistance)
    {
	    if (!BackgroundManager.IsUsingWorldSelectBackground || isXR)
	    {
		    return true;
	    }
	    
	    trackTick = TrackTick.Zero;
	    unwrappedDistance = 50f;
	    return true;
    }
}