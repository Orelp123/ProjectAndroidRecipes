namespace ProjectAndroidRecipes.Models;

public class RecipeCollection
{
    public string Id { get; set; } = string.Empty;
    public string OwnerId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public RecipeVisibility Visibility { get; set; } = RecipeVisibility.Private;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public List<CollectionRecipe> Recipes { get; set; } = [];
}

public class CollectionRecipe
{
    public string RecipeId { get; set; } = string.Empty;
    public DateTime AddedAtUtc { get; set; } = DateTime.UtcNow;
}
