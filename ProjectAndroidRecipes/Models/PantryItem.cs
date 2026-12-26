namespace ProjectAndroidRecipes.Models;

public class PantryItem
{
    public string Id { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string IngredientName { get; set; } = string.Empty;
    public string? Department { get; set; }
    public decimal Quantity { get; set; } = 1;
    public MeasurementUnit Unit { get; set; }
    public DateOnly? ExpirationDate { get; set; }
    public DateTime AddedAtUtc { get; set; } = DateTime.UtcNow;
}

