namespace ProjectAndroidRecipes.Models;

public class ContentReport
{
    // How the details of a password request begin.
    public const string PasswordRequest = "בקשה לסיסמה חדשה";

    public string Id { get; set; } = string.Empty;
    public string ReporterId { get; set; } = string.Empty;
    public string? ReportedUserId { get; set; }
    public string? RecipeId { get; set; }
    public string? ReviewId { get; set; }
    public ReportReason Reason { get; set; }
    public string? Details { get; set; }
    public ReportStatus Status { get; set; } = ReportStatus.Pending;
    public string? HandledByAdminId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ResolvedAtUtc { get; set; }
}

