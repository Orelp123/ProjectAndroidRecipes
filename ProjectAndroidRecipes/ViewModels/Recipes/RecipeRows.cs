using CommunityToolkit.Mvvm.ComponentModel;
using ProjectAndroidRecipes.Models;

namespace ProjectAndroidRecipes.ViewModels
{
    // One ingredient line in the recipe form.
    public partial class IngredientRow : ObservableObject
    {
        private static readonly Dictionary<string, MeasurementUnit> UnitsByName = new()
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

        public List<string> Units { get; } = UnitsByName.Keys.ToList();

        [ObservableProperty]
        private string _quantity = string.Empty;
        [ObservableProperty]
        private string? _unit;
        [ObservableProperty]
        private string _name = string.Empty;

        public MeasurementUnit SelectedUnit =>
            Unit != null && UnitsByName.TryGetValue(Unit, out var unit) ? unit : MeasurementUnit.None;
    }

    // One preparation step in the recipe form.
    public partial class StepRow : ObservableObject
    {
        [ObservableProperty]
        private int _stepNumber;
        [ObservableProperty]
        private string _instruction = string.Empty;
    }
}
