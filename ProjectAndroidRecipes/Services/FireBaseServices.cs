using Firebase.Database;
using Firebase.Database.Query;
using ProjectAndroidRecipes.Helpers;
using ProjectAndroidRecipes.Models;

namespace ProjectAndroidRecipes.Services
{
    public class FireBaseServices
    {
        private readonly FirebaseClient _firebaseClient;

        // Grows when a recipe is added, changed or deleted, so open pages know to load again.
        public int RecipesVersion { get; private set; }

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
                RecipesVersion++;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving to Firebase: {ex.Message}");
                return false;
            }
            // The recipe is already saved. The id is read from its key, so failing here must not
            // report an error, or people would save the same recipe twice.
            await UpdateFieldsAsync(cName, obj.Id, new { obj.Id });
            return true;
        }

        public async Task<bool> UpdateRecipeAsync(string id, object fields)
        {
            if (!await UpdateFieldsAsync(GlobalConst.CollectionRecipes, id, fields)) return false;
            RecipesVersion++;
            return true;
        }

        public async Task<bool> DeleteRecipeAsync(string id)
        {
            if (!await DeleteItemAsync(GlobalConst.CollectionRecipes, id)) return false;
            RecipesVersion++;
            return true;
        }

        // Reads the saved number first, so a recipe that was deleted isn't created again.
        public async Task AddViewAsync(string id)
        {
            if (string.IsNullOrEmpty(id)) return;
            try
            {
                var recipe = _firebaseClient.Child(GlobalConst.CollectionRecipes).Child(id);
                if (await recipe.Child(nameof(Recipe.Title)).OnceSingleAsync<string>() == null) return;
                int? views = await recipe.Child(nameof(Recipe.ViewCount)).OnceSingleAsync<int?>();
                await recipe.PatchAsync(new { ViewCount = (views ?? 0) + 1 });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error counting a view: {ex.Message}");
            }
        }

        // Throws if the database can't be reached, so an error isn't shown as an empty list.
        public async Task<List<ShoppingListItem>> GetShoppingItemsAsync(string cName)
        {
            var allItems = await _firebaseClient.Child(cName).OnceAsync<ShoppingListItem>();
            return allItems.Select(e =>
            {
                e.Object.Id = e.Key;
                return e.Object;
            }).ToList();
        }

        public async Task<bool> SaveShoppingItemAsync(string cName, ShoppingListItem obj)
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

        public async Task<bool> UpdateShoppingItemAsync(string cName, ShoppingListItem obj)
        {
            try
            {
                await _firebaseClient.Child(cName).Child(obj.Id).PutAsync(obj);
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating Firebase: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteItemAsync(string cName, string id)
        {
            // An empty id would point at the whole collection.
            if (string.IsNullOrEmpty(id)) return false;
            try
            {
                await _firebaseClient.Child(cName).Child(id).DeleteAsync();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error deleting from Firebase: {ex.Message}");
                return false;
            }
        }

        // Throws if the database can't be reached.
        public async Task<List<Recipe>> GetRecipesAsync(string cName)
        {
            var allItems = await _firebaseClient.Child(cName).OnceAsync<Recipe>();
            return allItems.Select(e =>
            {
                e.Object.Id = e.Key;
                return e.Object;
            }).ToList();
        }

        // Throws if the database can't be reached, so an error isn't shown as an empty pantry.
        public async Task<List<PantryItem>> GetPantryItemsAsync(string cName)
        {
            var allItems = await _firebaseClient.Child(cName).OnceAsync<PantryItem>();
            return allItems.Select(e =>
            {
                e.Object.Id = e.Key;
                return e.Object;
            }).ToList();
        }

        public async Task<bool> SavePantryItemAsync(string cName, PantryItem obj)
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

        // Throws if the database can't be reached. Passwords are left out, the admin page doesn't need them.
        public async Task<List<User>> GetUsersAsync(string cName)
        {
            var allItems = await _firebaseClient.Child(cName).OnceAsync<User>();
            return allItems.Select(e =>
            {
                e.Object.Id = e.Key;
                e.Object.Password = string.Empty;
                return e.Object;
            }).ToList();
        }

        // Returns null when the user doesn't exist. Throws if the database can't be reached.
        public async Task<User?> GetUserAsync(string cName, string id)
        {
            var user = await _firebaseClient.Child(cName).Child(id).OnceSingleAsync<User>();
            if (user == null) return null;
            user.Id = id;
            user.Password = string.Empty;
            return user;
        }

        // Throws if the database can't be reached.
        public async Task<List<RecipeCollection>> GetRecipeCollectionsAsync(string cName)
        {
            var allItems = await _firebaseClient.Child(cName).OnceAsync<RecipeCollection>();
            return allItems.Select(e =>
            {
                e.Object.Id = e.Key;
                return e.Object;
            }).ToList();
        }

        public async Task<bool> SaveRecipeCollectionAsync(string cName, RecipeCollection obj)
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

        // Throws if the database can't be reached.
        public async Task<List<ContentReport>> GetReportsAsync(string cName)
        {
            var allItems = await _firebaseClient.Child(cName).OnceAsync<ContentReport>();
            return allItems.Select(e =>
            {
                e.Object.Id = e.Key;
                return e.Object;
            }).ToList();
        }

        public async Task<bool> SaveReportAsync(ContentReport obj)
        {
            try
            {
                obj.Id = (await _firebaseClient.Child(GlobalConst.CollectionContentReport).PostAsync(obj)).Key;
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving to Firebase: {ex.Message}");
                return false;
            }
        }

        // Throws if the database can't be reached.
        public async Task<List<Notification>> GetNotificationsAsync(string cName)
        {
            var allItems = await _firebaseClient.Child(cName).OnceAsync<Notification>();
            return allItems.Select(e =>
            {
                e.Object.Id = e.Key;
                return e.Object;
            }).ToList();
        }

        // Returns null when no settings were saved yet. Throws if the database can't be reached.
        public async Task<AppSettings?> GetAppSettingsAsync(string cName) =>
            await _firebaseClient.Child(cName).OnceSingleAsync<AppSettings>();

        public async Task<bool> SaveAppSettingsAsync(string cName, AppSettings obj)
        {
            try
            {
                await _firebaseClient.Child(cName).PutAsync(obj);
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving to Firebase: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> SaveNotificationAsync(string cName, Notification obj)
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

        // Changes only the given fields and keeps the rest of the record.
        public async Task<bool> UpdateFieldsAsync(string cName, string id, object fields)
        {
            // An empty id would point at the whole collection.
            if (string.IsNullOrEmpty(id)) return false;
            try
            {
                await _firebaseClient.Child(cName).Child(id).PatchAsync(fields);
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating Firebase: {ex.Message}");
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
