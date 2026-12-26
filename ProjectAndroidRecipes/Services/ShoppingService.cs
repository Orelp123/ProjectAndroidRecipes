using ProjectAndroidRecipes.Helpers;
using ProjectAndroidRecipes.Models;

namespace ProjectAndroidRecipes.Services
{
    // Adds the ingredients of a recipe to the shopping list.
    public class ShoppingService(FireBaseServices data)
    {
        public record Result(int Added, int Skipped, bool Failed);

        // What is already in the pantry or waiting in the list is skipped.
        public async Task<Result> AddRecipeAsync(Recipe recipe)
        {
            try
            {
                var pantry = data.GetPantryItemsAsync(GlobalConst.CollectionPantryItem);
                var list = data.GetShoppingItemsAsync(GlobalConst.CollectionShoppingListItem);
                await Task.WhenAll(pantry, list);
                var have = pantry.Result.Select(i => i.IngredientName)
                    .Concat(list.Result.Where(i => !i.IsChecked).Select(i => i.Name))
                    .Append("מים")
                    .ToList();

                var ingredients = (recipe.Ingredients ?? []).Where(i => !string.IsNullOrWhiteSpace(i.Name)).DistinctBy(i => i.Name).ToList();
                var missing = ingredients.Where(i => !have.Any(h => ShoppingCatalog.IsSameFood(h, i.Name))).ToList();
                var saved = await Task.WhenAll(missing.Select(i => data.SaveShoppingItemAsync(GlobalConst.CollectionShoppingListItem, new ShoppingListItem
                {
                    RecipeId = recipe.Id,
                    Name = i.Name,
                    Quantity = i.Quantity > 0 ? i.Quantity : 1,
                    Unit = i.Unit,
                    Department = ShoppingCatalog.GetDepartment(i.Name)
                })));
                return new Result(saved.Count(s => s), ingredients.Count - missing.Count, saved.Contains(false));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error adding to the shopping list: {ex.Message}");
                return new Result(0, 0, true);
            }
        }
    }
}
