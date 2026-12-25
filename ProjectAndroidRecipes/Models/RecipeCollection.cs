namespace ProjectAndroidRecipes.Models;

public class RecipeCollection
{
    public int Id { get; set; } = 0;
    public int OwnerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public RecipeVisibility Visibility { get; set; } = RecipeVisibility.Private;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public List<CollectionRecipe> Recipes { get; set; } = [];
}

public class CollectionRecipe
{
    public int CollectionId { get; set; }
    public int RecipeId { get; set; }
    public DateTime AddedAtUtc { get; set; } = DateTime.UtcNow;
}

