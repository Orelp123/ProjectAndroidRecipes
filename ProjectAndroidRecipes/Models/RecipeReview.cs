namespace ProjectAndroidRecipes.Models;

public class RecipeReview
{
    public int Id { get; set; } = 0;
    public int RecipeId { get; set; }
    public int UserId { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAtUtc { get; set; }
}

public class RecipeNote
{
    public int Id { get; set; } = 0;
    public int RecipeId { get; set; }
    public int UserId { get; set; }
    public string Text { get; set; } = string.Empty;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}

