using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectAndroidRecipes.Helpers;
using ProjectAndroidRecipes.Models;
using ProjectAndroidRecipes.Services;
using ProjectAndroidRecipes.Views;

namespace ProjectAndroidRecipes.ViewModels
{
    public partial class LoginVm : ObservableObject
    {
        private readonly FireBaseServices data;
        private readonly UserSession session;

        [ObservableProperty]
        private string _userName = string.Empty;
        [ObservableProperty]
        private string _password = string.Empty;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasError))]
        private string _errorMessage = string.Empty;

        public LoginVm(FireBaseServices db, UserSession userSession)
        {
            data = db;
            session = userSession;
        }

        public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

        [RelayCommand]
        private async Task Login()
        {
            ErrorMessage = string.Empty;

            if (!InputCheck.IsFilled(UserName) || string.IsNullOrEmpty(Password))
            {
                ErrorMessage = "הקלידו שם משתמש וסיסמה";
                return;
            }
            if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
            {
                ErrorMessage = "אין חיבור לאינטרנט";
                return;
            }

            User? user;
            try
            {
                user = await data.GetUserByLoginAsync(GlobalConst.CollectionUsers, UserName, Password);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error logging in: {ex.Message}");
                ErrorMessage = "לא הצלחנו להתחבר, נסו שוב";
                return;
            }

            if (user == null)
            {
                ErrorMessage = "שם המשתמש או הסיסמה שגויים";
                return;
            }
            if (user.CurrentStatus() != UserStatus.Active)
            {
                ErrorMessage = user.Status == UserStatus.Suspended && user.SuspendedUntilUtc is { } until
                    ? $"החשבון מושעה עד {until.ToLocalTime():d.M.yyyy}"
                    : "החשבון נחסם";
                return;
            }

            await session.SignInAsync(user);
            Clear();
            await PageNavigation.FinishSignInAsync();
        }

        [RelayCommand]
        private Task GoBack() => PageNavigation.GoBackAsync();

        [RelayCommand]
        private void Clear() => UserName = Password = ErrorMessage = string.Empty;

        [RelayCommand]
        private Task GoToRegister() => PageNavigation.SwitchAccountPageAsync<RegisterPage>(PageNavigation.SignUp);

        [RelayCommand]
        private Task GoToForgotPassword() => PageNavigation.SwitchAccountPageAsync<ForgotPasswordPage>(PageNavigation.ResetPassword);
    }
}
