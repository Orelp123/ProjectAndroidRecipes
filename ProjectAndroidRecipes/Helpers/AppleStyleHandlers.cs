#if ANDROID
using Android.Content.Res;
using Microsoft.Maui.Handlers;
using AColor = Android.Graphics.Color;
#endif

namespace ProjectAndroidRecipes.Helpers;

/// <summary>
/// Appearance only: removes the Material underline from text fields and gives
/// switches a neutral track when they are off. No behavior is changed.
/// </summary>
public static class AppleStyleHandlers
{
    public static void Apply()
    {
#if ANDROID
        EntryHandler.Mapper.AppendToMapping("AppleField", (handler, _) => ClearField(handler.PlatformView));
        EditorHandler.Mapper.AppendToMapping("AppleField", (handler, _) => ClearField(handler.PlatformView));
        PickerHandler.Mapper.AppendToMapping("AppleField", (handler, _) => ClearField(handler.PlatformView));

        SwitchHandler.Mapper.AppendToMapping(nameof(ISwitch.TrackColor), (handler, _) =>
        {
            int[][] states = [[Android.Resource.Attribute.StateChecked], []];
            int[] colors = [AColor.ParseColor("#34C759").ToArgb(), AColor.ParseColor("#52787880").ToArgb()];
            handler.PlatformView.TrackDrawable?.SetTintList(new ColorStateList(states, colors));
        });
#endif
    }

#if ANDROID
    private static void ClearField(Android.Views.View? view)
    {
        if (view is null) return;
        view.BackgroundTintList = ColorStateList.ValueOf(AColor.Transparent);
        view.SetPadding(0, view.PaddingTop, 0, view.PaddingBottom);
    }
#endif
}
