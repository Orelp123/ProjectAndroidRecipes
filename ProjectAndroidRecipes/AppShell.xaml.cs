using ProjectAndroidRecipes.Views;

namespace ProjectAndroidRecipes;

public partial class AppShell : Shell
{
    public AppShell(Services.UserSession session)
    {
        InitializeComponent();
        PageNavigation.RegisterRoutes();

        // Someone who is already logged in starts at the home page.
        if (session.IsSignedIn) CurrentItem = Items.First(i => i.Route == "HomePage");
    }

    protected override void OnNavigating(ShellNavigatingEventArgs args)
    {
        base.OnNavigating(args);
        HideKeyboard();
    }

    // Otherwise it stays open over the next page.
    private static void HideKeyboard()
    {
#if ANDROID
        if (Platform.CurrentActivity is { CurrentFocus: { } view } activity &&
            activity.GetSystemService(Android.Content.Context.InputMethodService) is Android.Views.InputMethods.InputMethodManager keyboard)
            keyboard.HideSoftInputFromWindow(view.WindowToken, Android.Views.InputMethods.HideSoftInputFlags.None);
#endif
    }

    // On a page of the menu, Android's back button leads to the home page instead of closing the app.
    protected override bool OnBackButtonPressed()
    {
        if (FlyoutIsPresented || PageNavigation.IsPushed) return base.OnBackButtonPressed();
        if (CurrentPage?.SendBackButtonPressed() == true) return true;
        if (PageNavigation.ParentRoute is not { } parent) return base.OnBackButtonPressed();
        Dispatcher.DispatchAsync(() => PageNavigation.GoToAsync(parent));
        return true;
    }
}
