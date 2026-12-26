using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectAndroidRecipes.Helpers;
using ProjectAndroidRecipes.Models;
using ProjectAndroidRecipes.Services;

namespace ProjectAndroidRecipes.ViewModels
{
    // One recipe in the admin list. The buttons depend on its status.
    public record AdminRecipeRow(
        Recipe Recipe,
        IAsyncRelayCommand<AdminRecipeRow> OpenCommand,
        IAsyncRelayCommand<AdminRecipeRow> ApproveCommand,
        IAsyncRelayCommand<AdminRecipeRow> RejectCommand,
        IAsyncRelayCommand<AdminRecipeRow> HideCommand)
    {
        public string Title => string.IsNullOrWhiteSpace(Recipe.Title) ? "ללא שם" : Recipe.Title;
        public string Details => string.IsNullOrWhiteSpace(Recipe.AuthorName) ? StatusText : $"מאת: {Recipe.AuthorName}  ·  {StatusText}";
        public bool CanApprove => Recipe.Status != RecipeStatus.Published;
        public string ApproveText => Recipe.Status == RecipeStatus.Hidden ? "החזרה לאפליקציה" : "אישור";
        public bool CanReject => Recipe.Status == RecipeStatus.PendingApproval;
        public bool CanHide => Recipe.Status == RecipeStatus.Published;

        private string StatusText => Recipe.Status switch
        {
            RecipeStatus.PendingApproval => "ממתין לאישור",
            RecipeStatus.Published => "פורסם",
            RecipeStatus.Rejected => string.IsNullOrWhiteSpace(Recipe.RejectionReason) ? "נדחה" : $"נדחה: {Recipe.RejectionReason}",
            RecipeStatus.Hidden => "מוסתר",
            _ => "טיוטה"
        };
    }

    public partial class AdminRecipesVm(FireBaseServices data) : ObservableObject
    {
        private List<Recipe> recipes = [];

        [ObservableProperty]
        private string _searchText = string.Empty;
        [ObservableProperty]
        private int _filterIndex;
        [ObservableProperty]
        private List<AdminRecipeRow> _rows = [];
        [ObservableProperty]
        private bool _isLoading;
        [ObservableProperty]
        private string _emptyText = string.Empty;

        partial void OnSearchTextChanged(string value) => Refresh();
        partial void OnFilterIndexChanged(int value) => Refresh();

        [RelayCommand]
        private async Task Load()
        {
            IsLoading = recipes.Count == 0;
            try
            {
                // Drafts belong to whoever is writing them.
                recipes = (await data.GetRecipesAsync(GlobalConst.CollectionRecipes)).Where(r => r.Status != RecipeStatus.Draft).ToList();
                EmptyText = "אין מתכונים להצגה";
                Refresh();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading recipes: {ex.Message}");
                EmptyText = "לא הצלחנו לטעון את המתכונים. בדקו את החיבור לאינטרנט ופתחו שוב את הדף";
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        private Task Open(AdminRecipeRow row) => Shell.Current.GoToAsync("RecipePage",
            new ShellNavigationQueryParameters { [RecipeVm.RecipeKey] = new QuizResult(row.Recipe, new RelayCommand<QuizResult>(_ => { })) });

        [RelayCommand]
        private Task Approve(AdminRecipeRow row) => SetStatus(row.Recipe, RecipeStatus.Published, null);

        [RelayCommand]
        private async Task Reject(AdminRecipeRow row)
        {
            string? reason = await Shell.Current.DisplayPromptAsync($"דחיית \"{row.Title}\"",
                "מה צריך לתקן? מי שכתב את המתכון יראה את ההסבר", "דחייה", "ביטול", maxLength: 200);
            if (reason != null) await SetStatus(row.Recipe, RecipeStatus.Rejected, reason.Trim());
        }

        [RelayCommand]
        private async Task Hide(AdminRecipeRow row)
        {
            if (await Shell.Current.DisplayAlertAsync($"להסתיר את \"{row.Title}\"?", "המתכון לא יופיע לאף אחד. אפשר להחזיר אותו מכאן", "הסתרה", "ביטול"))
                await SetStatus(row.Recipe, RecipeStatus.Hidden, null);
        }

        private async Task SetStatus(Recipe recipe, RecipeStatus status, string? reason)
        {
            var publishedAt = status == RecipeStatus.Published ? recipe.PublishedAtUtc ?? DateTime.UtcNow : recipe.PublishedAtUtc;
            if (!await data.UpdateRecipeAsync(recipe.Id, new { Status = status, RejectionReason = reason, PublishedAtUtc = publishedAt }))
            {
                await CollectionService.ShowSaveError();
                return;
            }
            // A load may have replaced the list while a question was open.
            foreach (var r in recipes.Where(r => r.Id == recipe.Id))
            {
                r.Status = status;
                r.RejectionReason = reason;
                r.PublishedAtUtc = publishedAt;
            }
            Refresh();
        }

        // Recipes that wait for an answer come first.
        private void Refresh()
        {
            string search = SearchText?.Trim() ?? string.Empty;
            Rows = recipes
                .Where(r => FilterIndex switch
                {
                    1 => r.Status == RecipeStatus.PendingApproval,
                    2 => r.Status == RecipeStatus.Hidden,
                    3 => r.Status == RecipeStatus.Rejected,
                    _ => true
                })
                .Where(r => search.Length == 0 ||
                    (r.Title ?? string.Empty).Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    (r.AuthorName ?? string.Empty).Contains(search, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(r => r.Status == RecipeStatus.PendingApproval)
                .ThenByDescending(r => r.CreatedAtUtc)
                .Select(r => new AdminRecipeRow(r, OpenCommand, ApproveCommand, RejectCommand, HideCommand))
                .ToList();
        }
    }
}
