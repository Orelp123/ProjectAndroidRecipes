namespace ProjectAndroidRecipes.Models;

public class PantryItem
{
    public int Id { get; set; } = 0;
    public int UserId { get; set; }
    public string IngredientName { get; set; } = string.Empty;
    public decimal Quantity { get; set; } = 1;
    public MeasurementUnit Unit { get; set; }
    public DateOnly? ExpirationDate { get; set; }
    public DateTime AddedAtUtc { get; set; } = DateTime.UtcNow;
}

