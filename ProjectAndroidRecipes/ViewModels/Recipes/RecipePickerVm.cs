using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectAndroidRecipes.Helpers;
using ProjectAndroidRecipes.Models;
using ProjectAndroidRecipes.Services;

namespace ProjectAndroidRecipes.ViewModels
{
    // Chooses which recipes are in a collection. Nothing changes until people save.
    public partial class RecipePickerVm(FireBaseServices data, CollectionService collections) : ObservableObject, IQueryAttributable
    {
        public const string CollectionKey = "Collection";

        private RecipeCollection? collection;
        private List<PickRow> all = [];

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasNoMatch))]
        private List<PickRow> _rows = [];
        [ObservableProperty]
        private string _searchText = string.Empty;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasNoMatch))]
        private bool _isReady;
        [ObservableProperty]
        private bool _isLoading;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasMessage))]
        private string _message = string.Empty;

        public bool HasMessage => Message.Length > 0;
        public bool HasNoMatch => IsReady && Rows.Count == 0;
        public string PickedText => all.Count(r => r.IsPicked) switch
        {
            0 => "בחירת מתכונים",
            1 => "נבחר אחד",
            var count => $"נבחרו {count}"
        };

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (!query.TryGetValue(CollectionKey, out var value)) return;
            collection = value as RecipeCollection;
            LoadCommand.Execute(null);
        }

        partial void OnSearchTextChanged(string value) => ShowMatches();

        [RelayCommand]
        private async Task Load()
        {
            if (collection == null || IsLoading) return;
            Message = string.Empty;
            IsLoading = true;
            try
            {
                var picked = collection.Recipes.Select(r => r.RecipeId).ToHashSet();
                all = (await data.GetRecipesAsync(GlobalConst.CollectionRecipes))
                    .Where(RecipeMatcher.CanShow)
                    .OrderBy(r => r.Title)
                    .Select(r => new PickRow(new QuizResult(r, IgnoreCommand), picked.Contains(r.Id)))
                    .ToList();
                foreach (var row in all) row.PropertyChanged += (_, _) => OnPropertyChanged(nameof(PickedText));
                ShowMatches();
                OnPropertyChanged(nameof(PickedText));
                IsReady = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading recipes: {ex.Message}");
                Message = "לא הצלחנו לטעון את המתכונים. בדקו את החיבור לאינטרנט ונסו שוב";
            }
            IsLoading = false;
        }

        [RelayCommand]
        private async Task Save()
        {
            if (collection == null || !IsReady) return;
            var removed = all.Where(r => !r.IsPicked).Select(r => r.Recipe.Id).ToHashSet();
            var kept = collection.Recipes.Where(r => !removed.Contains(r.RecipeId)).ToList();
            var keptIds = kept.Select(r => r.RecipeId).ToHashSet();
            var added = all.Where(r => r.IsPicked && !keptIds.Contains(r.Recipe.Id))
                .Select(r => new CollectionRecipe { RecipeId = r.Recipe.Id });
            List<CollectionRecipe> recipes = [.. kept, .. added];

            if (!await collections.SetRecipesAsync(collection, recipes))
            {
                await CollectionService.ShowSaveError();
                return;
            }
            collection.Recipes = recipes;
            await Close();
        }

        [RelayCommand]
        private Task Close() => Shell.Current.GoToAsync("..");

        // A row here is chosen, not opened.
        [RelayCommand]
        private void Ignore(QuizResult recipe) { }

        private void ShowMatches()
        {
            string text = (SearchText ?? string.Empty).Trim();
            Rows = text.Length == 0 ? all : all.Where(r => r.Recipe.Title.Contains(text, StringComparison.OrdinalIgnoreCase)).ToList();
        }
    }
}
