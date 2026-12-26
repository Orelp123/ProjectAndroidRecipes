using ProjectAndroidRecipes.Helpers;
using ProjectAndroidRecipes.Models;
using ProjectAndroidRecipes.Views;

namespace ProjectAndroidRecipes.Services
{
    // Remembers who is logged in, also after the app closes. Only the id and name are kept on the phone.
    public class UserSession(FireBaseServices data)
    {
        private const string IdKey = "session_user_id";
        private const string NameKey = "session_user_name";

        public string UserId => Preferences.Default.Get(IdKey, string.Empty);
        public string UserName => Preferences.Default.Get(NameKey, string.Empty);
        public bool IsSignedIn => UserId.Length > 0;
        public static bool HasSavedUser => Preferences.Default.ContainsKey(IdKey);

        public void SignIn(User user)
        {
            Preferences.Default.Set(IdKey, user.Id);
            Preferences.Default.Set(NameKey, user.UserName ?? string.Empty);
        }

        public void SignOut()
        {
            Preferences.Default.Remove(IdKey);
            Preferences.Default.Remove(NameKey);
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
