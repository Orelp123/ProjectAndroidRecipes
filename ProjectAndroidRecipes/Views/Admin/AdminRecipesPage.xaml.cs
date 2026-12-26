using ProjectAndroidRecipes.ViewModels;

namespace ProjectAndroidRecipes.Views;

public partial class AdminRecipesPage : ContentPage
{
    public AdminRecipesPage(AdminRecipesVm vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ((AdminRecipesVm)BindingContext).LoadCommand.Execute(null);
    }
}
