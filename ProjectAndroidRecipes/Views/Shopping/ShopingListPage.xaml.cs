using ProjectAndroidRecipes.ViewModels;

namespace ProjectAndroidRecipes.Views;

public partial class ShopingListPage : ContentPage
{
    public ShopingListPage(ShopingListVm vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ((ShopingListVm)BindingContext).LoadCommand.Execute(null);
    }
}
