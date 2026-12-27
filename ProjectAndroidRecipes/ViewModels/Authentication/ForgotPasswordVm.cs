using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectAndroidRecipes.Helpers;
using ProjectAndroidRecipes.Models;
using ProjectAndroidRecipes.Services;
using ProjectAndroidRecipes.Views;

namespace ProjectAndroidRecipes.ViewModels
{
    // The app has no way to send email, so the request goes to the admin page. There a new password can be set.
    public partial class ForgotPasswordVm(FireBaseServices data) : ObservableObject
    {
        [ObservableProperty]
        private string _login = string.Empty;
        [ObservableProperty]
        private string _contact = string.Empty;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasError))]
        private string _errorMessage = string.Empty;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsAsking))]
        private bool _isSent;

        public bool HasError => ErrorMessage.Length > 0;
        public bool IsAsking => !IsSent;

        [RelayCommand]
        private async Task Send()
        {
            string login = (Login ?? string.Empty).Trim(), contact = (Contact ?? string.Empty).Trim();
            ErrorMessage = !InputCheck.IsFilled(login) ? "כתבו את שם המשתמש או האימייל שלכם"
                : !InputCheck.IsFilled(contact) ? "כתבו איך אפשר לחזור אליכם"
                : string.Empty;
            if (HasError) return;

            // Doesn't say whether the user exists, so names can't be guessed here.
            var request = new ContentReport
            {
                Reason = ReportReason.Other,
                Details = $"{ContentReport.PasswordRequest}\nמשתמש: {login}\nלחזור אל: {contact}"
            };
            if (!await data.SaveReportAsync(request))
            {
                ErrorMessage = "הבקשה לא נשלחה. בדקו את החיבור לאינטרנט ונסו שוב";
                return;
            }
            Login = Contact = string.Empty;
            IsSent = true;
        }

        [RelayCommand]
        private Task GoBack() => PageNavigation.GoBackAsync();

        [RelayCommand]
        private Task GoToLogin() => PageNavigation.SwitchAccountPageAsync<LoginPage>(PageNavigation.SignIn);
    }
}
