using ProjectAndroidRecipes.ViewModels;

namespace ProjectAndroidRecipes.Views;

public partial class AdminPage : ContentPage
{
    public AdminPage(AdminVm vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ((AdminVm)BindingContext).LoadCommand.Execute(null);
    }
}
