using ProjectAndroidRecipes.ViewModels;

namespace ProjectAndroidRecipes.Views;

public partial class HelpAboutPage : ContentPage
{
    public HelpAboutPage(HelpAboutVm vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
