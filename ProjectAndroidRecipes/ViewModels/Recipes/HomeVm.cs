using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectAndroidRecipes.Helpers;
using ProjectAndroidRecipes.Services;
using ProjectAndroidRecipes.Views;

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
        private const int PopularCount = 8;

        private readonly FireBaseServices data;
        private readonly CollectionService collections;
        private List<QuizResult> recipes = [];
        private readonly Queue<QuizResult> upcoming = new();
        private bool isAdding;
        private int loadedVersion = -1;
        private string messageId = string.Empty;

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

        // Sent from the admin page to everyone.
        [ObservableProperty]
        private bool _isInMaintenance;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasNotice))]
        private string _noticeTitle = string.Empty;
        [ObservableProperty]
        private string _noticeText = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasRecent))]
        private List<QuizResult> _recent = [];
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasPopular))]
        private List<QuizResult> _popular = [];

        public HomeVm(FireBaseServices db, CollectionService collectionService)
        {
            data = db;
            collections = collectionService;
        }

        public bool HasMessage => Message.Length > 0;
        public bool HasNotice => NoticeTitle.Length > 0;
        public bool HasRecent => Recent.Count > 0;
        public bool HasPopular => Popular.Count > 0;

        [RelayCommand]
        private Task OpenSearch() => PageNavigation.OpenAsync(PageNavigation.Search);

        [RelayCommand]
        private Task OpenMeal(string meal) => PageNavigation.OpenAsync(PageNavigation.Search,
            new ShellNavigationQueryParameters { [FilterAndSearchVm.MealKey] = meal });

        [RelayCommand]
        private Task OpenDiet(string diet) => PageNavigation.OpenAsync(PageNavigation.Search,
            new ShellNavigationQueryParameters { [FilterAndSearchVm.DietKey] = diet });

        [RelayCommand]
        private void CloseNotice()
        {
            AppPreferences.ClosedMessageId = messageId;
            NoticeTitle = string.Empty;
        }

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
            // After a recipe was added, changed or approved, the list is loaded again.
            if (Feed.Count > 0 && loadedVersion == data.RecipesVersion)
            {
                ShowRecent();
                await MarkSaved();
                await LoadNotices();
                return;
            }
            Message = string.Empty;
            IsLoading = Feed.Count == 0;
            await LoadRecipes();
            IsLoading = false;
            await MarkSaved();
            // Not together with the recipes. Several requests at once right at launch can crash the app
            // while Android is still loading parts of .NET.
            await LoadNotices();
        }

        // Pulling down brings new recipes and a new order.
        [RelayCommand]
        private async Task Refresh()
        {
            await LoadRecipes();
            IsRefreshing = false;
            await MarkSaved();
            await LoadNotices();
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
                int version = data.RecipesVersion;
                var saved = await data.GetRecipesAsync(GlobalConst.CollectionRecipes);
                recipes = saved.Where(RecipeMatcher.CanShow).Select(r => new QuizResult(r, OpenRecipeCommand)).ToList();
                upcoming.Clear();
                ObservableCollection<FeedCard> cards = [];
                if (recipes.Count > 0) AddCards(cards);
                Feed = cards;
                loadedVersion = version;
                // Counted when a recipe is opened, so the row stays hidden until something was.
                Popular = recipes.Where(r => r.Source.ViewCount > 0).OrderByDescending(r => r.Source.ViewCount).Take(PopularCount).ToList();
                ShowRecent();
                Message = recipes.Count == 0 ? "עדיין אין מתכונים, הוסיפו את הראשון" : string.Empty;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading recipes: {ex.Message}");
                if (Feed.Count == 0) Message = "לא הצלחנו לטעון את המתכונים. בדקו את החיבור לאינטרנט ונסו שוב";
                else await Shell.Current.DisplayAlertAsync("הרענון נכשל", "בדקו את החיבור לאינטרנט ונסו שוב", "אישור");
            }
        }

        private void ShowRecent()
        {
            var byId = recipes.DistinctBy(r => r.Id).ToDictionary(r => r.Id);
            var recent = AppPreferences.RecentRecipeIds.Where(byId.ContainsKey).Select(id => byId[id]).ToList();
            if (!recent.SequenceEqual(Recent)) Recent = recent;
        }

        // Without a connection there is simply nothing to show.
        private async Task LoadNotices()
        {
            try
            {
                var settings = await data.GetAppSettingsAsync(GlobalConst.CollectionAppSettings);
                var messages = await data.GetNotificationsAsync(GlobalConst.CollectionNotification);
                IsInMaintenance = settings?.MaintenanceMode == true;

                var newest = messages.Where(m => string.IsNullOrEmpty(m.UserId)).MaxBy(m => m.CreatedAtUtc);
                bool show = newest != null && AppPreferences.ShowMessages && newest.Id != AppPreferences.ClosedMessageId;
                messageId = newest?.Id ?? string.Empty;
                NoticeText = show ? newest!.Message : string.Empty;
                NoticeTitle = show ? newest!.Title : string.Empty;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading messages: {ex.Message}");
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
