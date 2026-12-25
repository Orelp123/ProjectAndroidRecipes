namespace ProjectAndroidRecipes.Views;

public partial class SettingsPage : ContentPage
{
    public SettingsPage() => InitializeComponent();

    private async void OnSignOutClicked(object sender, EventArgs e)
    {
        var confirm = await DisplayAlert("התנתקות", "להתנתק ולחזור למסך הפתיחה?", "התנתק", "ביטול");
        if (confirm) await PageNavigation.GoToAsync(nameof(WelcomePage));
    }
}
