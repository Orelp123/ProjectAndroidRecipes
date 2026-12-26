using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using ProjectAndroidRecipes.Models;

namespace ProjectAndroidRecipes.ViewModels
{
    // One line in the suggestions box under the "add item" field.
    public record ShoppingSuggestion(string Name, string Text, string Department, ICommand AddCommand);

    // One item in the list.
    public class ShoppingRow : ObservableObject
    {
        private readonly Action<ShoppingRow> checkedChanged;

        public ShoppingRow(ShoppingListItem item, ICommand deleteCommand, Action<ShoppingRow> checkedChanged)
        {
            Item = item;
            DeleteCommand = deleteCommand;
            this.checkedChanged = checkedChanged;
        }

        public ShoppingListItem Item { get; }
        public ICommand DeleteCommand { get; }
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
