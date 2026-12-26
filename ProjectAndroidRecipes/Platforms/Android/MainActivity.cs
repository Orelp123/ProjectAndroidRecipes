using Android.App;
using Android.Content.PM;
using Android.OS;
using AndroidX.Core.View;

namespace ProjectAndroidRecipes;

[Activity(
    Theme = "@style/Maui.SplashTheme",
    MainLauncher = true,
    LaunchMode = LaunchMode.SingleTop,
    ConfigurationChanges = ConfigChanges.ScreenSize |
                           ConfigChanges.Orientation |
                           ConfigChanges.UiMode |
                           ConfigChanges.ScreenLayout |
                           ConfigChanges.SmallestScreenSize |
                           ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        if (FindViewById(Android.Resource.Id.Content) is { } content)
            ViewCompat.SetOnApplyWindowInsetsListener(content, new KeyboardSpace());
    }

    // New Android versions draw the app behind the keyboard. This makes the page end above it,
    // so the title, the field being typed in and the buttons can all be reached.
    private class KeyboardSpace : Java.Lang.Object, IOnApplyWindowInsetsListener
    {
        public WindowInsetsCompat? OnApplyWindowInsets(Android.Views.View? view, WindowInsetsCompat? insets)
        {
            int height = insets?.GetInsets(WindowInsetsCompat.Type.Ime())?.Bottom ?? 0;
            view?.SetPadding(0, 0, 0, height);
            return insets;
        }
    }
}
