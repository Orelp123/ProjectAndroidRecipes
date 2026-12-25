namespace ProjectAndroidRecipes.Models;

public class UserSettings
{
    public string UserId { get; set; }
    public List<string> DietaryPreferences { get; set; } = [];
    public List<string> Allergies { get; set; } = [];
    public decimal? DailyCalorieGoal { get; set; }
    public bool RecipeNotificationsEnabled { get; set; } = true;
    public bool MarketingNotificationsEnabled { get; set; }
    public bool ProfileIsPrivate { get; set; }
    public bool DarkModeEnabled { get; set; }
    public MeasurementUnit PreferredUnit { get; set; }
}

