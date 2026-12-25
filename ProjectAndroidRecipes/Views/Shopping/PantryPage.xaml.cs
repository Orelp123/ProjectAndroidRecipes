namespace ProjectAndroidRecipes.Views;

public partial class PantryPage : ContentPage
{
    public PantryPage() => InitializeComponent();

    private async void OnFindRecipesClicked(object sender, EventArgs e) => await PageNavigation.GoToAsync(nameof(FilterAndSearchPage));
}
