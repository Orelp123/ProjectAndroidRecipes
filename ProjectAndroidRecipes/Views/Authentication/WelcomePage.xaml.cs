using ProjectAndroidRecipes.ViewModels;

namespace ProjectAndroidRecipes.Views;

public partial class WelcomePage : ContentPage
{
    public WelcomePage(WelcomeVm vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ((WelcomeVm)BindingContext).LoadCommand.Execute(null);
    }
}
