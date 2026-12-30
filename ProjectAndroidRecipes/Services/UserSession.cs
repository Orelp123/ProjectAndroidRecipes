using ProjectAndroidRecipes.Helpers;
using ProjectAndroidRecipes.Models;
using ProjectAndroidRecipes.Views;

namespace ProjectAndroidRecipes.Services
{
    // Remembers who is logged in, also after the app closes. Only the id and name are kept on the phone, encrypted.
    public class UserSession(FireBaseServices data)
    {
        private const string IdKey = "session_user_id";
        private const string NameKey = "session_user_name";

        // Reading the encrypted copy is slow, so it is read once when the app opens.
        public string UserId { get; private set; } = string.Empty;
        public string UserName { get; private set; } = string.Empty;
        public bool IsSignedIn => UserId.Length > 0;

        // Runs before the first page is chosen. Task.Run keeps the wait from blocking itself.
        public void Load() => Task.Run(LoadAsync).GetAwaiter().GetResult();

        private async Task LoadAsync()
        {
            // Older versions kept the login unencrypted. It moves over once, so nobody has to log in again.
            string oldId = Preferences.Default.Get(IdKey, string.Empty);
            if (oldId.Length > 0)
            {
                UserId = oldId;
                UserName = Preferences.Default.Get(NameKey, string.Empty);
                if (!await SaveAsync()) return;
                Preferences.Default.Remove(IdKey);
                Preferences.Default.Remove(NameKey);
                return;
            }

            try
            {
                string id = await SecureStorage.Default.GetAsync(IdKey) ?? string.Empty;
                UserName = await SecureStorage.Default.GetAsync(NameKey) ?? string.Empty;
                UserId = id;
            }
            catch (Exception ex)
            {
                // The key of the phone changed, so the login can't be read anymore.
                System.Diagnostics.Debug.WriteLine($"Error reading the login: {ex.Message}");
                SignOut();
            }
        }

        // If saving fails, the user stays logged in until the app closes.
        public async Task SignInAsync(User user)
        {
            UserId = user.Id;
            UserName = user.UserName ?? string.Empty;
            await SaveAsync();
        }

        private async Task<bool> SaveAsync()
        {
            try
            {
                await SecureStorage.Default.SetAsync(IdKey, UserId);
                await SecureStorage.Default.SetAsync(NameKey, UserName);
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving the login: {ex.Message}");
                return false;
            }
        }

        public void SignOut()
        {
            UserId = UserName = string.Empty;
            Preferences.Default.Remove(IdKey);
            Preferences.Default.Remove(NameKey);
            try
            {
                SecureStorage.Default.Remove(IdKey);
                SecureStorage.Default.Remove(NameKey);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error removing the login: {ex.Message}");
            }
        }

        public async Task AskSignOutAsync()
        {
            if (!await Shell.Current.DisplayAlertAsync("להתנתק?", "כדי לחזור לאוספים ולמתכונים שלכם צריך להתחבר שוב", "התנתקות", "ביטול")) return;
            SignOut();
            await PageNavigation.GoToAsync("WelcomePage");
        }

        // Returns null when nobody is logged in, or when the account was blocked, suspended or deleted.
        // Throws if the database can't be reached.
        public async Task<User?> LoadUserAsync()
        {
            string id = UserId;
            if (id.Length == 0) return null;
            var user = await data.GetUserAsync(GlobalConst.CollectionUsers, id);
            if (user != null && user.CurrentStatus() == UserStatus.Active) return user;
            SignOut();
            return null;
        }

        // Adds the recipe to the ones the user cooked, or takes it out.
        public async Task<bool> SetCookedAsync(string recipeId, bool cooked)
        {
            try
            {
                var user = await LoadUserAsync();
                if (user == null) return false;
                var ids = user.CookedRecipeIds.Where(id => id != recipeId).ToList();
                if (cooked) ids.Add(recipeId);
                return await data.UpdateFieldsAsync(GlobalConst.CollectionUsers, user.Id, new { CookedRecipeIds = ids });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving cooked recipe: {ex.Message}");
                return false;
            }
        }

        // Asks people to log in when an action needs an account.
        public async Task<bool> RequireSignInAsync(string reason)
        {
            if (IsSignedIn) return true;
            if (await Shell.Current.DisplayAlertAsync("צריך להתחבר", reason, "התחברות", "ביטול"))
                await PageNavigation.OpenAsync(PageNavigation.SignIn);
            return false;
        }
    }
}
