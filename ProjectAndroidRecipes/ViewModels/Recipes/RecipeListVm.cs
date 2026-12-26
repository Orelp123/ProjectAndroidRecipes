using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectAndroidRecipes.Helpers;
using ProjectAndroidRecipes.Models;
using ProjectAndroidRecipes.Services;
using ProjectAndroidRecipes.Views;

namespace ProjectAndroidRecipes.ViewModels
{
    public enum RecipeListKind { Collection, Published, Cooked }

    // One page for every list of recipes: an open collection, recipes the user wrote and recipes they cooked.
    public partial class RecipeListVm(FireBaseServices data, UserSession session, CollectionService collections)
        : ObservableObject, IQueryAttributable
    {
        public const string KindKey = "Kind";
        public const string CollectionKey = "Collection";

        private const string RenameOption = "שינוי שם";
        private const string DeleteOption = "מחיקת האוסף";

        private RecipeListKind kind;
        private RecipeCollection? collection;
        private bool isOpen;

        [ObservableProperty]
        private string _title = string.Empty;
        [ObservableProperty]
        private string _emptyText = string.Empty;
        [ObservableProperty]
        private bool _isCollection;
        [ObservableProperty]
        private bool _isMine;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CountText), nameof(IsEmpty))]
        private ObservableCollection<RecipeListRow> _rows = [];
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsEmpty))]
        private bool _isReady;
        [ObservableProperty]
        private bool _isLoading;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasMessage))]
        private string _message = string.Empty;

        public string CountText => CollectionTile.CountRecipes(Rows.Count);
        public bool IsEmpty => IsReady && Rows.Count == 0;
        public bool HasMessage => Message.Length > 0;

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (!query.TryGetValue(KindKey, out var value)) return;
            kind = (RecipeListKind)value;
            collection = query.TryGetValue(CollectionKey, out var opened) ? opened as RecipeCollection : null;
            IsCollection = collection != null;
            IsMine = kind == RecipeListKind.Published;
            Title = kind switch
            {
                RecipeListKind.Published => "המתכונים שלי",
                RecipeListKind.Cooked => "מתכונים שבישלתי",
                _ => collection?.Name ?? string.Empty
            };
            EmptyText = kind switch
            {
                RecipeListKind.Published => "עדיין לא הוספתם מתכון. כאן יופיעו גם הטיוטות",
                RecipeListKind.Cooked => "בישלתם משהו? פתחו את המתכון והקישו על \"בישלתי את זה\"",
                _ => "בחרו מתכונים לאוסף, ואפשר לשנות מתי שרוצים"
            };
            isOpen = true;
            LoadCommand.Execute(null);
        }

        // Also runs when coming back from a recipe or from choosing recipes.
        [RelayCommand]
        private async Task Load()
        {
            if (!isOpen || IsLoading) return;
            Message = string.Empty;
            IsLoading = true;
            try
            {
                var saved = await data.GetRecipesAsync(GlobalConst.CollectionRecipes);
                Rows = new ObservableCollection<RecipeListRow>(await FindRows(saved));
                IsReady = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading recipes: {ex.Message}");
                if (!IsReady) Message = "לא הצלחנו לטעון את המתכונים. בדקו את החיבור לאינטרנט ונסו שוב";
            }
            IsLoading = false;
        }

        private async Task<IEnumerable<RecipeListRow>> FindRows(List<Recipe> saved)
        {
            if (kind == RecipeListKind.Published)
            {
                string id = session.UserId;
                return saved.Where(r => id.Length > 0 && r.AuthorId == id)
                    .OrderByDescending(r => r.CreatedAtUtc)
                    .Select(r => new RecipeListRow(new QuizResult(r, OpenRecipeCommand), StatusName(r), false));
            }

            var byId = saved.ToDictionary(r => r.Id, r => new QuizResult(r, OpenRecipeCommand));
            if (kind == RecipeListKind.Cooked)
            {
                var user = await session.LoadUserAsync();
                return (user?.CookedRecipeIds ?? []).AsEnumerable().Reverse()
                    .Select(id => byId.GetValueOrDefault(id)).OfType<QuizResult>()
                    .Select(r => new RecipeListRow(r, string.Empty, true));
            }
            return SavedCollectionsVm.FindRecipes(collection!, byId).Select(r => new RecipeListRow(r, string.Empty, true));
        }

        [RelayCommand]
        private Task OpenRecipe(QuizResult recipe) =>
            // A recipe that isn't finished opens in the form, to go on writing it.
            kind == RecipeListKind.Published && recipe.Source.Status is RecipeStatus.Draft or RecipeStatus.Rejected
                ? PageNavigation.OpenAsync(PageNavigation.Editor, new ShellNavigationQueryParameters { [RecipeEditingVm.RecipeKey] = recipe.Source })
                : Shell.Current.GoToAsync("RecipePage", new ShellNavigationQueryParameters { [RecipeVm.RecipeKey] = recipe });

        [RelayCommand]
        private Task WriteRecipe() => PageNavigation.OpenAsync(PageNavigation.Editor);

        // No warning, because the recipe itself stays and can be added again.
        [RelayCommand]
        private async Task Remove(RecipeListRow row)
        {
            bool saved;
            if (collection != null)
            {
                var left = collection.Recipes.Where(r => r.RecipeId != row.Recipe.Id).ToList();
                saved = await collections.SetRecipesAsync(collection, left);
                if (saved) collection.Recipes = left;
            }
            else
            {
                saved = await session.SetCookedAsync(row.Recipe.Id, false);
            }

            if (!saved)
            {
                await CollectionService.ShowSaveError();
                return;
            }
            Rows.Remove(row);
            OnPropertyChanged(nameof(CountText));
            OnPropertyChanged(nameof(IsEmpty));
        }

        [RelayCommand]
        private Task AddRecipes() => Shell.Current.GoToAsync("RecipePickerPage",
            new ShellNavigationQueryParameters { [RecipePickerVm.CollectionKey] = collection! });

        [RelayCommand]
        private async Task Edit()
        {
            if (collection == null) return;
            string choice = await Shell.Current.DisplayActionSheetAsync(collection.Name, "ביטול", DeleteOption, RenameOption);
            if (choice == RenameOption) await Rename(collection);
            else if (choice == DeleteOption) await Delete(collection);
        }

        private async Task Rename(RecipeCollection renamed)
        {
            List<RecipeCollection> mine;
            try
            {
                mine = await collections.GetMineAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading collections: {ex.Message}");
                await CollectionService.ShowSaveError();
                return;
            }

            string? name = await CollectionService.AskNameAsync(RenameOption, "שמירה",
                mine.Where(c => c.Id != renamed.Id).Select(c => c.Name), renamed.Name);
            if (name == null || name == renamed.Name) return;
            if (await collections.RenameAsync(renamed, name)) Title = renamed.Name = name;
            else await CollectionService.ShowSaveError();
        }

        private async Task Delete(RecipeCollection deleted)
        {
            if (!await Shell.Current.DisplayAlertAsync($"למחוק את \"{deleted.Name}\"?",
                "אי אפשר לשחזר את האוסף. המתכונים עצמם יישארו באפליקציה", "מחיקה", "ביטול")) return;
            if (await collections.DeleteAsync(deleted)) await Close();
            else await CollectionService.ShowSaveError();
        }

        [RelayCommand]
        private Task Close() => Shell.Current.GoToAsync("..");

        private static string StatusName(Recipe recipe) => recipe.Status switch
        {
            RecipeStatus.Draft => "טיוטה, לחיצה ממשיכה לערוך",
            RecipeStatus.PendingApproval => "ממתין לאישור",
            RecipeStatus.Rejected => string.IsNullOrWhiteSpace(recipe.RejectionReason) ? "לא אושר" : $"לא אושר: {recipe.RejectionReason}",
            RecipeStatus.Hidden => "הוסתר על ידי ההנהלה",
            _ => string.Empty
        };
    }
}
