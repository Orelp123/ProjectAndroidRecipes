using ProjectAndroidRecipes.ViewModels;

namespace ProjectAndroidRecipes.Views;

public partial class AdminSettingsPage : ContentPage
{
    public AdminSettingsPage(AdminSettingsVm vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
