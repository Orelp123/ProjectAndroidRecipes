using ProjectAndroidRecipes.ViewModels;

namespace ProjectAndroidRecipes.Views;

public partial class FilterAndSearchPage : ContentPage
{
    public FilterAndSearchPage(FilterAndSearchVm vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
