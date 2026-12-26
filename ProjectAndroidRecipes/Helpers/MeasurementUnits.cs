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
        return $"{DescribeAmount(item.Quantity, item.Unit)} {item.Name}";
    }

    // For example "2 כפות", or just "3".
    public static string DescribeAmount(decimal quantity, MeasurementUnit measure)
    {
        string unit = measure switch
        {
            MeasurementUnit.None => string.Empty,
            MeasurementUnit.Teaspoon when quantity > 1 => "כפיות",
            MeasurementUnit.Tablespoon when quantity > 1 => "כפות",
            MeasurementUnit.Cup when quantity > 1 => "כוסות",
            MeasurementUnit.Piece when quantity > 1 => "יחידות",
            _ => ByName.First(u => u.Value == measure).Key
        };
        return unit.Length == 0 ? Number(quantity) : $"{Number(quantity)} {unit}";
    }

    private static string Number(decimal value)
    {
        decimal whole = decimal.Truncate(value);
        string fraction = (value - whole) switch { 0.25m => "¼", 0.5m => "½", 0.75m => "¾", _ => string.Empty };
        if (fraction.Length == 0) return value.ToString("0.##");
        return whole == 0 ? fraction : Mixed(whole, fraction);
    }

    // Without the marks, Hebrew text shows the half before the number, as "½2".
    public static string Mixed(decimal whole, string fraction) => $"\u200E{whole:0}{fraction}\u200E";
}
