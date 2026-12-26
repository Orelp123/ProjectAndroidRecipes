using ProjectAndroidRecipes.ViewModels;

namespace ProjectAndroidRecipes.Views;

public partial class RecipePage : ContentPage
{
    public RecipePage(RecipeVm vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
