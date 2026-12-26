using CommunityToolkit.Mvvm.ComponentModel;
using ProjectAndroidRecipes.Helpers;
using ProjectAndroidRecipes.Models;

namespace ProjectAndroidRecipes.ViewModels
{
    // One ingredient line in the recipe form.
    public partial class IngredientRow : ObservableObject
    {
        public List<string> Units { get; } = MeasurementUnits.ByName.Keys.ToList();

        [ObservableProperty]
        private string _quantity = string.Empty;
        [ObservableProperty]
        private string? _unit;
        [ObservableProperty]
        private string _name = string.Empty;

        public MeasurementUnit SelectedUnit =>
            Unit != null && MeasurementUnits.ByName.TryGetValue(Unit, out var unit) ? unit : MeasurementUnit.None;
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
