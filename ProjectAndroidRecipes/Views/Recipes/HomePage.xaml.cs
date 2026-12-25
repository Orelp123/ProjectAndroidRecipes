using ProjectAndroidRecipes.ViewModels;

namespace ProjectAndroidRecipes.Views;

public partial class HomePage : ContentPage
{
    public HomePage(HomeVm vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
