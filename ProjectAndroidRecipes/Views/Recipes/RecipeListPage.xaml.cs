using ProjectAndroidRecipes.ViewModels;

namespace ProjectAndroidRecipes.Views;

public partial class RecipeListPage : ContentPage
{
    public RecipeListPage(RecipeListVm vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ((RecipeListVm)BindingContext).LoadCommand.Execute(null);
    }
}
