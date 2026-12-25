namespace ProjectAndroidRecipes.Views;

public partial class FilterAndSearchPage : ContentPage
{
    public FilterAndSearchPage() => InitializeComponent();

    private async void OnPantrySearchClicked(object sender, EventArgs e) => await PageNavigation.GoToAsync(nameof(PantryPage));
    private async void OnApplyFiltersClicked(object sender, EventArgs e) => await DisplayAlert("חיפוש מתכונים", "הסינון יופעל כשיחובר מאגר המתכונים.", "אישור");
    private async void OnResetFiltersClicked(object sender, EventArgs e) => await PageNavigation.GoToAsync(nameof(FilterAndSearchPage));
}
