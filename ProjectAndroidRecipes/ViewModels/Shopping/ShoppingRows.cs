using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectAndroidRecipes.Helpers;
using ProjectAndroidRecipes.Models;

namespace ProjectAndroidRecipes.ViewModels
{
    // One line in the suggestions box under the "add item" field.
    public record ShoppingSuggestion(string Name, string Text, string Department, IAsyncRelayCommand<string?> AddCommand)
    {
        private const int MaxSuggestions = 5;

        public static List<ShoppingSuggestion> Create(string? text, IAsyncRelayCommand<string?> addCommand, bool foodOnly = false)
        {
            string typed = text?.Trim() ?? string.Empty;
            if (typed.Length == 0) return [];

            var names = ShoppingCatalog.Suggest(typed, MaxSuggestions, foodOnly);
            var list = names
                .Select(n => new ShoppingSuggestion(n, n, ShoppingCatalog.GetDepartment(n), addCommand))
                .ToList();

            // Not a known item: offer to add exactly what was typed.
            if (!names.Any(n => ShoppingCatalog.IsSameItem(n, typed)))
                list.Add(new ShoppingSuggestion(typed, $"הוסף \"{typed}\"", ShoppingCatalog.GetDepartment(typed), addCommand));

            return list;
        }
    }

    // One item in the list.
    public class ShoppingRow : ObservableObject
    {
        private readonly Action<ShoppingRow> checkedChanged;

        public ShoppingRow(ShoppingListItem item, IAsyncRelayCommand<ShoppingRow> deleteCommand, Action<ShoppingRow> checkedChanged)
        {
            Item = item;
            DeleteCommand = deleteCommand;
            this.checkedChanged = checkedChanged;
        }

        public ShoppingListItem Item { get; }
        public IAsyncRelayCommand<ShoppingRow> DeleteCommand { get; }
        public string Name => Item.Name;
        public string QuantityDisplay => Item.Quantity.ToString("0.##");

        public bool IsChecked
        {
            get => Item.IsChecked;
            set
            {
                if (Item.IsChecked == value) return;
                Item.IsChecked = value;
                OnPropertyChanged();
                checkedChanged(this);
            }
        }

        // Puts the check mark back when saving it failed.
        public void UndoCheck()
        {
            Item.IsChecked = !Item.IsChecked;
            OnPropertyChanged(nameof(IsChecked));
        }
    }

    // The items of one department.
    public class ShoppingGroup(string departmentName, IEnumerable<ShoppingRow> rows) : List<ShoppingRow>(rows)
    {
        public string DepartmentName { get; } = departmentName;
    }
}
