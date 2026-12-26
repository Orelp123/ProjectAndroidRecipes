using Microsoft.Extensions.Logging;
using ProjectAndroidRecipes.Helpers;
using ProjectAndroidRecipes.Services;
using ProjectAndroidRecipes.ViewModels;
using ProjectAndroidRecipes.Views;

namespace ProjectAndroidRecipes
{ 
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif
        AppleStyleHandlers.Apply();
        builder.AddPages().AddVmPages().AddServices();
        return builder.Build();
    }

    public static MauiAppBuilder AddPages(this MauiAppBuilder builder)
    {
        builder.Services.AddTransient<HelpAboutPage>();
        builder.Services.AddTransient<ProfilePage>();
        builder.Services.AddTransient<SettingsPage>();
        builder.Services.AddTransient<AdminPage>();
        builder.Services.AddTransient<AdminRecipesPage>();
        builder.Services.AddTransient<ForgotPasswordPage>();
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<RegisterPage>();
        builder.Services.AddTransient<WelcomePage>();
        builder.Services.AddTransient<FilterAndSearchPage>();
        builder.Services.AddTransient<HomePage>();
        builder.Services.AddTransient<RecipeQuizPage>();
        builder.Services.AddTransient<RecipePage>();
        builder.Services.AddTransient<RecipeListPage>();
        builder.Services.AddTransient<RecipePickerPage>();
        builder.Services.AddTransient<RecipeEditingPage>();
        builder.Services.AddTransient<SavedCollectionsPage>();
        builder.Services.AddTransient<PantryPage>();
        builder.Services.AddTransient<ShopingListPage>();
        return builder;
    }

    public static MauiAppBuilder AddVmPages(this MauiAppBuilder builder)
    {
        builder.Services.AddTransient<HelpAboutVm>();
        builder.Services.AddTransient<ProfileVm>();
        builder.Services.AddTransient<SettingsVm>();
        builder.Services.AddTransient<AdminVm>();
        builder.Services.AddTransient<AdminRecipesVm>();
        builder.Services.AddTransient<ForgotPasswordVm>();
        builder.Services.AddTransient<LoginVm>();
        builder.Services.AddTransient<RegisterVm>();
        builder.Services.AddTransient<WelcomeVm>();
        builder.Services.AddTransient<FilterAndSearchVm>();
        builder.Services.AddTransient<HomeVm>();
        builder.Services.AddTransient<RecipeQuizVm>();
        builder.Services.AddTransient<RecipeVm>();
        builder.Services.AddTransient<RecipeListVm>();
        builder.Services.AddTransient<RecipePickerVm>();
        builder.Services.AddTransient<RecipeEditingVm>();
        builder.Services.AddTransient<SavedCollectionsVm>();
        builder.Services.AddTransient<PantryVm>();
        builder.Services.AddTransient<ShopingListVm>();
        return builder;
    }

    public static MauiAppBuilder AddServices(this MauiAppBuilder builder)
    {
        builder.Services.AddSingleton<FireBaseServices>();
        builder.Services.AddSingleton<UserSession>();
        builder.Services.AddSingleton<CollectionService>();
        builder.Services.AddSingleton<ShoppingService>();
        return builder;
    }
}
}
