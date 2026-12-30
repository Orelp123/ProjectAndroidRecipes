using Microsoft.Maui.Controls.PlatformConfiguration.AndroidSpecific;
namespace ProjectAndroidRecipes;

public partial class App : Microsoft.Maui.Controls.Application
{
    private readonly Services.UserSession session;

    public App(Services.UserSession userSession)
    {
        InitializeComponent();
        session = userSession;
        session.Load();
        Helpers.AppPreferences.ApplyTheme();
        // The keyboard makes the page shorter instead of pushing the title and the buttons off the screen.
        On<Microsoft.Maui.Controls.PlatformConfiguration.Android>().UseWindowSoftInputModeAdjust(WindowSoftInputModeAdjust.Resize);
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell(session));
    }
}
