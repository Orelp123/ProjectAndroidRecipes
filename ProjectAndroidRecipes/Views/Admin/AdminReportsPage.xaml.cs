using ProjectAndroidRecipes.ViewModels;

namespace ProjectAndroidRecipes.Views;

public partial class AdminReportsPage : ContentPage
{
    public AdminReportsPage(AdminReportsVm vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
