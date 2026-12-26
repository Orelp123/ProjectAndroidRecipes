using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectAndroidRecipes.Services;

namespace ProjectAndroidRecipes.ViewModels
{
    // Shows the recipe that was passed to the page.
    public partial class RecipeVm(UserSession session, CollectionService collections) : ObservableObject, IQueryAttributable
    {
        public const string RecipeKey = "Recipe";

        [ObservableProperty]
        private QuizResult? _recipe;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CookedText))]
        private bool _isCooked;

        public string CookedText => IsCooked ? "✓ בישלתי את זה" : "בישלתי את זה";

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (!query.TryGetValue(RecipeKey, out var value)) return;
            Recipe = value as QuizResult;
            LoadMarksCommand.Execute(null);
        }

        // Without a connection the recipe still opens, only the marks are missing.
        [RelayCommand]
        private async Task LoadMarks()
        {
            if (Recipe == null || !session.IsSignedIn) return;
            try
            {
                var user = session.LoadUserAsync();
                var mine = collections.GetMineAsync();
                await Task.WhenAll(user, mine);
                IsCooked = user.Result?.CookedRecipeIds.Contains(Recipe.Id) == true;
                Recipe.IsSaved = mine.Result.Any(c => c.Recipes.Any(r => r.RecipeId == Recipe.Id));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading marks: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task SaveToCollection()
        {
            if (Recipe != null && await collections.ChooseForRecipeAsync(Recipe.Id) is { } saved) Recipe.IsSaved = saved;
        }

        [RelayCommand]
        private async Task ToggleCooked()
        {
            if (Recipe == null || !await session.RequireSignInAsync("כדי לשמור מה בישלתם")) return;
            if (await session.SetCookedAsync(Recipe.Id, !IsCooked)) IsCooked = !IsCooked;
            else await CollectionService.ShowSaveError();
        }

        [RelayCommand]
        private Task Close() => Shell.Current.GoToAsync("..");
    }
}
