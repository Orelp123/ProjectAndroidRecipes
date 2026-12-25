using ProjectAndroidRecipes.ViewModels;

namespace ProjectAndroidRecipes.Views;

public partial class AdminUsersPage : ContentPage
{
    public AdminUsersPage(AdminUsersVm vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
