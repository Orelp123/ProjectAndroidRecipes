using CommunityToolkit.Mvvm.Input;
using ProjectAndroidRecipes.Models;

namespace ProjectAndroidRecipes.ViewModels
{
    // One ingredient in the pantry. Tapping it removes it.
    public record PantryRow(PantryItem Item, IAsyncRelayCommand<PantryItem> DeleteCommand)
    {
        public string Text => $"{Item.IngredientName}  ×";
    }

    // An item checked off in the shopping list that isn't in the pantry yet.
    public record BoughtItem(string Name, IAsyncRelayCommand<string> AddCommand)
    {
        public string Text => $"+  {Name}";
    }

    // The ingredients of one department.
    public record PantryGroup(string DepartmentName, List<PantryRow> Items);
}
