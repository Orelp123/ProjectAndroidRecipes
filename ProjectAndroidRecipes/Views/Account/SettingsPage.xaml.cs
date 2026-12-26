using ProjectAndroidRecipes.ViewModels;

namespace ProjectAndroidRecipes.Views;

public partial class SettingsPage : ContentPage
{
    public SettingsPage(SettingsVm vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ((SettingsVm)BindingContext).LoadCommand.Execute(null);
    }
}
