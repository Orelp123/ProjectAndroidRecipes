using ProjectAndroidRecipes.ViewModels;

namespace ProjectAndroidRecipes.Views;

public partial class SavedCollectionsPage : ContentPage
{
    public SavedCollectionsPage(SavedCollectionsVm vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
