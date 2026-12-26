namespace ProjectAndroidRecipes.Models;

public class Notification
{
    public string Id { get; set; } = string.Empty;
    // Null means the message is for all users.
    public string? UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? TargetType { get; set; }
    public string? TargetId { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

