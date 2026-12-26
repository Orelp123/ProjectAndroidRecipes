using ProjectAndroidRecipes.ViewModels;

namespace ProjectAndroidRecipes.Views;

public partial class RecipePickerPage : ContentPage
{
    public RecipePickerPage(RecipePickerVm vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
