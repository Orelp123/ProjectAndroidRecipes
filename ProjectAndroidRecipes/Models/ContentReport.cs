namespace ProjectAndroidRecipes.Models;

public class ContentReport
{
    public int Id { get; set; } = 0;
    public int ReporterId { get; set; }
    public int? ReportedUserId { get; set; }
    public int? RecipeId { get; set; }
    public int? ReviewId { get; set; }
    public ReportReason Reason { get; set; }
    public string? Details { get; set; }
    public ReportStatus Status { get; set; } = ReportStatus.Pending;
    public int? HandledByAdminId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ResolvedAtUtc { get; set; }
}

