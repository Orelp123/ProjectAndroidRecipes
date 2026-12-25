namespace ProjectAndroidRecipes.Views;

public partial class HomePage : ContentPage
{
    public HomePage() => InitializeComponent();

    private void OnMenuClicked(object sender, EventArgs e) => Shell.Current.FlyoutIsPresented = true;
    private async void OnSearchClicked(object sender, EventArgs e) => await PageNavigation.GoToAsync(nameof(FilterAndSearchPage));
    private async void OnSavedClicked(object sender, EventArgs e) => await PageNavigation.GoToAsync(nameof(SavedCollectionsPage));
}
