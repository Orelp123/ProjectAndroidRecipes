namespace ProjectAndroidRecipes.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage() => InitializeComponent();

    private async void OnBackClicked(object sender, EventArgs e) => await PageNavigation.GoToAsync(nameof(WelcomePage));
    private async void OnForgotPasswordClicked(object sender, EventArgs e) => await PageNavigation.GoToAsync(nameof(ForgotPasswordPage));
    private async void OnRegisterClicked(object sender, EventArgs e) => await PageNavigation.GoToAsync(nameof(RegisterPage));
    private void OnClearClicked(object sender, EventArgs e) { UsernameEntry.Text = string.Empty; PasswordEntry.Text = string.Empty; }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(UsernameEntry.Text) || string.IsNullOrWhiteSpace(PasswordEntry.Text))
        {
            await DisplayAlert("פרטים חסרים", "יש להזין שם משתמש וסיסמה.", "אישור");
            return;
        }

        await PageNavigation.GoToAsync(nameof(HomePage));
    }
}
