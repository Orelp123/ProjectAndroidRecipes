using ProjectAndroidRecipes.ViewModels;

namespace ProjectAndroidRecipes.Views;

public partial class HomePage : ContentPage
{
    public HomePage(HomeVm vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ((HomeVm)BindingContext).LoadCommand.Execute(null);
    }

    private void OnFeedScrolled(object? sender, ItemsViewScrolledEventArgs e) =>
        TopButton.IsVisible = e.FirstVisibleItemIndex >= 5;

    // Jumps without animation, because the feed can be hundreds of cards long.
    private void OnTopClicked(object? sender, EventArgs e)
    {
        FeedView.ScrollTo(0, position: ScrollToPosition.Start, animate: false);
        TopButton.IsVisible = false;
    }

    // A small press before opening the questions, so the card feels like a button.
    private async void OnQuizCardTapped(object? sender, TappedEventArgs e)
    {
        await QuizCard.ScaleToAsync(0.97, 70, Easing.CubicOut);
        await QuizCard.ScaleToAsync(1, 90, Easing.CubicOut);
        ((HomeVm)BindingContext).StartQuizCommand.Execute(null);
    }
}
