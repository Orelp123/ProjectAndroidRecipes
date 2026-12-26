using ProjectAndroidRecipes.Helpers;
using ProjectAndroidRecipes.Models;

namespace ProjectAndroidRecipes.Services
{
    // The logged-in user's collections, and the dialogs for naming them and adding a recipe.
    public class CollectionService(FireBaseServices data, UserSession session)
    {
        private const string NewCollectionOption = "+ אוסף חדש";
        private const string SavedMark = "✓ ";
        private const int NameLimit = 30;

        // Throws if the database can't be reached.
        public async Task<List<RecipeCollection>> GetMineAsync()
        {
            string id = session.UserId;
            if (id.Length == 0) return [];
            var all = await data.GetRecipeCollectionsAsync(GlobalConst.CollectionRecipeCollection);
            return all.Where(c => c.OwnerId == id).OrderByDescending(c => c.CreatedAtUtc).ToList();
        }

        public Task<bool> SetRecipesAsync(RecipeCollection collection, List<CollectionRecipe> recipes) =>
            data.UpdateFieldsAsync(GlobalConst.CollectionRecipeCollection, collection.Id, new { Recipes = recipes });

        public Task<bool> RenameAsync(RecipeCollection collection, string name) =>
            data.UpdateFieldsAsync(GlobalConst.CollectionRecipeCollection, collection.Id, new { Name = name });

        public Task<bool> DeleteAsync(RecipeCollection collection) =>
            data.DeleteItemAsync(GlobalConst.CollectionRecipeCollection, collection.Id);

        // Returns null when cancelled. Asks again when the name is already taken.
        public static async Task<string?> AskNameAsync(string title, string accept, IEnumerable<string> takenNames, string current = "")
        {
            var taken = takenNames.ToHashSet(StringComparer.OrdinalIgnoreCase);
            string message = "איך לקרוא לאוסף?";
            while (true)
            {
                string? name = (await Shell.Current.DisplayPromptAsync(title, message, accept, "ביטול",
                    "למשל ארוחות שבת", NameLimit, Keyboard.Text, current))?.Trim();
                if (name == null) return null;
                if (name.Length == 0) message = "הקלידו שם לאוסף";
                else if (taken.Contains(name)) message = "כבר יש לכם אוסף בשם הזה, בחרו שם אחר";
                else return name;
                current = name;
            }
        }

        // Returns the new collection, or null when cancelled or not saved.
        public async Task<RecipeCollection?> CreateAsync(List<RecipeCollection> existing, string? firstRecipeId = null)
        {
            string? name = await AskNameAsync("אוסף חדש", "יצירה", existing.Select(c => c.Name));
            if (name == null) return null;

            var collection = new RecipeCollection { OwnerId = session.UserId, Name = name };
            if (firstRecipeId != null) collection.Recipes.Add(new CollectionRecipe { RecipeId = firstRecipeId });
            if (await data.SaveRecipeCollectionAsync(GlobalConst.CollectionRecipeCollection, collection)) return collection;
            await ShowSaveError();
            return null;
        }

        // Lets people choose a collection for the recipe. Choosing one that already has it takes it out.
        // Returns whether the recipe is saved anywhere now, or null when nothing changed.
        public async Task<bool?> ChooseForRecipeAsync(string recipeId)
        {
            if (!await session.RequireSignInAsync("כדי לשמור מתכונים באוספים")) return null;

            List<RecipeCollection> mine;
            try
            {
                mine = await GetMineAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading collections: {ex.Message}");
                await ShowSaveError();
                return null;
            }

            if (mine.Count == 0) return await CreateAsync(mine, recipeId) == null ? null : true;

            var options = mine.Select(c => (Has(c, recipeId) ? SavedMark : string.Empty) + c.Name).ToList();
            string choice = await Shell.Current.DisplayActionSheetAsync("שמירה לאוסף", "ביטול", null,
                [NewCollectionOption, .. options]);
            if (choice == NewCollectionOption) return await CreateAsync(mine, recipeId) == null ? null : true;

            int index = options.IndexOf(choice);
            if (index < 0) return null;

            var collection = mine[index];
            var recipes = Has(collection, recipeId)
                ? collection.Recipes.Where(r => r.RecipeId != recipeId).ToList()
                : [.. collection.Recipes, new CollectionRecipe { RecipeId = recipeId }];
            if (!await SetRecipesAsync(collection, recipes))
            {
                await ShowSaveError();
                return null;
            }
            collection.Recipes = recipes;
            return mine.Any(c => Has(c, recipeId));
        }

        public static Task ShowSaveError() =>
            Shell.Current.DisplayAlertAsync("השינוי לא נשמר", "בדקו את החיבור לאינטרנט ונסו שוב", "אישור");

        private static bool Has(RecipeCollection collection, string recipeId) =>
            collection.Recipes.Any(r => r.RecipeId == recipeId);
    }
}
