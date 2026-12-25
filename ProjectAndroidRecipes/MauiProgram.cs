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
        builder.Services.AddTransient<AdminDashboardPage>();
        builder.Services.AddTransient<AdminRecipesPage>();
        builder.Services.AddTransient<AdminReportsPage>();
        builder.Services.AddTransient<AdminSettingsPage>();
        builder.Services.AddTransient<AdminUsersPage>();
        builder.Services.AddTransient<ForgotPasswordPage>();
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<RegisterPage>();
        builder.Services.AddTransient<WelcomePage>();
        builder.Services.AddTransient<FilterAndSearchPage>();
        builder.Services.AddTransient<HomePage>();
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
        builder.Services.AddTransient<AdminDashboardVm>();
        builder.Services.AddTransient<AdminRecipesVm>();
        builder.Services.AddTransient<AdminReportsVm>();
        builder.Services.AddTransient<AdminSettingsVm>();
        builder.Services.AddTransient<AdminUsersVm>();
        builder.Services.AddTransient<ForgotPasswordVm>();
        builder.Services.AddTransient<LoginVm>();
        builder.Services.AddTransient<RegisterVm>();
        builder.Services.AddTransient<WelcomeVm>();
        builder.Services.AddTransient<FilterAndSearchVm>();
        builder.Services.AddTransient<HomeVm>();
        builder.Services.AddTransient<RecipeEditingVm>();
        builder.Services.AddTransient<SavedCollectionsVm>();
        builder.Services.AddTransient<PantryVm>();
        builder.Services.AddTransient<ShopingListVm>();
        return builder;
    }

    public static MauiAppBuilder AddServices(this MauiAppBuilder builder)
    {
        builder.Services.AddSingleton<FireBaseServices>();
        return builder;
    }
}
}
