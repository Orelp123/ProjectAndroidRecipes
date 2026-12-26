using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectAndroidRecipes.Helpers;
using ProjectAndroidRecipes.Models;
using ProjectAndroidRecipes.Services;

namespace ProjectAndroidRecipes.ViewModels
{
    public partial class ShopingListVm : ObservableObject
    {
        private const int MaxSuggestions = 5;

        private readonly FireBaseServices data;
        private readonly List<ShoppingRow> rows = [];
        // Loading, adding and deleting run one at a time so they don't overwrite each other.
        private readonly SemaphoreSlim gate = new(1, 1);

        [ObservableProperty]
        private string _newItemText = string.Empty;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasSuggestions))]
        private List<ShoppingSuggestion> _suggestions = [];
        [ObservableProperty]
        private List<ShoppingGroup> _departmentGroups = [];

        public ShopingListVm(FireBaseServices db)
        {
            data = db;
        }

        public bool HasSuggestions => Suggestions.Count > 0;

        partial void OnNewItemTextChanged(string value)
        {
            string typed = value?.Trim() ?? string.Empty;
            if (typed.Length == 0)
            {
                Suggestions = [];
                return;
            }

            var names = ShoppingCatalog.Suggest(typed, MaxSuggestions);
            var list = names
                .Select(n => new ShoppingSuggestion(n, n, ShoppingCatalog.GetDepartment(n), AddItemCommand))
                .ToList();

            // Not a known item: offer to add exactly what was typed.
            if (!names.Any(n => ShoppingCatalog.IsSameItem(n, typed)))
                list.Add(new ShoppingSuggestion(typed, $"הוסף \"{typed}\"", ShoppingCatalog.GetDepartment(typed), AddItemCommand));

            Suggestions = list;
        }

        [RelayCommand]
        private async Task Load()
        {
            await gate.WaitAsync();
            try
            {
                var items = await data.GetShoppingItemsAsync(GlobalConst.CollectionShoppingListItem);
                rows.Clear();
                rows.AddRange(items.Select(CreateRow));
                RefreshGroups();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading shopping list: {ex.Message}");
                await ShowAlert("שגיאה", "לא הצלחנו לטעון את הרשימה, בדוק את החיבור לאינטרנט");
            }
            finally
            {
                gate.Release();
            }
        }

        // The "+" button and the keyboard's done key pass no name, so they add the typed text.
        [RelayCommand]
        private async Task AddItem(string? name)
        {
            name = (name ?? NewItemText)?.Trim();
            if (string.IsNullOrEmpty(name)) return;

            await gate.WaitAsync();
            try
            {
                if (rows.Any(r => !r.IsChecked && ShoppingCatalog.IsSameItem(r.Name, name)))
                {
                    NewItemText = string.Empty;
                    await ShowAlert("כבר ברשימה", $"{name} כבר נמצא ברשימה שלך");
                    return;
                }

                var item = new ShoppingListItem
                {
                    Name = name,
                    Department = ShoppingCatalog.GetDepartment(name)
                };
                if (!await data.SaveShoppingItemAsync(GlobalConst.CollectionShoppingListItem, item))
                {
                    await ShowAlert("השמירה נכשלה", "לא הצלחנו להוסיף את הפריט, בדוק את החיבור לאינטרנט");
                    return;
                }

                NewItemText = string.Empty;
                rows.Add(CreateRow(item));
                RefreshGroups();
            }
            finally
            {
                gate.Release();
            }
        }

        [RelayCommand]
        private Task DeleteItem(ShoppingRow row) => DeleteRows([row]);

        [RelayCommand]
        private Task ClearChecked() => DeleteRows(rows.Where(r => r.IsChecked).ToList());

        private async Task DeleteRows(List<ShoppingRow> toDelete)
        {
            if (toDelete.Count == 0) return;

            await gate.WaitAsync();
            try
            {
                bool allDeleted = true;
                foreach (var row in toDelete)
                {
                    if (await data.DeleteShoppingItemAsync(GlobalConst.CollectionShoppingListItem, row.Item.Id))
                        rows.RemoveAll(r => r.Item.Id == row.Item.Id);
                    else
                        allDeleted = false;
                }
                RefreshGroups();
                if (!allDeleted)
                    await ShowAlert("המחיקה נכשלה", "לא הצלחנו למחוק הכול, בדוק את החיבור לאינטרנט");
            }
            finally
            {
                gate.Release();
            }
        }

        private async void SaveChecked(ShoppingRow row)
        {
            if (await data.UpdateShoppingItemAsync(GlobalConst.CollectionShoppingListItem, row.Item)) return;
            row.UndoCheck();
            await ShowAlert("השמירה נכשלה", "לא הצלחנו לעדכן את הפריט, בדוק את החיבור לאינטרנט");
        }

        private ShoppingRow CreateRow(ShoppingListItem item) => new(item, DeleteItemCommand, SaveChecked);

        private void RefreshGroups() =>
            DepartmentGroups = rows
                .GroupBy(r => r.Item.Department ?? ShoppingCatalog.OtherDepartment)
                .OrderBy(g => ShoppingCatalog.GetDepartmentOrder(g.Key))
                .Select(g => new ShoppingGroup(g.Key, g.OrderBy(r => r.Item.CreatedAtUtc)))
                .ToList();

        private static Task ShowAlert(string title, string message) =>
            Shell.Current.DisplayAlertAsync(title, message, "אישור");
    }
}
