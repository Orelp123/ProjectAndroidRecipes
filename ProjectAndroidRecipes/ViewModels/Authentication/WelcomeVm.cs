using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectAndroidRecipes.Views;

namespace ProjectAndroidRecipes.ViewModels
{
    public partial class WelcomeVm : ObservableObject
    {
        [RelayCommand]
        private Task GoToLogin() => PageNavigation.GoToAsync("LoginPage");
    }
}
