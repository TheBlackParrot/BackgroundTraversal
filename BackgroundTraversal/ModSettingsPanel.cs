using System.Globalization;
using SpinCore.UI;
using UnityEngine;

namespace BackgroundTraversal;

public partial class Plugin
{
    private static void CreateModPage()
    {
        CustomPage rootModPage = UIHelper.CreateCustomPage("ModSettings");
        rootModPage.OnPageLoad += RootModPageOnPageLoad;
        
        UIHelper.RegisterMenuInModSettingsRoot($"{TRANSLATION_PREFIX}{nameof(BackgroundTraversal)}", rootModPage);
    }

    private static void RootModPageOnPageLoad(Transform rootModPageTransform)
    {
        CustomGroup modGroup = UIHelper.CreateGroup(rootModPageTransform, nameof(BackgroundTraversal));
        UIHelper.CreateSectionHeader(modGroup, "ModGroupHeader", $"{TRANSLATION_PREFIX}{nameof(BackgroundTraversal)}", false);
        
        UIHelper.CreateButton(modGroup, "OpenRepositoryButton", $"{TRANSLATION_PREFIX}GitHubButtonText", () =>
        {
            Application.OpenURL($"https://github.com/TheBlackParrot/{nameof(BackgroundTraversal)}/releases/latest");
        });
        
        CustomGroup menuBackgroundOffsetGroup = UIHelper.CreateGroup(modGroup, "MenuBackgroundOffsetGroup");
        menuBackgroundOffsetGroup.LayoutDirection = Axis.Horizontal;
        UIHelper.CreateLabel(menuBackgroundOffsetGroup, "MenuBackgroundOffsetLabel", $"{TRANSLATION_PREFIX}{nameof(BackgroundOffset)}");
        CustomInputField menuBackgroundXOffsetInput = UIHelper.CreateInputField(menuBackgroundOffsetGroup,
            "MenuBackgroundXOffsetInput", (_, newValue) =>
            {
                if (!float.TryParse(newValue, out float value))
                {
                    return;
                }

                BackgroundOffset.Value = BackgroundOffset.Value with { x = value };
            });
        CustomInputField menuBackgroundYOffsetInput = UIHelper.CreateInputField(menuBackgroundOffsetGroup,
            "MenuBackgroundYOffsetInput", (_, newValue) =>
            {
                if (!float.TryParse(newValue, out float value))
                {
                    return;
                }

                BackgroundOffset.Value = BackgroundOffset.Value with { y = value };
            });
        CustomInputField menuBackgroundZOffsetInput = UIHelper.CreateInputField(menuBackgroundOffsetGroup,
            "MenuBackgroundZOffsetInput", (_, newValue) =>
            {
                if (!float.TryParse(newValue, out float value))
                {
                    return;
                }

                BackgroundOffset.Value = BackgroundOffset.Value with { z = value };
            });
        menuBackgroundXOffsetInput.InputField.SetText(BackgroundOffset.Value.x.ToString(CultureInfo.CurrentCulture));
        menuBackgroundYOffsetInput.InputField.SetText(BackgroundOffset.Value.y.ToString(CultureInfo.CurrentCulture));
        menuBackgroundZOffsetInput.InputField.SetText(BackgroundOffset.Value.z.ToString(CultureInfo.CurrentCulture));
    }
}