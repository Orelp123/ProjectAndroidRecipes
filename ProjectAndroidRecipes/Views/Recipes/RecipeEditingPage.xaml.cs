using ProjectAndroidRecipes.ViewModels;

namespace ProjectAndroidRecipes.Views;

public partial class RecipeEditingPage : ContentPage
{
    private readonly RecipeEditingVm vm;

    public RecipeEditingPage(RecipeEditingVm vm)
    {
        InitializeComponent();
        BindingContext = this.vm = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        vm.LoadCategoriesCommand.Execute(null);
        // The arrow at the top asks before leaving, like Android's back button.
        if (PageNavigation.IsPushed) Shell.SetBackButtonBehavior(this, new BackButtonBehavior { Command = vm.LeaveCommand });
    }

    protected override bool OnBackButtonPressed()
    {
        if (!vm.HasChanges) return base.OnBackButtonPressed();
        vm.LeaveCommand.Execute(null);
        return true;
    }
}
