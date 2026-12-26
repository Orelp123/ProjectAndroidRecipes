using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectAndroidRecipes.Helpers;
using ProjectAndroidRecipes.Models;
using ProjectAndroidRecipes.Services;

namespace ProjectAndroidRecipes.ViewModels
{
    public enum QuizStage { Asking, Searching, Results, Recipe }

    public partial class RecipeQuizVm : ObservableObject
    {
        private const int ResultCount = 4;
        private static readonly TimeSpan LoadLimit = TimeSpan.FromSeconds(5);

        private readonly Task<List<Recipe>?> savedRecipes;
        private readonly List<QuizAnswer> answers = [];

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsAsking), nameof(IsSearching), nameof(IsResults), nameof(IsRecipe), nameof(ShowBowls), nameof(ProgressText))]
        private QuizStage _stage = QuizStage.Asking;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(ProgressText))]
        private string _questionText = string.Empty;
        [ObservableProperty]
        private List<QuizAnswerRow> _answerRows = [];
        [ObservableProperty]
        private QuizResult? _bestResult;
        [ObservableProperty]
        private List<QuizResult> _otherResults = [];
        [ObservableProperty]
        private QuizResult? _openedRecipe;
        [ObservableProperty]
        private bool _savedRecipesFailed;

        public RecipeQuizVm(FireBaseServices db)
        {
            // Load while the questions are being answered, so the results are ready sooner.
            savedRecipes = LoadSavedRecipes(db);
            Bowls = RecipeMatcher.Questions.Select(_ => new QuizBowl()).ToList();
            ShowQuestion();
        }

        public List<QuizBowl> Bowls { get; }
        public bool IsAsking => Stage == QuizStage.Asking;
        public bool IsSearching => Stage == QuizStage.Searching;
        public bool IsResults => Stage == QuizStage.Results;
        public bool IsRecipe => Stage == QuizStage.Recipe;
        public bool ShowBowls => Stage != QuizStage.Recipe;
        public string ProgressText => Stage switch
        {
            QuizStage.Asking => $"שאלה {answers.Count + 1} מתוך {RecipeMatcher.Questions.Count}",
            QuizStage.Recipe => string.Empty,
            _ => "התשובות שלכם"
        };

        [RelayCommand]
        private async Task Choose(QuizAnswerRow row)
        {
            if (Stage != QuizStage.Asking) return;

            // Show the choice for a moment before moving on.
            row.IsChosen = true;
            Bowls[answers.Count].Emoji = row.Emoji;
            answers.Add(row.Answer);
            await Task.Delay(220);

            if (answers.Count < RecipeMatcher.Questions.Count) ShowQuestion();
            else await ShowResults();
        }

        // Returns false when there is nothing to go back to, so the page should close.
        public bool TryGoBack()
        {
            if (ChooseCommand.IsRunning) return true;

            if (Stage == QuizStage.Recipe)
            {
                Stage = QuizStage.Results;
                return true;
            }
            if (answers.Count == 0) return false;

            answers.RemoveAt(answers.Count - 1);
            Bowls[answers.Count].Emoji = string.Empty;
            ShowQuestion();
            return true;
        }

        [RelayCommand]
        private async Task GoBack()
        {
            if (!TryGoBack()) await Close();
        }

        [RelayCommand]
        private Task Close() => Shell.Current.GoToAsync("..");

        [RelayCommand]
        private void Restart()
        {
            answers.Clear();
            foreach (var bowl in Bowls) bowl.Emoji = string.Empty;
            ShowQuestion();
        }

        [RelayCommand]
        private void OpenRecipe(QuizResult result)
        {
            OpenedRecipe = result;
            Stage = QuizStage.Recipe;
        }

        private void ShowQuestion()
        {
            var question = RecipeMatcher.Questions[answers.Count];
            AnswerRows = question.Answers.Select(a => new QuizAnswerRow(a, ChooseCommand)).ToList();
            MarkCurrentBowl(answers.Count);
            Stage = QuizStage.Asking;
            QuestionText = question.Text;
        }

        private async Task ShowResults()
        {
            MarkCurrentBowl(-1);
            Stage = QuizStage.Searching;

            // Don't keep people waiting on a slow connection. The built-in recipes are always there.
            await Task.WhenAny(savedRecipes, Task.Delay(LoadLimit));
            var saved = savedRecipes.IsCompleted ? await savedRecipes : null;
            SavedRecipesFailed = saved == null;

            var results = RecipeMatcher.Match(answers, saved ?? [], ResultCount)
                .Select(m => new QuizResult(m, OpenRecipeCommand))
                .ToList();
            BestResult = results.FirstOrDefault();
            OtherResults = results.Skip(1).ToList();
            Stage = QuizStage.Results;
        }

        private void MarkCurrentBowl(int index)
        {
            for (int i = 0; i < Bowls.Count; i++) Bowls[i].IsCurrent = i == index;
        }

        private static async Task<List<Recipe>?> LoadSavedRecipes(FireBaseServices db)
        {
            try
            {
                return await db.GetRecipesAsync(GlobalConst.CollectionRecipes);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading recipes: {ex.Message}");
                return null;
            }
        }
    }
}
