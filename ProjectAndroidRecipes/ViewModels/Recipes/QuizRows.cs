using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectAndroidRecipes.Helpers;
using ProjectAndroidRecipes.Models;

namespace ProjectAndroidRecipes.ViewModels
{
    // One bowl in the progress row. It is empty until its question is answered.
    public partial class QuizBowl : ObservableObject
    {
        [ObservableProperty]
        private string _emoji = string.Empty;
        [ObservableProperty]
        private bool _isCurrent;
    }

    public partial class QuizAnswerRow(QuizAnswer answer, IAsyncRelayCommand<QuizAnswerRow> chooseCommand) : ObservableObject
    {
        public QuizAnswer Answer { get; } = answer;
        public IAsyncRelayCommand<QuizAnswerRow> ChooseCommand { get; } = chooseCommand;
        public string Emoji => Answer.Emoji;
        public string Text => Answer.Text;

        [ObservableProperty]
        private bool _isChosen;
    }

    public record NumberedStep(int Number, string Text);

    // A recipe, ready to show. Suggested ones also say why they were chosen.
    public partial class QuizResult : ObservableObject
    {
        public QuizResult(RecipeMatch match, IRelayCommand<QuizResult> openCommand)
            : this(match.Recipe, match.Traits, match.Reasons, openCommand)
        {
        }

        public QuizResult(Recipe recipe, IRelayCommand<QuizResult> openCommand)
            : this(recipe, RecipeMatcher.GetTraits(recipe), [], openCommand)
        {
        }

        private QuizResult(Recipe recipe, HashSet<string> traits, IEnumerable<string> reasons, IRelayCommand<QuizResult> openCommand)
        {
            OpenCommand = openCommand;
            Id = recipe.Id ?? string.Empty;
            Title = recipe.Title;
            Emoji = recipe.Emoji ?? RecipeMatcher.GetEmoji(traits);
            Description = recipe.Description ?? string.Empty;
            Details = $"{Duration(recipe.PreparationTimeMinutes)}  ·  {(recipe.Servings == 1 ? "מנה אחת" : $"{recipe.Servings} מנות")}  ·  {DifficultyName(recipe.Difficulty)}";
            Reason = string.Join("  ·  ", reasons.Take(3));
            Photo = ReadPhoto(recipe.ImageUrl);
            Background = FindBrush(traits);
            Ingredients = (recipe.Ingredients ?? []).Select(MeasurementUnits.Describe).ToList();
            Steps = (recipe.Steps ?? []).OrderBy(s => s.Order).Select((s, i) => new NumberedStep(i + 1, s.Instructions)).ToList();
        }

        public IRelayCommand<QuizResult> OpenCommand { get; }
        public string Id { get; }
        public string Title { get; }
        public string Emoji { get; }
        public string Description { get; }
        public bool HasDescription => !string.IsNullOrWhiteSpace(Description);
        public string Details { get; }
        public string Reason { get; }
        public bool HasReason => Reason.Length > 0;
        public ImageSource? Photo { get; }
        public bool HasNoPhoto => Photo == null;
        public Brush? Background { get; }
        public List<string> Ingredients { get; }
        public List<NumberedStep> Steps { get; }

        // Whether it is in one of the user's collections.
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(SaveIcon))]
        [NotifyPropertyChangedFor(nameof(SaveText))]
        private bool _isSaved;

        public ImageSource SaveIcon => IsSaved ? "ic_bookmark_filled.png" : "ic_bookmark.png";
        public string SaveText => IsSaved ? "שמור באוסף. לחיצה לשינוי" : "שמירה לאוסף";

        // Bread and pickles take hours or days, which are hard to read in minutes.
        private static string Duration(int minutes)
        {
            if (minutes <= 100) return $"{minutes} דקות";
            if (minutes >= 2 * 24 * 60) return minutes / (24 * 60) is 2 ? "יומיים" : $"{minutes / (24 * 60)} ימים";
            double hours = Math.Round(minutes / 30.0) / 2;
            return hours == 2 ? "שעתיים" : hours % 1 == 0 ? $"{hours:0} שעות" : $"{Math.Floor(hours):0}½ שעות";
        }

        private static string DifficultyName(RecipeDifficulty difficulty) => difficulty switch
        {
            RecipeDifficulty.Easy => "קל",
            RecipeDifficulty.Medium => "בינוני",
            _ => "קשה"
        };

        // Photos are saved inside the recipe as "data:image/jpeg;base64,...".
        private static ImageSource? ReadPhoto(string? url)
        {
            if (url?.StartsWith(Recipe.AppPhoto, StringComparison.Ordinal) == true) return ImageSource.FromFile(url[Recipe.AppPhoto.Length..]);

            const string marker = ";base64,";
            int start = url?.IndexOf(marker, StringComparison.Ordinal) ?? -1;
            if (start < 0) return null;
            try
            {
                byte[] bytes = Convert.FromBase64String(url![(start + marker.Length)..]);
                return ImageSource.FromStream(() => new MemoryStream(bytes));
            }
            catch (FormatException)
            {
                return null;
            }
        }

        private static Brush? FindBrush(HashSet<string> traits)
        {
            string key = traits.Contains(Traits.Sweet) ? "DishCocoa"
                : traits.Contains(Traits.Light) ? "DishGreen"
                : traits.Contains(Traits.Bold) ? "DishRed"
                : "DishWarm";
            return Application.Current?.Resources.TryGetValue(key, out var brush) == true ? brush as Brush : null;
        }
    }
}
