namespace ProjectAndroidRecipes.Views;

public partial class ForgotPasswordPage : ContentPage
{
    public ForgotPasswordPage() => InitializeComponent();

    private async void OnBackClicked(object sender, EventArgs e) => await PageNavigation.GoToAsync(nameof(LoginPage));
    private async void OnLoginClicked(object sender, EventArgs e) => await PageNavigation.GoToAsync(nameof(LoginPage));

    private async void OnSendCodeClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(EmailEntry.Text) || !EmailEntry.Text.Contains('@'))
        {
            await DisplayAlert("אימייל לא תקין", "הזינו כתובת אימייל תקינה.", "אישור");
            return;
        }
        await DisplayAlert("שליחת קוד", "שליחת קוד אימות תופעל לאחר חיבור לשירות האימייל.", "אישור");
    }

    private async void OnResetPasswordClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(VerificationCodeEntry.Text) || (NewPasswordEntry.Text?.Length ?? 0) < 8 ||
            NewPasswordEntry.Text != ConfirmPasswordEntry.Text)
        {
            await DisplayAlert("בדקו את הפרטים", "הזינו קוד אימות וסיסמה חדשה תקינה וזהה בשני השדות.", "אישור");
            return;
        }
        await DisplayAlert("איפוס סיסמה", "עדכון הסיסמה יופעל לאחר חיבור לשירות החשבונות.", "אישור");
    }
}
