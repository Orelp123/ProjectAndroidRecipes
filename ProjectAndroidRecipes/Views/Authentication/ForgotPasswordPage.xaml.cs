using ProjectAndroidRecipes.ViewModels;

namespace ProjectAndroidRecipes.Views;

public partial class ForgotPasswordPage : ContentPage
{
    public ForgotPasswordPage(ForgotPasswordVm vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
