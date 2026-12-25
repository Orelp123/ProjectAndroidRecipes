namespace ProjectAndroidRecipes.Views;

public partial class WelcomePage : ContentPage
{
    public WelcomePage() => InitializeComponent();

    private async void OnSignInClicked(object sender, EventArgs e) => await PageNavigation.GoToAsync(nameof(LoginPage));

    private async void OnGuestContinueClicked(object sender, EventArgs e) => await PageNavigation.GoToAsync(nameof(HomePage));

    private void OnGuestActionClicked(object sender, EventArgs e) => LoginPrompt.IsVisible = true;

    private async void OnPromptSignInClicked(object sender, EventArgs e) => await PageNavigation.GoToAsync(nameof(LoginPage));

    private void OnPromptCancelClicked(object sender, EventArgs e) => LoginPrompt.IsVisible = false;
}
