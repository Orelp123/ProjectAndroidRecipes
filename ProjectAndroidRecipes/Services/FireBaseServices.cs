using Firebase.Database;
using Firebase.Database.Query;
using ProjectAndroidRecipes.Helpers;
using ProjectAndroidRecipes.Models;

namespace ProjectAndroidRecipes.Services
{
    public class FireBaseServices
    {
        private readonly FirebaseClient _firebaseClient;

        public FireBaseServices()
        {
            _firebaseClient = new FirebaseClient(GlobalConst.FirebaseDatabaseUrl);
        }

        public async Task<bool> SaveAsync(string cName, User obj)
        {
            try
            {
                var result = await _firebaseClient.Child(cName).PostAsync(obj);
                obj.Id = result.Key;
                await _firebaseClient.Child(cName).Child(obj.Id).PutAsync(obj);
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving to Firebase: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> SaveRecipeAsync(string cName, Recipe obj)
        {
            try
            {
                var result = await _firebaseClient.Child(cName).PostAsync(obj);
                obj.Id = result.Key;
                await _firebaseClient.Child(cName).Child(obj.Id).PutAsync(obj);
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving to Firebase: {ex.Message}");
                return false;
            }
        }


        // Returns null when no user matches. Throws if the database can't be reached,
        // so the caller can tell a wrong password from a connection problem.
        public async Task<User?> GetUserByLoginAsync(string cName, string userNameOrEmail, string password)
        {
            string login = userNameOrEmail.Trim();
            var allItems = await _firebaseClient.Child(cName).OnceAsync<User>();
            var target = allItems.FirstOrDefault(e =>
                e.Object.Password == password &&
                (string.Equals(e.Object.UserName?.Trim(), login, StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(e.Object.Email?.Trim(), login, StringComparison.OrdinalIgnoreCase)));
            if (target == null) return null;

            target.Object.Id = target.Key;
            return target.Object;
        }

        public async Task<User> GetUserByPasswordAsync(string cName, string value)
        {
            try
            {
                var allItems = await _firebaseClient.Child(cName).OnceAsync<User>();
                var target = allItems.FirstOrDefault(e => e.Object.Password == value);
                if (target == null) return null;

                target.Object.Id = target.Key;
                return target.Object;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
                return null;
            }
        }
    }
}
