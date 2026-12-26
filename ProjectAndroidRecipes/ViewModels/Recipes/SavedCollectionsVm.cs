using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectAndroidRecipes.Helpers;
using ProjectAndroidRecipes.Models;
using ProjectAndroidRecipes.Services;
using ProjectAndroidRecipes.Views;

namespace ProjectAndroidRecipes.ViewModels
{
    public partial class SavedCollectionsVm(FireBaseServices data, UserSession session, CollectionService collectionService) : ObservableObject
    {
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsEmpty))]
        private List<CollectionTile> _collections = [];
        [ObservableProperty]
        private bool _isSignedOut;
        // The user's collections were loaded, so new ones can be added.
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsEmpty))]
        private bool _isReady;
        [ObservableProperty]
        private bool _isLoading;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasMessage))]
        private string _message = string.Empty;

        private string loadedFor = string.Empty;

        public bool IsEmpty => IsReady && Collections.Count == 0;
        public bool HasMessage => Message.Length > 0;

        // Runs every time the page appears, because recipes are also saved from other pages.
        [RelayCommand]
        private async Task Load()
        {
            Message = string.Empty;
            IsSignedOut = !session.IsSignedIn;
            if (loadedFor != session.UserId)
            {
                loadedFor = session.UserId;
                IsReady = false;
                Collections = [];
            }
            if (IsSignedOut) return;

            IsLoading = !IsReady;
            try
            {
                var mine = collectionService.GetMineAsync();
                var recipes = data.GetRecipesAsync(GlobalConst.CollectionRecipes);
                await Task.WhenAll(mine, recipes);
                var byId = recipes.Result.ToDictionary(r => r.Id, r => new QuizResult(r, OpenNothingCommand));
                Collections = mine.Result.Select(c => new CollectionTile(c, FindRecipes(c, byId), OpenCommand)).ToList();
                IsReady = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading collections: {ex.Message}");
                if (!IsReady) Message = "לא הצלחנו לטעון את האוספים. בדקו את החיבור לאינטרנט ונסו שוב";
            }
            IsLoading = false;
        }

        [RelayCommand]
        private async Task Create()
        {
            var created = await collectionService.CreateAsync(Collections.Select(t => t.Collection).ToList());
            if (created != null) await Open(new CollectionTile(created, [], OpenCommand));
        }

        [RelayCommand]
        private Task Open(CollectionTile tile) => Shell.Current.GoToAsync("RecipeListPage", new ShellNavigationQueryParameters
        {
            [RecipeListVm.KindKey] = RecipeListKind.Collection,
            [RecipeListVm.CollectionKey] = tile.Collection
        });

        [RelayCommand]
        private Task GoToLogin() => PageNavigation.OpenAsync(PageNavigation.SignIn);

        // Recipes on a tile are only a picture. The tile itself opens the collection.
        [RelayCommand]
        private void OpenNothing(QuizResult recipe) { }

        // Newest first. A recipe that was deleted from the app is skipped.
        public static List<QuizResult> FindRecipes(RecipeCollection collection, Dictionary<string, QuizResult> byId) =>
            collection.Recipes
                .OrderByDescending(r => r.AddedAtUtc)
                .Select(r => byId.GetValueOrDefault(r.RecipeId))
                .OfType<QuizResult>()
                .ToList();
    }
}
