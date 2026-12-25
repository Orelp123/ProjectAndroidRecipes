namespace ProjectAndroidRecipes.Models;

public class ShoppingListItem
{
    public int Id { get; set; } = 0;
    public int UserId { get; set; }
    public int? RecipeId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Quantity { get; set; } = 1;
    public MeasurementUnit Unit { get; set; }
    public string? Department { get; set; }
    public bool IsChecked { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

