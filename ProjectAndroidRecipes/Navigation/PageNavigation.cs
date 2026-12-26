namespace ProjectAndroidRecipes.Views;

public static class PageNavigation
{
    // The same pages as in the menu, but opened on top of the current page, so back returns to it.
    public const string SignIn = "SignIn";
    public const string SignUp = "SignUp";
    public const string ResetPassword = "ResetPassword";
    public const string Search = "Search";
    public const string Editor = "Editor";
    public const string Pantry = "Pantry";
    public const string ShoppingList = "ShoppingList";
    public const string Profile = "Profile";
    public const string Collections = "Collections";
    public const string About = "About";
    public const string ManageRecipes = "ManageRecipes";

    private static readonly string[] AccountPages = ["WelcomePage", "LoginPage", "RegisterPage", "ForgotPasswordPage"];

    private static IReadOnlyList<Page> Stack => Shell.Current.Navigation.NavigationStack;
    private static string RootRoute => Shell.Current.CurrentItem?.Route ?? string.Empty;
    private static bool StartsAtAccountPage => AccountPages.Contains(RootRoute);

    // Whether the current page was opened on top of another one.
    public static bool IsPushed => Stack.Count > 1;

    public static void RegisterRoutes()
    {
        Routing.RegisterRoute(SignIn, typeof(LoginPage));
        Routing.RegisterRoute(SignUp, typeof(RegisterPage));
        Routing.RegisterRoute(ResetPassword, typeof(ForgotPasswordPage));
        Routing.RegisterRoute(Search, typeof(FilterAndSearchPage));
        Routing.RegisterRoute(Editor, typeof(RecipeEditingPage));
        Routing.RegisterRoute(Pantry, typeof(PantryPage));
        Routing.RegisterRoute(ShoppingList, typeof(ShopingListPage));
        Routing.RegisterRoute(Profile, typeof(ProfilePage));
        Routing.RegisterRoute(Collections, typeof(SavedCollectionsPage));
        Routing.RegisterRoute(About, typeof(HelpAboutPage));
        Routing.RegisterRoute(ManageRecipes, typeof(AdminRecipesPage));
        Routing.RegisterRoute("RecipeQuizPage", typeof(RecipeQuizPage));
        Routing.RegisterRoute("RecipePage", typeof(RecipePage));
        Routing.RegisterRoute("RecipeListPage", typeof(RecipeListPage));
        Routing.RegisterRoute("RecipePickerPage", typeof(RecipePickerPage));
    }

    // Switches to a page of the menu.
    public static async Task GoToAsync(string route)
    {
        if (IsPushed) await Shell.Current.Navigation.PopToRootAsync(false);
        await Shell.Current.GoToAsync($"//{route}");
    }

    public static Task OpenAsync(string route, ShellNavigationQueryParameters? parameters = null) =>
        parameters == null ? Shell.Current.GoToAsync(route) : Shell.Current.GoToAsync(route, parameters);

    // Where back leads from a page of the menu. Null means leaving the app.
    public static string? ParentRoute => RootRoute switch
    {
        "HomePage" or "WelcomePage" => null,
        "LoginPage" or "RegisterPage" or "ForgotPasswordPage" => "WelcomePage",
        _ => "HomePage"
    };

    public static Task GoBackAsync()
    {
        if (IsPushed) return Shell.Current.GoToAsync("..");
        return ParentRoute is { } parent ? GoToAsync(parent) : Task.CompletedTask;
    }

    // The recipe page below still shows the recipe as it was, so it closes together with the form.
    public static Task CloseEditorAsync()
    {
        if (!IsPushed) return GoToAsync("HomePage");
        return Shell.Current.GoToAsync(Stack.Count > 2 && Stack[^2] is RecipePage ? "../.." : "..");
    }

    // Login and registration link to each other. Going back is enough when the other one is right below.
    public static Task SwitchAccountPageAsync<TPage>(string route) where TPage : Page =>
        IsPushed && (Stack.Count > 2 ? Stack[^2] is TPage : typeof(TPage).Name == RootRoute)
            ? Shell.Current.GoToAsync("..")
            : OpenAsync(route);

    // Returns to whatever asked for the login, or to the home page.
    public static Task FinishSignInAsync()
    {
        int count = Stack.Reverse().TakeWhile(p => p is LoginPage or RegisterPage or ForgotPasswordPage).Count();
        return count == 0 || StartsAtAccountPage && count >= Stack.Count - 1
            ? GoToAsync("HomePage")
            : Shell.Current.GoToAsync(string.Join('/', Enumerable.Repeat("..", count)));
    }
}
