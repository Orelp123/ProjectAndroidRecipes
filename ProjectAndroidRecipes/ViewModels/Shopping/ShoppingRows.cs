using System.Collections.ObjectModel;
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
                list.Add(new ShoppingSuggestion(typed, $"הוספת \"{typed}\"", ShoppingCatalog.GetDepartment(typed), addCommand));

            return list;
        }
    }

    // One item in the list.
    public class ShoppingRow : ObservableObject
    {
        private readonly Action<ShoppingRow> checkedChanged;

        public ShoppingRow(ShoppingListItem item, IAsyncRelayCommand<ShoppingRow> deleteCommand, IAsyncRelayCommand<ShoppingRow> quantityCommand, Action<ShoppingRow> checkedChanged)
        {
            Item = item;
            DeleteCommand = deleteCommand;
            QuantityCommand = quantityCommand;
            this.checkedChanged = checkedChanged;
        }

        public ShoppingListItem Item { get; }
        public IAsyncRelayCommand<ShoppingRow> DeleteCommand { get; }
        public IAsyncRelayCommand<ShoppingRow> QuantityCommand { get; }
        public string Name => Item.Name;
        public string QuantityDisplay => MeasurementUnits.DescribeAmount(Item.Quantity, Item.Unit);
        public string QuantityHint => $"שינוי הכמות של {Name}";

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

        public void QuantityChanged() => OnPropertyChanged(nameof(QuantityDisplay));

        // Puts the check mark back when saving it failed.
        public void UndoCheck()
        {
            Item.IsChecked = !Item.IsChecked;
            OnPropertyChanged(nameof(IsChecked));
        }
    }

    // The items of one department.
    public class ShoppingGroup(string departmentName, IEnumerable<ShoppingRow> rows) : ObservableCollection<ShoppingRow>(rows)
    {
        public string DepartmentName { get; } = departmentName;

        // What was already bought goes to the end of its department.
        public static IEnumerable<ShoppingRow> Sort(IEnumerable<ShoppingRow> rows) =>
            rows.OrderBy(r => r.IsChecked).ThenBy(r => r.Item.CreatedAtUtc);

        public void MoveToPlace(ShoppingRow row)
        {
            int from = IndexOf(row), to = Sort(this).ToList().IndexOf(row);
            if (from >= 0 && from != to) Move(from, to);
        }
    }
}
