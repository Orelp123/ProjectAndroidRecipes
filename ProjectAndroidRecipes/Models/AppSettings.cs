namespace ProjectAndroidRecipes.Models;

// One record for the whole app, edited in the admin page.
public class AppSettings
{
    public bool MaintenanceMode { get; set; }
    public bool AllowComments { get; set; } = true;
    public List<string> Categories { get; set; } = [];
}
