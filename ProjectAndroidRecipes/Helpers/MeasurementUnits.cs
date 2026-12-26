using ProjectAndroidRecipes.Models;

namespace ProjectAndroidRecipes.Helpers;

// Hebrew names for units, shared by the recipe form and the recipe screens.
public static class MeasurementUnits
{
    public static readonly Dictionary<string, MeasurementUnit> ByName = new()
    {
        ["ללא"] = MeasurementUnit.None,
        ["גרם"] = MeasurementUnit.Gram,
        ["ק\"ג"] = MeasurementUnit.Kilogram,
        ["מ\"ל"] = MeasurementUnit.Milliliter,
        ["ליטר"] = MeasurementUnit.Liter,
        ["כפית"] = MeasurementUnit.Teaspoon,
        ["כף"] = MeasurementUnit.Tablespoon,
        ["כוס"] = MeasurementUnit.Cup,
        ["יחידה"] = MeasurementUnit.Piece,
    };

    // For example "2 כפות שמן זית", "½ כוס סוכר" or just "מלח".
    public static string Describe(RecipeIngredient item)
    {
        if (item.Quantity <= 0) return item.Name;

        string unit = item.Unit switch
        {
            MeasurementUnit.None => string.Empty,
            MeasurementUnit.Teaspoon when item.Quantity > 1 => "כפיות",
            MeasurementUnit.Tablespoon when item.Quantity > 1 => "כפות",
            MeasurementUnit.Cup when item.Quantity > 1 => "כוסות",
            MeasurementUnit.Piece when item.Quantity > 1 => "יחידות",
            _ => ByName.First(u => u.Value == item.Unit).Key
        };
        return string.Join(' ', new[] { Number(item.Quantity), unit, item.Name }.Where(p => p.Length > 0));
    }

    private static string Number(decimal value)
    {
        decimal whole = decimal.Truncate(value);
        string fraction = (value - whole) switch { 0.25m => "¼", 0.5m => "½", 0.75m => "¾", _ => string.Empty };
        if (fraction.Length == 0) return value.ToString("0.##");
        return whole == 0 ? fraction : $"{whole:0}{fraction}";
    }
}
