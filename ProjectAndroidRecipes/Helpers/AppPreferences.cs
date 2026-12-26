namespace ProjectAndroidRecipes.Helpers;

// Choices that are kept on this phone.
public static class AppPreferences
{
    private const string ThemeKey = "app_theme";
    private const string DietsKey = "food_diets";
    private const string AvoidedKey = "food_avoided";
    private const string ShowMessagesKey = "show_messages";
    private const string ClosedMessageKey = "closed_message_id";
    private const string RecentKey = "recent_recipe_ids";
    private const int RecentLimit = 8;

    public static AppTheme Theme
    {
        get => (AppTheme)Preferences.Default.Get(ThemeKey, (int)AppTheme.Unspecified);
        set
        {
            Preferences.Default.Set(ThemeKey, (int)value);
            ApplyTheme();
        }
    }

    // Diets that are already chosen when the search opens.
    public static List<string> Diets
    {
        get => ReadList(DietsKey);
        set => SaveList(DietsKey, value);
    }

    // Recipes with these ingredients are left out of the search.
    public static List<string> AvoidedIngredients
    {
        get => ReadList(AvoidedKey);
        set => SaveList(AvoidedKey, value);
    }

    public static bool ShowMessages
    {
        get => Preferences.Default.Get(ShowMessagesKey, true);
        set => Preferences.Default.Set(ShowMessagesKey, value);
    }

    // The last message people closed. It doesn't come back.
    public static string ClosedMessageId
    {
        get => Preferences.Default.Get(ClosedMessageKey, string.Empty);
        set => Preferences.Default.Set(ClosedMessageKey, value);
    }

    // Newest first.
    public static List<string> RecentRecipeIds => ReadList(RecentKey);

    public static void AddRecentRecipe(string id)
    {
        if (id.Length == 0) return;
        SaveList(RecentKey, RecentRecipeIds.Where(i => i != id).Prepend(id).Take(RecentLimit));
    }

    public static void ApplyTheme()
    {
        if (Application.Current is { } app) app.UserAppTheme = Theme;
    }

    private static List<string> ReadList(string key) =>
        Preferences.Default.Get(key, string.Empty).Split('\n', StringSplitOptions.RemoveEmptyEntries).ToList();

    private static void SaveList(string key, IEnumerable<string> values) =>
        Preferences.Default.Set(key, string.Join('\n', values));
}
