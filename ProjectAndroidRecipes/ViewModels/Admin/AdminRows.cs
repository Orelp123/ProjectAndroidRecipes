using CommunityToolkit.Mvvm.Input;
using ProjectAndroidRecipes.Models;

namespace ProjectAndroidRecipes.ViewModels
{
    // One user in the admin list.
    public record AdminUserRow(User User, IAsyncRelayCommand<AdminUserRow> DetailsCommand)
    {
        public string Name => string.IsNullOrWhiteSpace(User.UserName) ? "ללא שם" : User.UserName;
        public string Email => User.Email ?? string.Empty;
        public bool HasStatus => User.CurrentStatus() != UserStatus.Active;
        public string StatusText => User.CurrentStatus() switch
        {
            UserStatus.Blocked => "חסום",
            UserStatus.Suspended when User.SuspendedUntilUtc is { } until => $"מושעה עד {until.ToLocalTime():d.M.yyyy}",
            UserStatus.Suspended => "מושעה",
            _ => "פעיל"
        };
        public string DetailsHint => $"פרטים על {Name}";
    }

    // One open report. Only a report about a recipe has content that can be hidden.
    public record AdminReportRow(
        ContentReport Report,
        string Target,
        string Reporter,
        bool CanRemove,
        IAsyncRelayCommand<AdminReportRow> DismissCommand,
        IAsyncRelayCommand<AdminReportRow> RemoveCommand)
    {
        // Password requests and messages to support arrive here too.
        public string Reason => Report.RecipeId == null && Report.ReviewId == null && Report.ReportedUserId == null ? "פנייה לתמיכה" : Report.Reason switch
        {
            ReportReason.InappropriateContent => "תוכן פוגעני",
            ReportReason.Spam => "ספאם",
            ReportReason.IncorrectInformation => "מידע שגוי",
            _ => "סיבה אחרת"
        };
        public string Source => $"מאת: {Reporter} · {AdminActivity.Describe(Report.CreatedAtUtc)}";
        public string Text => string.Join('\n', new[] { Target, Report.Details }.Where(t => !string.IsNullOrWhiteSpace(t)));
    }

    // Something that happened lately, such as a new user or a new recipe.
    public record AdminActivity(string Text, DateTime AtUtc)
    {
        public string When => Describe(AtUtc);

        public static string Describe(DateTime utc)
        {
            DateTime date = utc.ToLocalTime().Date;
            if (date == DateTime.Today) return "היום";
            if (date == DateTime.Today.AddDays(-1)) return "אתמול";
            return date.ToString("d.M.yyyy");
        }
    }
}
