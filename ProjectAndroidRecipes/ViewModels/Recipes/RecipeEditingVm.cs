using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectAndroidRecipes.Helpers;
using ProjectAndroidRecipes.Models;
using ProjectAndroidRecipes.Services;
using ProjectAndroidRecipes.Views;

namespace ProjectAndroidRecipes.ViewModels
{
    // Adds a new recipe, or edits the one that was passed to the page.
    public partial class RecipeEditingVm : ObservableObject, IQueryAttributable
    {
        public const string RecipeKey = "EditedRecipe";

        private const string TakePhotoOption = "צילום תמונה";
        private const string PickPhotoOption = "בחירה מהגלריה";

        private readonly FireBaseServices data;
        private readonly UserSession session;
        private byte[]? photoBytes;
        // The photo the edited recipe already had. It is kept until another one is chosen.
        private string? savedPhoto;
        private Recipe? editing;
        // What the form looked like when it was opened, to know whether anything was changed.
        private string original = string.Empty;

        [ObservableProperty]
        private string _name = string.Empty;
        [ObservableProperty]
        private string _description = string.Empty;
        [ObservableProperty]
        private string _prepTimeMinutes = string.Empty;
        [ObservableProperty]
        private string _servings = string.Empty;
        [ObservableProperty]
        private RecipeDifficulty _difficulty = RecipeDifficulty.Easy;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasNoPhoto))]
        private ImageSource? _photo;
        // The recipe is shown with an emoji or with a photo. Switching keeps both, and only the chosen one is saved.
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(UsesEmoji))]
        private bool _usesPhoto;
        [ObservableProperty]
        private bool _isEmojiGridOpen;

        public RecipeEditingVm(FireBaseServices db, UserSession userSession)
        {
            data = db;
            session = userSession;
            Steps.CollectionChanged += (_, _) => RenumberSteps();
            ShowCategories(DefaultCategories, []);
            ClearForm();
        }

        public bool IsEditing => editing != null;
        // A recipe that people already see can't turn back into a draft.
        public bool CanSaveDraft => editing == null || editing.Status is RecipeStatus.Draft or RecipeStatus.Rejected;
        public bool HasChanges => Snapshot() != original;
        public string PageTitle => IsEditing ? "עריכת מתכון" : "הוספת מתכון";
        public string SubmitButtonText => CanSaveDraft ? "פרסום" : "שמירת השינויים";
        // Only in Debug builds, so people who use the real app never see the button.
#if DEBUG
        public bool CanFillTest => !IsEditing;
#else
        public bool CanFillTest => false;
