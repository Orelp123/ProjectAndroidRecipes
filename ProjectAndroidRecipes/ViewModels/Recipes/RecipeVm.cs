using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectAndroidRecipes.Helpers;
using ProjectAndroidRecipes.Models;
using ProjectAndroidRecipes.Services;
using ProjectAndroidRecipes.Views;

namespace ProjectAndroidRecipes.ViewModels
{
    // Shows the recipe that was passed to the page.
    public partial class RecipeVm(FireBaseServices data, UserSession session, CollectionService collections, ShoppingService shopping)
        : ObservableObject, IQueryAttributable
    {
        public const string RecipeKey = "Recipe";

        private static readonly Dictionary<string, ReportReason> Reasons = new()
        {
            ["תוכן פוגעני"] = ReportReason.InappropriateContent,
            ["ספאם"] = ReportReason.Spam,
            ["מידע שגוי"] = ReportReason.IncorrectInformation,
            ["סיבה אחרת"] = ReportReason.Other,
        };

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsMine), nameof(CanReport))]
        private QuizResult? _recipe;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CookedText))]
        private bool _isCooked;

        public string CookedText => IsCooked ? "✓ בישלתי את זה" : "בישלתי את זה";
        public bool IsMine => session.IsSignedIn && Recipe?.Source.AuthorId == session.UserId;
        public bool CanReport => Recipe != null && !IsMine;

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (!query.TryGetValue(RecipeKey, out var value) || value is not QuizResult opened) return;
            Recipe = opened;
            if (!RecipeMatcher.CanShow(opened.Source)) return;
            AppPreferences.AddRecentRecipe(opened.Id);
            if (!IsMine) _ = data.AddViewAsync(opened.Id);
        }

        // Runs every time the page appears, because people can log in from here and come back.
        // Without a connection the recipe still opens, only the marks are missing.
        [RelayCommand]
        private async Task LoadMarks()
        {
            OnPropertyChanged(nameof(IsMine));
            OnPropertyChanged(nameof(CanReport));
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
        private async Task AddToShoppingList()
        {
            if (Recipe == null) return;
            var result = await shopping.AddRecipeAsync(Recipe.Source);
            if (result.Failed)
            {
                await Shell.Current.DisplayAlertAsync("לא הכול נוסף", "בדקו את החיבור לאינטרנט ונסו שוב. מה שכבר נוסף לא יתווסף פעמיים", "אישור");
                return;
            }
            string title = result.Added switch { 0 => "אין מה להוסיף", 1 => "נוסף פריט אחד לרשימה", var n => $"נוספו {n} פריטים לרשימה" };
            string message = result.Skipped switch
            {
                0 => "כל המצרכים מחכים ברשימת הקניות",
                1 => "מצרך אחד כבר נמצא במזווה או ברשימה",
                var n => $"{n} מצרכים כבר נמצאים במזווה או ברשימה"
            };
            if (await Shell.Current.DisplayAlertAsync(title, message, "לרשימת הקניות", "סגירה"))
                await PageNavigation.OpenAsync(PageNavigation.ShoppingList);
        }

        [RelayCommand]
        private Task Edit() => Recipe == null ? Task.CompletedTask : PageNavigation.OpenAsync(PageNavigation.Editor,
            new ShellNavigationQueryParameters { [RecipeEditingVm.RecipeKey] = Recipe.Source });

        [RelayCommand]
        private async Task Report()
        {
            if (Recipe == null || !await session.RequireSignInAsync("כדי לדווח על מתכון")) return;
            string choice = await Shell.Current.DisplayActionSheetAsync("מה לא בסדר במתכון?", "ביטול", null, Reasons.Keys.ToArray());
            if (choice == null || !Reasons.TryGetValue(choice, out var reason)) return;
            string? details = await Shell.Current.DisplayPromptAsync(choice, "רוצים להוסיף פרטים? אפשר גם להשאיר ריק", "שליחת הדיווח", "ביטול", maxLength: 300);
            if (details == null) return;

            var report = new ContentReport { ReporterId = session.UserId, RecipeId = Recipe.Id, Reason = reason, Details = details.Trim() };
            if (await data.SaveReportAsync(report)) await Shell.Current.DisplayAlertAsync("הדיווח נשלח", "תודה, נבדוק את המתכון", "אישור");
            else await CollectionService.ShowSaveError();
        }

        [RelayCommand]
        private Task Close() => Shell.Current.GoToAsync("..");
    }
}
