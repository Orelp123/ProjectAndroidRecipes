using System.Text.RegularExpressions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectAndroidRecipes.Helpers;
using ProjectAndroidRecipes.Models;
using ProjectAndroidRecipes.Services;
using ProjectAndroidRecipes.Views;

namespace ProjectAndroidRecipes.ViewModels
{
    public partial class RegisterVm(FireBaseServices data, UserSession session) : ObservableObject
    {
        public const int MinPasswordLength = 8;

        [ObservableProperty]
        private string _name = string.Empty;
        [ObservableProperty]
        private string _password = string.Empty;
        [ObservableProperty]
        private string _email = string.Empty;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasError))]
        private string _errorMessage = string.Empty;

        public bool HasError => ErrorMessage.Length > 0;

        [RelayCommand]
        private Task GoBack() => PageNavigation.GoBackAsync();

        [RelayCommand]
        private Task GoToLogin() => PageNavigation.SwitchAccountPageAsync<LoginPage>(PageNavigation.SignIn);

        [RelayCommand]
        private void Clear() => Name = Email = Password = ErrorMessage = string.Empty;

        [RelayCommand]
        private async Task AddUser()
        {
            string name = (Name ?? string.Empty).Trim(), email = (Email ?? string.Empty).Trim();
            ErrorMessage = FindMistake(name, email, Password ?? string.Empty);
            if (HasError) return;
            if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
            {
                ErrorMessage = "אין חיבור לאינטרנט";
                return;
            }

            try
            {
                var users = await data.GetUsersAsync(GlobalConst.CollectionUsers);
                if (users.Any(u => IsSame(u.UserName, name))) ErrorMessage = "שם המשתמש כבר תפוס, בחרו שם אחר";
                else if (users.Any(u => IsSame(u.Email, email))) ErrorMessage = "כבר יש חשבון עם האימייל הזה, אפשר להתחבר אליו";
                if (HasError) return;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error checking users: {ex.Message}");
                ErrorMessage = "לא הצלחנו להשלים את ההרשמה, נסו שוב";
                return;
            }

            var user = new User { UserName = name, Password = Password!, Email = email };
            if (!await data.SaveAsync(GlobalConst.CollectionUsers, user))
            {
                ErrorMessage = "לא הצלחנו להשלים את ההרשמה, נסו שוב";
                return;
            }
            session.SignIn(user);
            Clear();
            await PageNavigation.FinishSignInAsync();
        }

        private static string FindMistake(string name, string email, string password) =>
            name.Length == 0 ? "בחרו שם משתמש"
            : !EmailPattern().IsMatch(email) ? "כתובת האימייל לא תקינה, למשל name@example.com"
            : password.Length < MinPasswordLength ? $"הסיסמה צריכה להיות באורך {MinPasswordLength} תווים לפחות"
            : string.Empty;

        private static bool IsSame(string? a, string b) => string.Equals(a?.Trim(), b, StringComparison.OrdinalIgnoreCase);

        [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
        private static partial Regex EmailPattern();
    }
}
