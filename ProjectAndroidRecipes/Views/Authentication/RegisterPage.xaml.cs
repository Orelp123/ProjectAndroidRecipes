using ProjectAndroidRecipes.Services;
using ProjectAndroidRecipes.ViewModels;

namespace ProjectAndroidRecipes.Views;

public partial class RegisterPage : ContentPage
{
   public RegisterPage(RegisterVm vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
