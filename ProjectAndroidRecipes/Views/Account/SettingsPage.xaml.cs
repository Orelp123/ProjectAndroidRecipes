using ProjectAndroidRecipes.ViewModels;

namespace ProjectAndroidRecipes.Views;

public partial class SettingsPage : ContentPage
{
    public SettingsPage(SettingsVm vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