#endif
        public bool HasNoPhoto => Photo == null;
        public bool UsesEmoji => !UsesPhoto;
        public EmojiPickerVm EmojiPicker { get; } = new(EmojiPickerVm.Food, "🍲");

        // Used until categories are saved on the admin page.
        public static readonly string[] DefaultCategories =
        [
            "ארוחת בוקר", "ארוחת צהריים", "ארוחת ערב", "נשנושים", "קינוחים",
            "איטלקי", "אסייתי", "ישראלי"
        ];

        [ObservableProperty]
        private List<FilterChip> _categories = [];

        public ObservableCollection<IngredientRow> Ingredients { get; } = [];
        public ObservableCollection<StepRow> Steps { get; } = [];

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue(RecipeKey, out var value) && value is Recipe recipe) ShowRecipe(recipe);
        }

        // Without a connection the default categories stay.
        [RelayCommand]
        private async Task LoadCategories()
        {
            try
            {
                var settings = await data.GetAppSettingsAsync(GlobalConst.CollectionAppSettings);
                if (settings?.Categories is not { Count: > 0 } saved || saved.SequenceEqual(Categories.Select(c => c.Name))) return;
                bool hadChanges = HasChanges;
                ShowCategories(saved, ChosenCategories());
                if (!hadChanges) original = Snapshot();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading categories: {ex.Message}");
            }
        }

        [RelayCommand]
        private void ToggleEmojiGrid() => IsEmojiGridOpen = !IsEmojiGridOpen;

        [RelayCommand]
        private void SelectDifficulty(RecipeDifficulty difficulty) => Difficulty = difficulty;

        [RelayCommand]
        private void UseEmoji() => UsesPhoto = false;

        [RelayCommand]
        private void UsePhoto() => UsesPhoto = true;

        [RelayCommand]
        private void AddIngredient() => Ingredients.Add(new IngredientRow());

        [RelayCommand]
        private void RemoveIngredient(IngredientRow row) => Ingredients.Remove(row);

        [RelayCommand]
        private void AddStep() => Steps.Add(new StepRow());

        [RelayCommand]
        private void RemoveStep(StepRow row) => Steps.Remove(row);

        [RelayCommand]
        private async Task AddPhoto()
        {
            string choice = await Shell.Current.DisplayActionSheetAsync(
                "תמונת המתכון", "ביטול", null, TakePhotoOption, PickPhotoOption);

            // The photo is saved inside the recipe record, so keep it small.
            var options = new MediaPickerOptions
            {
                SelectionLimit = 1,
                MaximumWidth = 1024,
                MaximumHeight = 1024,
                CompressionQuality = 70,
                RotateImage = true
            };

            try
            {
                FileResult? file = null;
                if (choice == TakePhotoOption)
                {
                    if (!MediaPicker.Default.IsCaptureSupported)
                    {
                        await ShowAlert("אין מצלמה", "לא נמצאה מצלמה במכשיר");
                        return;
                    }
                    file = await MediaPicker.Default.CapturePhotoAsync(options);
                }
                else if (choice == PickPhotoOption)
                {
                    file = (await MediaPicker.Default.PickPhotosAsync(options))?.FirstOrDefault();
                }

                if (file == null) return;

                using var stream = await file.OpenReadAsync();
                using var memory = new MemoryStream();
                await stream.CopyToAsync(memory);
                byte[] bytes = memory.ToArray();
                photoBytes = bytes;
                Photo = ImageSource.FromStream(() => new MemoryStream(bytes));
            }
            catch (PermissionException)
            {
                await ShowAlert("אין הרשאה", "אשרו גישה למצלמה בהגדרות המכשיר ונסו שוב");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error adding photo: {ex}");
                await ShowAlert("שגיאה", "לא הצלחנו להוסיף את התמונה");
            }
        }

        // Fills a new recipe with one of the starter recipes, to test without typing. Every tap picks another one.
        [RelayCommand]
        private void FillTest()
        {
            var recipe = StarterRecipes.All[Random.Shared.Next(StarterRecipes.All.Count)];
            FillForm(recipe);
            Name = $"{recipe.Title} (בדיקה)";
        }

        // Publishing sends the recipe to the admin approval list.
        [RelayCommand]
        private Task AddRecipe() => SaveRecipe(RecipeStatus.PendingApproval);

        [RelayCommand]
        private Task SaveDraft() => SaveRecipe(RecipeStatus.Draft);

        // Also runs for the back button. Nothing that was typed is lost without asking.
        [RelayCommand]
        private async Task Leave()
        {
            if (HasChanges)
            {
                const string draft = "שמירה כטיוטה";
                string discard = IsEditing ? "יציאה בלי לשמור" : "מחיקת מה שכתבתי";
                string choice = await Shell.Current.DisplayActionSheetAsync("יש שינויים שלא נשמרו", "להמשיך לכתוב", discard,
                    CanSaveDraft ? [draft] : []);
                if (choice == draft)
                {
                    await SaveDraft();
                    return;
                }
                if (choice != discard) return;
            }
            await Close();
        }

        [RelayCommand]
        private async Task Delete()
        {
            if (editing is not { } recipe) return;
            if (!await Shell.Current.DisplayAlertAsync($"למחוק את \"{recipe.Title}\"?", "אי אפשר לשחזר מתכון שנמחק", "מחיקה", "ביטול")) return;
            if (await data.DeleteRecipeAsync(recipe.Id)) await Close();
            else await ShowAlert("המחיקה נכשלה", "בדקו את החיבור לאינטרנט ונסו שוב");
        }

        private async Task Close()
        {
            ClearForm();
            await PageNavigation.CloseEditorAsync();
        }

        private async Task SaveRecipe(RecipeStatus status)
        {
            if (!await session.RequireSignInAsync("כדי שהמתכון יופיע בפרופיל שלכם. מה שמילאתם יישאר כאן")) return;
            if (!InputCheck.IsFilled(Name))
            {
                await ShowAlert("חסר שם", "הקלידו שם למתכון");
                return;
            }

            // A draft may be incomplete, but whatever was typed has to be a valid number.
            bool isDraft = status == RecipeStatus.Draft;
            if (!isDraft && !InputCheck.IsFilled(PrepTimeMinutes))
            {
                await ShowAlert("חסר זמן הכנה", "כתבו כמה דקות לוקח להכין את המתכון");
                return;
            }
            if (!isDraft && !InputCheck.IsFilled(Servings))
            {
                await ShowAlert("חסר מספר מנות", "כתבו לכמה מנות המתכון מספיק");
                return;
            }
            if (!TryReadNumber(PrepTimeMinutes, isDraft, out int minutes))
            {
                await ShowAlert("זמן ההכנה לא תקין", "הקלידו את הדקות במספר שלם גדול מאפס");
                return;
            }
            if (!TryReadNumber(Servings, isDraft, out int servings))
            {
                await ShowAlert("מספר המנות לא תקין", "הקלידו מספר שלם גדול מאפס");
                return;
            }
            if (Ingredients.Any(r => !InputCheck.IsFilled(r.Name) && (InputCheck.IsFilled(r.Quantity) || r.SelectedUnit != MeasurementUnit.None)))
            {
                await ShowAlert("חסר שם למרכיב", "יש מרכיב עם כמות או יחידה, אבל בלי שם");
                return;
            }

            var ingredients = new List<RecipeIngredient>();
            foreach (var row in Ingredients.Where(r => InputCheck.IsFilled(r.Name)))
            {
                decimal quantity = 0;
                if (InputCheck.IsFilled(row.Quantity) &&
                    !InputCheck.TryReadQuantity(row.Quantity, out quantity))
                {
                    await ShowAlert("כמות לא תקינה", $"בדקו את הכמות של {row.Name}");
                    return;
                }
                ingredients.Add(new RecipeIngredient
                {
                    Id = ingredients.Count + 1,
                    Name = row.Name.Trim(),
                    Quantity = quantity,
                    Unit = row.SelectedUnit
                });
            }

            var steps = Steps
                .Where(s => InputCheck.IsFilled(s.Instruction))
                .Select((s, i) => new RecipeStep { Id = i + 1, Order = i + 1, Instructions = s.Instruction.Trim() })
                .ToList();

            if (!isDraft && ingredients.Count == 0)
            {
                await ShowAlert("חסרים מרכיבים", "הוסיפו לפחות מרכיב אחד");
                return;
            }
            if (!isDraft && steps.Count == 0)
            {
                await ShowAlert("חסרים שלבים", "כתבו לפחות שלב הכנה אחד");
                return;
            }
            if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
            {
                await ShowAlert("אין חיבור לאינטרנט", "התחברו לאינטרנט ונסו שוב. מה שכתבתם נשאר כאן");
                return;
            }

            var categories = ChosenCategories();
            string? photo = !UsesPhoto ? null
                : photoBytes == null ? savedPhoto
                : $"data:image/jpeg;base64,{Convert.ToBase64String(photoBytes)}";
            bool saved;
            if (editing == null)
            {
                saved = await data.SaveRecipeAsync(GlobalConst.CollectionRecipes, new Recipe
                {
                    AuthorId = session.UserId,
                    AuthorName = session.UserName,
                    Title = Name.Trim(),
                    Description = Description?.Trim(),
                    ImageUrl = photo,
                    Emoji = EmojiPicker.Shown,
                    PreparationTimeMinutes = minutes,
                    Servings = servings,
                    Difficulty = Difficulty,
                    Category = categories.FirstOrDefault(),
                    Categories = categories,
                    Ingredients = ingredients,
                    Steps = steps,
                    Status = status
                });
            }
            else
            {
                // Only what the form shows is replaced. Views and dates stay.
                saved = await data.UpdateRecipeAsync(editing.Id, new
                {
                    Title = Name.Trim(),
                    Description = Description?.Trim(),
                    ImageUrl = photo,
                    Emoji = EmojiPicker.Shown,
                    PreparationTimeMinutes = minutes,
                    Servings = servings,
                    Difficulty,
                    Category = categories.FirstOrDefault(),
                    Categories = categories,
                    Ingredients = ingredients,
                    Steps = steps,
                    Status = status,
                    UpdatedAtUtc = DateTime.UtcNow
                });
            }

            if (!saved)
            {
                await ShowAlert("השמירה נכשלה", "לא הצלחנו לשמור את המתכון, נסו שוב. מה שכתבתם נשאר כאן");
                return;
            }
            await ShowAlert(isDraft ? "הטיוטה נשמרה" : "המתכון נשלח לאישור", isDraft
                ? "אפשר להמשיך לערוך אותה דרך הפרופיל, תחת \"המתכונים שלי\""
                : "אחרי שיאושר כולם יראו אותו. עד אז הוא מחכה בפרופיל, תחת \"המתכונים שלי\"");
            await Close();
        }

        // A number that is still missing in a draft is saved as zero.
        private static bool TryReadNumber(string? text, bool allowEmpty, out int value)
        {
            value = 0;
            if (!InputCheck.IsFilled(text)) return allowEmpty;
            return InputCheck.TryReadNumber(text, out value);
        }

        private void RenumberSteps()
        {
            for (int i = 0; i < Steps.Count; i++)
                Steps[i].StepNumber = i + 1;
        }

        private void ClearForm()
        {
            editing = null;
            Name = Description = PrepTimeMinutes = Servings = string.Empty;
            Difficulty = RecipeDifficulty.Easy;
            foreach (var chip in Categories) chip.IsOn = false;
            photoBytes = null;
            savedPhoto = null;
            Photo = null;
            UsesPhoto = false;
            IsEmojiGridOpen = false;
            EmojiPicker.Selected = null;
            Ingredients.Clear();
            Steps.Clear();
            Ingredients.Add(new IngredientRow());
            Steps.Add(new StepRow());
            FormOpened();
        }

        private void ShowRecipe(Recipe recipe)
        {
            ClearForm();
            editing = recipe;
            FillForm(recipe);
            FormOpened();
        }

        private void FillForm(Recipe recipe)
        {
            Name = recipe.Title;
            Description = recipe.Description ?? string.Empty;
            PrepTimeMinutes = recipe.PreparationTimeMinutes > 0 ? recipe.PreparationTimeMinutes.ToString() : string.Empty;
            Servings = recipe.Servings > 0 ? recipe.Servings.ToString() : string.Empty;
            Difficulty = recipe.Difficulty;
            ShowCategories(Categories.Select(c => c.Name), (recipe.Categories ?? []).Append(recipe.Category).OfType<string>());
            photoBytes = null;
            savedPhoto = recipe.ImageUrl;
            Photo = QuizResult.ReadPhoto(recipe.ImageUrl);
            UsesPhoto = Photo != null;
            EmojiPicker.Selected = recipe.Emoji ?? RecipeMatcher.GetEmoji(RecipeMatcher.GetTraits(recipe));

            if (recipe.Ingredients is { Count: > 0 } ingredients)
            {
                Ingredients.Clear();
                foreach (var item in ingredients) Ingredients.Add(new IngredientRow
                {
                    Name = item.Name,
                    Quantity = item.Quantity > 0 ? item.Quantity.ToString("0.##", CultureInfo.InvariantCulture) : string.Empty,
                    Unit = item.Unit == MeasurementUnit.None ? null : MeasurementUnits.ByName.First(u => u.Value == item.Unit).Key
                });
            }
            if (recipe.Steps is { Count: > 0 } steps)
            {
                Steps.Clear();
                foreach (var step in steps.OrderBy(s => s.Order)) Steps.Add(new StepRow { Instruction = step.Instructions });
            }
        }

        private void FormOpened()
        {
            original = Snapshot();
            OnPropertyChanged(nameof(IsEditing));
            OnPropertyChanged(nameof(CanSaveDraft));
            OnPropertyChanged(nameof(CanFillTest));
            OnPropertyChanged(nameof(PageTitle));
            OnPropertyChanged(nameof(SubmitButtonText));
        }

        // A chosen category stays in the form even when it is no longer in the admin's list.
        private void ShowCategories(IEnumerable<string> names, IEnumerable<string> chosen)
        {
            var on = chosen.Distinct().ToList();
            Categories = names.Union(on).Select(n => new FilterChip(n, () => { }) { IsOn = on.Contains(n) }).ToList();
        }

        private List<string> ChosenCategories() => Categories.Where(c => c.IsOn).Select(c => c.Name).ToList();

        // Everything people can change, as one text to compare.
        private string Snapshot() => string.Join('\u001f',
            new[] { Name, Description, PrepTimeMinutes, Servings, Difficulty.ToString(), EmojiPicker.Selected, UsesPhoto.ToString(), photoBytes?.Length.ToString() }
                .Concat(ChosenCategories())
                .Concat(Ingredients.Where(r => r.Name + r.Quantity + r.Unit != string.Empty).Select(r => $"{r.Quantity}|{r.Unit}|{r.Name}"))
                .Concat(Steps.Where(s => s.Instruction != string.Empty).Select(s => s.Instruction)));

        private static Task ShowAlert(string title, string message) =>
            Shell.Current.DisplayAlertAsync(title, message, "אישור");
    }
}
