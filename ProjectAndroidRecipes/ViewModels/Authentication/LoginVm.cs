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

            if (string.IsNullOrWhiteSpace(UserName) || string.IsNullOrEmpty(Password))
            {
                ErrorMessage = "הקלד שם משתמש וסיסמה";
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
                ErrorMessage = "לא הצלחנו להתחבר, נסה שוב";
                return;
            }

            if (user == null)
            {
                ErrorMessage = "שם המשתמש או הסיסמה שגויים";
                return;
            }
            if (user.Status == UserStatus.Blocked)
            {
                ErrorMessage = "החשבון נחסם";
                return;
            }

            session.SignIn(user);
            Clear();
            await Shell.Current.DisplayAlertAsync("התחברת בהצלחה", $"שלום {user.UserName}", "אישור");
            await PageNavigation.GoToAsync("HomePage");
        }

        [RelayCommand]
        private void Clear() => UserName = Password = ErrorMessage = string.Empty;

        [RelayCommand]
        private Task GoToRegister() => PageNavigation.GoToAsync("RegisterPage");

        [RelayCommand]
        private Task GoToForgotPassword() => PageNavigation.GoToAsync("ForgotPasswordPage");
    }
}
