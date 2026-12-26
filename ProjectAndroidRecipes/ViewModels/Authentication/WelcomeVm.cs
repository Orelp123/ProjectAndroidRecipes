using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectAndroidRecipes.Helpers;
using ProjectAndroidRecipes.Models;
using ProjectAndroidRecipes.Services;
using ProjectAndroidRecipes.Views;

namespace ProjectAndroidRecipes.ViewModels
{
    public partial class WelcomeVm(FireBaseServices data, CollectionService collections) : ObservableObject
    {
        private const int CardCount = 6;

        [ObservableProperty]
        private List<QuizResult> _recipes = [];

        // Without a connection, the recipes that come with the app are shown.
        [RelayCommand]
        private async Task Load()
        {
            if (Recipes.Count > 0) return;
            List<Recipe> found = [];
            try
            {
                found = (await data.GetRecipesAsync(GlobalConst.CollectionRecipes)).Where(RecipeMatcher.CanShow).ToList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading recipes: {ex.Message}");
            }
            if (found.Count == 0) found = StarterRecipes.All.ToList();
            Recipes = found.OrderBy(_ => Random.Shared.Next()).Take(CardCount).Select(r => new QuizResult(r, OpenRecipeCommand)).ToList();
        }

        [RelayCommand]
        private Task OpenRecipe(QuizResult recipe) => Shell.Current.GoToAsync("RecipePage",
            new ShellNavigationQueryParameters { [RecipeVm.RecipeKey] = recipe });

        // Asks to log in first, and says why.
        [RelayCommand]
        private async Task Save(QuizResult recipe)
        {
            if (await collections.ChooseForRecipeAsync(recipe.Id) is { } saved) recipe.IsSaved = saved;
        }

        [RelayCommand]
        private Task GoToLogin() => PageNavigation.OpenAsync(PageNavigation.SignIn);
    }
}
