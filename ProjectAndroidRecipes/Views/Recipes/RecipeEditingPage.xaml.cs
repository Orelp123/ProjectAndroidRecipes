using ProjectAndroidRecipes.ViewModels;

namespace ProjectAndroidRecipes.Views;

public partial class RecipeEditingPage : ContentPage
{
    public RecipeEditingPage(RecipeEditingVm vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
