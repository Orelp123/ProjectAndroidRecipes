namespace ProjectAndroidRecipes.Models;

public class User
{
    public string Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public string? Bio { get; set; }
    public string? ProfileImageUrl { get; set; }
    // Shown as the profile picture.
    public string? AvatarEmoji { get; set; }
    public List<string> CookedRecipeIds { get; set; } = [];
    public UserRole Role { get; set; } = UserRole.User;
    public UserStatus Status { get; set; } = UserStatus.Active;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? SuspendedUntilUtc { get; set; }
    public bool IsEmailVerified { get; set; }

    // A suspension ends by itself when its date passes.
    public UserStatus CurrentStatus() =>
        Status == UserStatus.Suspended && SuspendedUntilUtc <= DateTime.UtcNow ? UserStatus.Active : Status;
}

