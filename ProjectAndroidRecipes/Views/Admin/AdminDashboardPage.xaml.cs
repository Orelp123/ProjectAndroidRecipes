namespace ProjectAndroidRecipes.Views;

public partial class AdminDashboardPage : ContentPage
{
    public AdminDashboardPage() => InitializeComponent();

    private async void OnUsersClicked(object sender, EventArgs e) => await PageNavigation.GoToAsync(nameof(AdminUsersPage));
    private async void OnRecipesClicked(object sender, EventArgs e) => await PageNavigation.GoToAsync(nameof(AdminRecipesPage));
    private async void OnReportsClicked(object sender, EventArgs e) => await PageNavigation.GoToAsync(nameof(AdminReportsPage));
    private async void OnSettingsClicked(object sender, EventArgs e) => await PageNavigation.GoToAsync(nameof(AdminSettingsPage));
}
