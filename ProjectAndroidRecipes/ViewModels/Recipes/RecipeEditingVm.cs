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
    public partial class RecipeEditingVm : ObservableObject
    {
        private const string TakePhotoOption = "צלם תמונה";
        private const string PickPhotoOption = "בחר מהגלריה";

        private readonly FireBaseServices data;
        private readonly UserSession session;
        private byte[]? photoBytes;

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
        private string? _selectedCategory;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasNoPhoto))]
        private ImageSource? _photo;
        // The recipe is shown with an emoji or with a photo. Switching keeps both, and only the chosen one is saved.
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(UsesEmoji))]
        private bool _usesPhoto;

        public RecipeEditingVm(FireBaseServices db, UserSession userSession)
        {
            data = db;
            session = userSession;
            Steps.CollectionChanged += (_, _) => RenumberSteps();
            ClearForm();
        }

        public string PageTitle => "הוספת מתכון";
        public string SubmitButtonText => "פרסם";
        public bool HasNoPhoto => Photo == null;
        public bool UsesEmoji => !UsesPhoto;
        public EmojiPickerVm EmojiPicker { get; } = new(EmojiPickerVm.Food, "🍲");

        public List<string> Categories { get; } =
        [
            "ארוחת בוקר", "ארוחת צהריים", "ארוחת ערב", "נשנושים", "קינוחים",
            "איטלקי", "אסייתי", "ישראלי"
        ];

        public ObservableCollection<IngredientRow> Ingredients { get; } = [];
        public ObservableCollection<StepRow> Steps { get; } = [];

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
                await ShowAlert("אין הרשאה", "אשר גישה למצלמה בהגדרות המכשיר ונסה שוב");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error adding photo: {ex}");
                await ShowAlert("שגיאה", "לא הצלחנו להוסיף את התמונה");
            }
        }

        // Publishing sends the recipe to the admin approval list.
        [RelayCommand]
        private Task AddRecipe() => SaveRecipe(RecipeStatus.PendingApproval);

        [RelayCommand]
        private Task SaveDraft() => SaveRecipe(RecipeStatus.Draft);

        [RelayCommand]
        private async Task Cancel()
        {
            ClearForm();
            await PageNavigation.GoToAsync("HomePage");
        }

        private async Task SaveRecipe(RecipeStatus status)
        {
            if (!await session.RequireSignInAsync("כדי שהמתכון יופיע בפרופיל שלכם. מה שמילאתם יישאר כאן")) return;
            if (string.IsNullOrWhiteSpace(Name))
            {
                await ShowAlert("חסר שם", "הקלד שם למתכון");
                return;
            }

            // A draft may be incomplete, but whatever was typed has to be a valid number.
            bool isDraft = status == RecipeStatus.Draft;
            if (!TryReadNumber(PrepTimeMinutes, isDraft, 0, out int minutes) ||
                !TryReadNumber(Servings, isDraft, 1, out int servings))
            {
                await ShowAlert("מספר לא תקין", "הקלד זמן הכנה ומספר מנות במספרים שלמים גדולים מאפס");
                return;
            }

            var ingredients = new List<RecipeIngredient>();
            foreach (var row in Ingredients.Where(r => !string.IsNullOrWhiteSpace(r.Name)))
            {
                decimal quantity = 0;
                if (!string.IsNullOrWhiteSpace(row.Quantity) &&
                    !decimal.TryParse(row.Quantity.Replace(',', '.'), NumberStyles.AllowDecimalPoint,
                        CultureInfo.InvariantCulture, out quantity))
                {
                    await ShowAlert("כמות לא תקינה", $"בדוק את הכמות של {row.Name}");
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
                .Where(s => !string.IsNullOrWhiteSpace(s.Instruction))
                .Select((s, i) => new RecipeStep { Id = i + 1, Order = i + 1, Instructions = s.Instruction.Trim() })
                .ToList();

            if (!isDraft && (ingredients.Count == 0 || steps.Count == 0))
            {
                await ShowAlert("חסרים פרטים", "הוסף לפחות מרכיב אחד ושלב אחד");
                return;
            }
            if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
            {
                await ShowAlert("אין חיבור לאינטרנט", "התחבר לאינטרנט ונסה שוב");
                return;
            }

            var recipe = new Recipe
            {
                AuthorId = session.UserId,
                AuthorName = session.UserName,
                Title = Name.Trim(),
                Description = Description?.Trim(),
                ImageUrl = photoBytes == null || !UsesPhoto ? null : $"data:image/jpeg;base64,{Convert.ToBase64String(photoBytes)}",
                Emoji = EmojiPicker.Selected,
                PreparationTimeMinutes = minutes,
                Servings = servings,
                Difficulty = Difficulty,
                Category = SelectedCategory,
                Ingredients = ingredients,
                Steps = steps,
                Status = status
            };

            if (await data.SaveRecipeAsync(GlobalConst.CollectionRecipes, recipe))
            {
                ClearForm();
                await ShowAlert("המתכון נשמר", isDraft ? "הטיוטה נשמרה" : "המתכון נשלח לאישור");
            }
            else
            {
                await ShowAlert("השמירה נכשלה", "לא הצלחנו לשמור את המתכון, נסה שוב");
            }
        }

        private static bool TryReadNumber(string? text, bool allowEmpty, int emptyValue, out int value)
        {
            value = emptyValue;
            if (string.IsNullOrWhiteSpace(text)) return allowEmpty;
            return int.TryParse(text, out value) && value > 0;
        }

        private void RenumberSteps()
        {
            for (int i = 0; i < Steps.Count; i++)
                Steps[i].StepNumber = i + 1;
        }

        private void ClearForm()
        {
            Name = Description = PrepTimeMinutes = Servings = string.Empty;
            Difficulty = RecipeDifficulty.Easy;
            SelectedCategory = null;
            photoBytes = null;
            Photo = null;
            UsesPhoto = false;
            EmojiPicker.Selected = null;
            Ingredients.Clear();
            Steps.Clear();
            Ingredients.Add(new IngredientRow());
            Steps.Add(new StepRow());
        }

        private static Task ShowAlert(string title, string message) =>
            Shell.Current.DisplayAlertAsync(title, message, "אישור");
    }
}
