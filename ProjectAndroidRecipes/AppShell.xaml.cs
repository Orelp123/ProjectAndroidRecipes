namespace ProjectAndroidRecipes;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("RecipeQuizPage", typeof(Views.RecipeQuizPage));
        Routing.RegisterRoute("RecipePage", typeof(Views.RecipePage));
        Routing.RegisterRoute("RecipeListPage", typeof(Views.RecipeListPage));
        Routing.RegisterRoute("RecipePickerPage", typeof(Views.RecipePickerPage));

        // Someone who is already logged in starts at the home page.
        if (Services.UserSession.HasSavedUser) CurrentItem = Items.First(i => i.Route == "HomePage");
    }
}
