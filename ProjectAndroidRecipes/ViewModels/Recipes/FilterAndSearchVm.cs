using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectAndroidRecipes.Helpers;
using ProjectAndroidRecipes.Models;
using ProjectAndroidRecipes.Services;
using ProjectAndroidRecipes.Views;

namespace ProjectAndroidRecipes.ViewModels
{
    // A chip that can be on or off.
    public partial class FilterChip(string name, Action changed) : ObservableObject
    {
        public string Name { get; } = name;
        public string Text => IsOn ? $"✓ {Name}" : Name;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Text))]
        private bool _isOn;

        partial void OnIsOnChanged(bool value) => changed();

        [RelayCommand]
        private void Toggle() => IsOn = !IsOn;
    }

    // Finds recipes by words or by what is at home. Results change right away with every choice.
    public partial class FilterAndSearchVm : ObservableObject
    {
        // The end of the slider means there is no time limit.
        public const double NoTimeLimit = 120;
        private const int TimeStep = 5;

        // Everyone has these, so they don't count as something at home or as something missing.
        private static readonly string[] Basics = ["מים", "מלח"];

        private sealed record Entry(Recipe Recipe, QuizResult Result, HashSet<string> Traits, HashSet<string> Diets, List<string> Ingredients);

        private readonly FireBaseServices data;
        private List<Entry> recipes = [];
        private List<string> pantry = [];
        private bool isResetting;

        [ObservableProperty]
        private string _searchText = string.Empty;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(ByName), nameof(Placeholder))]
        private bool _byPantry;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(ShowsResults))]
        private bool _isFilterOpen;
        [ObservableProperty]
        private double _maxMinutes = NoTimeLimit;
        // Null means every difficulty.
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsAnyDifficulty), nameof(IsEasy), nameof(IsMedium), nameof(IsHard))]
        private RecipeDifficulty? _difficulty;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CountText), nameof(ShowText), nameof(HasNoResults))]
        private List<RecipeListRow> _results = [];
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasNoResults))]
        private bool _isReady;
        [ObservableProperty]
        private bool _isLoading;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasMessage))]
        private string _message = string.Empty;

        public FilterAndSearchVm(FireBaseServices db)
        {
            data = db;
            Diets = DietGuide.All.Select(d => new FilterChip(d, ShowResults)).ToList();
            Cuisines = new[] { Traits.Italian, Traits.Asian, Traits.Israeli }.Select(c => new FilterChip(c, ShowResults)).ToList();
        }

        public List<FilterChip> Diets { get; }
        public List<FilterChip> Cuisines { get; }

        public bool ByName => !ByPantry;
        public bool ShowsResults => !IsFilterOpen;
        public bool IsAnyDifficulty => Difficulty == null;
        public bool IsEasy => Difficulty == RecipeDifficulty.Easy;
        public bool IsMedium => Difficulty == RecipeDifficulty.Medium;
        public bool IsHard => Difficulty == RecipeDifficulty.Hard;
        public bool HasMessage => Message.Length > 0;
        public bool HasNoResults => IsReady && Results.Count == 0;

        private int Minutes => (int)Math.Round(MaxMinutes / TimeStep) * TimeStep;
        private bool HasTimeLimit => Minutes < NoTimeLimit;
        private int FilterCount => Diets.Count(d => d.IsOn) + Cuisines.Count(c => c.IsOn) + (HasTimeLimit ? 1 : 0) + (Difficulty == null ? 0 : 1);

        public bool HasFilters => FilterCount > 0;
        public string FilterText => HasFilters ? $"סינון  ·  {FilterCount}" : "סינון";
        public string TimeText => HasTimeLimit ? $"זמן הכנה: עד {Minutes} דקות" : "זמן הכנה: בלי הגבלה";
        public string Placeholder => ByPantry ? "עוד מצרכים, עם פסיק ביניהם" : "חפשו מתכון או מצרך";
        public string CountText => Results.Count == 1 ? "מתכון אחד" : $"{Results.Count} מתכונים";
        public string ShowText => Results.Count switch
        {
            0 => "אין מתכונים מתאימים",
            1 => "הצגת מתכון אחד",
            var count => $"הצגת {count} מתכונים"
        };
        public string EmptyText => ByPantry && pantry.Count == 0 && TypedIngredients().Count == 0
            ? "המזווה שלכם ריק. הוסיפו אליו מצרכים, או הקלידו כאן מה יש בבית"
            : HasFilters ? "לא נמצאו מתכונים שמתאימים לסינון" : "לא נמצאו מתכונים. נסו מילה אחרת";

        partial void OnSearchTextChanged(string value) => ShowResults();
        partial void OnByPantryChanged(bool value) => ShowResults();
        partial void OnDifficultyChanged(RecipeDifficulty? value) => ShowResults();

        partial void OnMaxMinutesChanged(double oldValue, double newValue)
        {
            // The slider reports every pixel, the results only change every few minutes.
            if (Math.Round(oldValue / TimeStep) != Math.Round(newValue / TimeStep)) ShowResults();
        }

        // Runs every time the page appears, because the pantry and the recipes change on other pages.
        [RelayCommand]
        private async Task Load()
        {
            if (IsLoading) return;
            Message = string.Empty;
            IsLoading = true;
            try
            {
                var saved = data.GetRecipesAsync(GlobalConst.CollectionRecipes);
                var home = data.GetPantryItemsAsync(GlobalConst.CollectionPantryItem);
                await Task.WhenAll(saved, home);
                pantry = home.Result.Select(i => i.IngredientName).Where(n => !string.IsNullOrWhiteSpace(n)).ToList();
                recipes = saved.Result.Where(RecipeMatcher.CanShow).OrderBy(r => r.Title).Select(CreateEntry).ToList();
                IsReady = true;
                ShowResults();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading recipes: {ex.Message}");
                if (!IsReady) Message = "לא הצלחנו לטעון את המתכונים. בדקו את החיבור לאינטרנט ונסו שוב";
            }
            IsLoading = false;
        }

        [RelayCommand]
        private void SearchByName() => ByPantry = false;

        [RelayCommand]
        private void SearchByPantry() => ByPantry = true;

        [RelayCommand]
        private void ToggleFilter() => IsFilterOpen = !IsFilterOpen;

        [RelayCommand]
        private void SelectAnyDifficulty() => Difficulty = null;

        [RelayCommand]
        private void SelectDifficulty(RecipeDifficulty difficulty) => Difficulty = difficulty;

        [RelayCommand]
        private void Reset()
        {
            isResetting = true;
            foreach (var chip in Diets.Concat(Cuisines)) chip.IsOn = false;
            MaxMinutes = NoTimeLimit;
            Difficulty = null;
            isResetting = false;
            ShowResults();
        }

        [RelayCommand]
        private Task OpenRecipe(QuizResult recipe) => Shell.Current.GoToAsync("RecipePage",
            new ShellNavigationQueryParameters { [RecipeVm.RecipeKey] = recipe });

        [RelayCommand]
        private Task OpenPantry() => PageNavigation.GoToAsync("PantryPage");

        private Entry CreateEntry(Recipe recipe) => new(
            recipe,
            new QuizResult(recipe, OpenRecipeCommand),
            RecipeMatcher.GetTraits(recipe),
            DietGuide.GetDiets(recipe),
            (recipe.Ingredients ?? []).Select(i => i.Name)
                .Where(n => !Basics.Any(b => ShoppingCatalog.IsSameFood(b, n)))
                .ToList());

        private void ShowResults()
        {
            if (isResetting) return;
            if (IsReady)
            {
                var filtered = recipes.Where(FitsFilters);
                var found = (ByPantry ? FindByPantry(filtered) : FindByName(filtered)).ToList();
                // The same results stay in place, so coming back from a recipe doesn't lose the scroll position.
                if (!found.Select(Key).SequenceEqual(Results.Select(Key))) Results = found;
            }
            OnPropertyChanged(nameof(HasFilters));
            OnPropertyChanged(nameof(FilterText));
            OnPropertyChanged(nameof(TimeText));
            OnPropertyChanged(nameof(EmptyText));
        }

        private static (string, string) Key(RecipeListRow row) => (row.Recipe.Id, row.Note);

        // Every chosen diet has to fit, but one of the chosen cuisines is enough.
        private bool FitsFilters(Entry entry)
        {
            var cuisines = Cuisines.Where(c => c.IsOn).Select(c => c.Name).ToList();
            return Diets.Where(d => d.IsOn).All(d => entry.Diets.Contains(d.Name))
                && (cuisines.Count == 0 || cuisines.Any(c => entry.Recipe.Category == c || entry.Traits.Contains(c)))
                && (Difficulty == null || entry.Recipe.Difficulty == Difficulty)
                && (!HasTimeLimit || entry.Recipe.PreparationTimeMinutes > 0 && entry.Recipe.PreparationTimeMinutes <= Minutes);
        }

        // Recipes with the words in their name come first, then the ones that only have them in the ingredients.
        private IEnumerable<RecipeListRow> FindByName(IEnumerable<Entry> entries) => entries
            .Select(e => (Entry: e, InTitle: ShoppingCatalog.Contains(e.Recipe.Title, SearchText)))
            .Where(m => m.InTitle || ShoppingCatalog.Contains(
                string.Join(' ', (m.Entry.Recipe.Ingredients ?? []).Select(i => i.Name).Append(m.Entry.Recipe.Title).Append(m.Entry.Recipe.Category)), SearchText))
            .OrderByDescending(m => m.InTitle)
            .Select(m => new RecipeListRow(m.Entry.Result, string.Empty, false));

        // Recipes that miss the fewest ingredients come first. A typed ingredient has to be in the recipe.
        private IEnumerable<RecipeListRow> FindByPantry(IEnumerable<Entry> entries)
        {
            var typed = TypedIngredients();
            return entries
                .Where(e => typed.All(t => e.Ingredients.Any(i => ShoppingCatalog.Contains(i, t))))
                .Select(e => (Entry: e, Have: e.Ingredients.Count(i =>
                    pantry.Any(p => ShoppingCatalog.IsSameFood(p, i)) || typed.Any(t => ShoppingCatalog.Contains(i, t)))))
                .Where(m => m.Have > 0)
                .OrderBy(m => m.Entry.Ingredients.Count - m.Have)
                .ThenByDescending(m => m.Have)
                .Select(m => new RecipeListRow(m.Entry.Result, m.Have == m.Entry.Ingredients.Count
                    ? "✓ יש לכם את כל המצרכים"
                    : $"יש לכם {m.Have} מתוך {m.Entry.Ingredients.Count} מצרכים", false));
        }

        private List<string> TypedIngredients() =>
            (SearchText ?? string.Empty).Split([',', '،', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
    }
}
