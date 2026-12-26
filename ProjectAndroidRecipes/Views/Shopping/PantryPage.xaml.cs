using ProjectAndroidRecipes.ViewModels;

namespace ProjectAndroidRecipes.Views;

public partial class PantryPage : ContentPage
{
    public PantryPage(PantryVm vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ((PantryVm)BindingContext).LoadCommand.Execute(null);
    }
}
