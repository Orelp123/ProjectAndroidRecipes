using ProjectAndroidRecipes.ViewModels;

namespace ProjectAndroidRecipes.Views;

public partial class ProfilePage : ContentPage
{
    public ProfilePage(ProfileVm vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ((ProfileVm)BindingContext).LoadCommand.Execute(null);
    }
}
