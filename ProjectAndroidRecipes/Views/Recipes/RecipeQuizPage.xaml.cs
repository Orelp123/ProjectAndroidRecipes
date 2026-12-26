using System.ComponentModel;
using ProjectAndroidRecipes.ViewModels;

namespace ProjectAndroidRecipes.Views;

public partial class RecipeQuizPage : ContentPage
{
    private readonly RecipeQuizVm vm;

    public RecipeQuizPage(RecipeQuizVm vm)
    {
        InitializeComponent();
        BindingContext = this.vm = vm;
        vm.PropertyChanged += OnVmChanged;
    }

    // Android's back button goes to the previous question before leaving the page.
    protected override bool OnBackButtonPressed() => vm.TryGoBack() || base.OnBackButtonPressed();

    private async void OnVmChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(RecipeQuizVm.QuestionText))
        {
            await Reveal(QuestionPanel, vm.QuestionText);
        }
        else if (e.PropertyName == nameof(RecipeQuizVm.Stage) && vm.Stage is QuizStage.Results or QuizStage.Recipe)
        {
            bool isRecipe = vm.Stage == QuizStage.Recipe;
            await Reveal(isRecipe ? RecipePanel : ResultsPanel, isRecipe ? vm.OpenedRecipe?.Title : "מצאנו לכם משהו");
        }
    }

    // One short fade for every change of screen. It is skipped when animations are off in the system.
    private async Task Reveal(VisualElement panel, string? announcement)
    {
        await PageScroll.ScrollToAsync(0, 0, false);
        if (!string.IsNullOrEmpty(announcement)) SemanticScreenReader.Announce(announcement);
        panel.Opacity = 0;
        panel.TranslationY = 12;
        await Task.WhenAll(
            panel.FadeToAsync(1, 180, Easing.CubicOut),
            panel.TranslateToAsync(0, 0, 180, Easing.CubicOut));
    }
}
