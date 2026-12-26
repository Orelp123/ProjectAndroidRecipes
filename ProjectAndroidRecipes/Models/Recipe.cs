namespace ProjectAndroidRecipes.Models;

public class Recipe
{
    // An ImageUrl that starts with this is a picture that comes with the app, from Resources/Photos.
    public const string AppPhoto = "app:";

    public string Id { get; set; } 
    public string AuthorId { get; set; } = string.Empty;
    public string AuthorName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    // Shown when the recipe has no photo.
    public string? Emoji { get; set; }
    public int PreparationTimeMinutes { get; set; }
    public int Servings { get; set; } = 1;
    public RecipeDifficulty Difficulty { get; set; }
    // The first of the categories. Older recipes only have this one.
    public string? Category { get; set; }
    public List<string> Categories { get; set; } = [];
    public List<string> Tags { get; set; } = [];
    public List<string> DietaryLabels { get; set; } = [];
    public List<string> Allergens { get; set; } = [];
    public decimal? CaloriesPerServing { get; set; }
    public decimal? ProteinGramsPerServing { get; set; }
    public decimal? CarbohydratesGramsPerServing { get; set; }
    public decimal? FatGramsPerServing { get; set; }
    public List<RecipeIngredient> Ingredients { get; set; } = [];
    public List<RecipeStep> Steps { get; set; } = [];
    public RecipeStatus Status { get; set; } = RecipeStatus.Draft;
    public string? RejectionReason { get; set; }
    public bool IsFeatured { get; set; }
    public int ViewCount { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAtUtc { get; set; }
    public DateTime? PublishedAtUtc { get; set; }

    public bool HasCategory(string name) => Category == name || Categories?.Contains(name) == true;
}

public class RecipeIngredient
{
    public int Id { get; set; } = 0;
    public string Name { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public MeasurementUnit Unit { get; set; }
    public string? Notes { get; set; }
}

public class RecipeStep
{
    public int Id { get; set; } = 0;
    public int Order { get; set; }
    public string Instructions { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public int? DurationMinutes { get; set; }
}

