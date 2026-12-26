using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectAndroidRecipes.Helpers;
using ProjectAndroidRecipes.Services;

namespace ProjectAndroidRecipes.ViewModels
{
    // One place in the feed. The same recipe can come back later, so each place is its own object.
    public class FeedCard(QuizResult recipe)
    {
        public QuizResult Recipe { get; } = recipe;
    }

    public partial class HomeVm : ObservableObject
    {
        private const int BatchSize = 8;
        // A recipe can't come back within this many cards, even when a new round starts.
        private const int RepeatGap = 6;

        private readonly FireBaseServices data;
        private readonly CollectionService collections;
        private List<QuizResult> recipes = [];
        private readonly Queue<QuizResult> upcoming = new();
        private bool isAdding;

        // An endless feed: every recipe appears once in random order, then a new round begins.
        [ObservableProperty]
        private ObservableCollection<FeedCard> _feed = [];
        [ObservableProperty]
        private bool _isLoading;
        [ObservableProperty]
        private bool _isRefreshing;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasMessage))]
        private string _message = string.Empty;

        public HomeVm(FireBaseServices db, CollectionService collectionService)
        {
            data = db;
            collections = collectionService;
        }

        public bool HasMessage => Message.Length > 0;

        [RelayCommand]
        private Task StartQuiz() => Shell.Current.GoToAsync("RecipeQuizPage");

        [RelayCommand]
        private Task OpenRecipe(QuizResult recipe) => Shell.Current.GoToAsync("RecipePage",
            new ShellNavigationQueryParameters { [RecipeVm.RecipeKey] = recipe });

        [RelayCommand]
        private async Task SaveToCollection(QuizResult recipe)
        {
            if (await collections.ChooseForRecipeAsync(recipe.Id) is { } saved) recipe.IsSaved = saved;
        }

        // Runs when the page appears. Coming back from a recipe keeps the feed where it was.
        [RelayCommand]
        private async Task Load()
        {
            if (Feed.Count > 0)
            {
                await MarkSaved();
                return;
            }
            Message = string.Empty;
            IsLoading = true;
            await LoadRecipes();
            IsLoading = false;
            await MarkSaved();
        }

        // Pulling down brings new recipes and a new order.
        [RelayCommand]
        private async Task Refresh()
        {
            await LoadRecipes();
            IsRefreshing = false;
            await MarkSaved();
        }

        // Runs while the list is scrolling. New cards make the list ask again, so only one batch
        // is added at a time, and only after the scroll event has ended.
        [RelayCommand]
        private async Task LoadMore()
        {
            if (isAdding || recipes.Count == 0) return;
            isAdding = true;
            try
            {
                await Task.Yield();
                AddCards(Feed);
            }
            finally
            {
                isAdding = false;
            }
        }

        private void AddCards(ObservableCollection<FeedCard> cards)
        {
            for (int i = 0; i < BatchSize; i++)
            {
                if (upcoming.Count == 0) StartRound(cards);
                cards.Add(new FeedCard(upcoming.Dequeue()));
            }
        }

        private async Task LoadRecipes()
        {
            try
            {
                var saved = await data.GetRecipesAsync(GlobalConst.CollectionRecipes);
                recipes = saved.Where(RecipeMatcher.CanShow).Select(r => new QuizResult(r, OpenRecipeCommand)).ToList();
                upcoming.Clear();
                ObservableCollection<FeedCard> cards = [];
                if (recipes.Count > 0) AddCards(cards);
                Feed = cards;
                Message = recipes.Count == 0 ? "עדיין אין מתכונים, הוסיפו את הראשון" : string.Empty;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading recipes: {ex.Message}");
                if (Feed.Count == 0) Message = "לא הצלחנו לטעון את המתכונים. בדקו את החיבור לאינטרנט ונסו שוב";
                else await Shell.Current.DisplayAlertAsync("הרענון נכשל", "בדקו את החיבור לאינטרנט ונסו שוב", "אישור");
            }
        }

        // Fills the bookmarks. Without a connection they simply stay as they are.
        private async Task MarkSaved()
        {
            try
            {
                var ids = (await collections.GetMineAsync()).SelectMany(c => c.Recipes).Select(r => r.RecipeId).ToHashSet();
                foreach (var recipe in recipes) recipe.IsSaved = ids.Contains(recipe.Id);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading collections: {ex.Message}");
            }
        }

        private void StartRound(ObservableCollection<FeedCard> cards)
        {
            var recent = cards.TakeLast(Math.Min(RepeatGap, recipes.Count - 1)).Select(c => c.Recipe).ToHashSet();
            var order = recipes.ToArray();
            Random.Shared.Shuffle(order);
            // Recipes that were just shown go to the end of the new round.
            foreach (var recipe in order.OrderBy(recent.Contains)) upcoming.Enqueue(recipe);
        }
    }
}
