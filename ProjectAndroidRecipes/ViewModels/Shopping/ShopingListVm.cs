using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectAndroidRecipes.Helpers;
using ProjectAndroidRecipes.Models;
using ProjectAndroidRecipes.Services;
using ProjectAndroidRecipes.Views;

namespace ProjectAndroidRecipes.ViewModels
{
    public partial class ShopingListVm : ObservableObject
    {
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
        [ObservableProperty]
        private bool _isReady;
        [ObservableProperty]
        private bool _isLoading;

        public ShopingListVm(FireBaseServices db)
        {
            data = db;
        }

        public bool HasSuggestions => Suggestions.Count > 0;
        public bool HasChecked => rows.Any(r => r.IsChecked);
        public UndoVm Undo { get; } = new();

        partial void OnNewItemTextChanged(string value) =>
            Suggestions = ShoppingSuggestion.Create(value, AddItemCommand);

        [RelayCommand]
        private async Task Load()
        {
            await gate.WaitAsync();
            IsLoading = !IsReady;
            try
            {
                var items = await data.GetShoppingItemsAsync(GlobalConst.CollectionShoppingListItem);
                rows.Clear();
                rows.AddRange(items.Select(CreateRow));
                RefreshGroups();
                IsReady = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading shopping list: {ex.Message}");
                await ShowAlert("שגיאה", "לא הצלחנו לטעון את הרשימה, בדקו את החיבור לאינטרנט");
            }
            finally
            {
                IsLoading = false;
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
                    await ShowAlert("כבר ברשימה", $"{name} כבר נמצא ברשימה שלכם");
                    return;
                }

                var item = new ShoppingListItem
                {
                    Name = name,
                    Department = ShoppingCatalog.GetDepartment(name)
                };
                if (!await data.SaveShoppingItemAsync(GlobalConst.CollectionShoppingListItem, item))
                {
                    await ShowAlert("השמירה נכשלה", "לא הצלחנו להוסיף את הפריט, בדקו את החיבור לאינטרנט");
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
        private async Task ClearChecked()
        {
            var bought = rows.Where(r => r.IsChecked).ToList();
            if (bought.Count == 0) return;
            string title = bought.Count == 1 ? "למחוק את הפריט שסומן?" : $"למחוק {bought.Count} פריטים שסומנו?";
            if (await Shell.Current.DisplayAlertAsync(title, "שאר הרשימה תישאר", "מחיקה", "ביטול")) await DeleteRows(bought);
        }

        [RelayCommand]
        private Task ChooseRecipe() => PageNavigation.OpenAsync(PageNavigation.Search);

        [RelayCommand]
        private async Task ChangeQuantity(ShoppingRow row)
        {
            string? text = await Shell.Current.DisplayPromptAsync(row.Name, "כמה לקנות?", "שמירה", "ביטול",
                keyboard: Keyboard.Numeric, initialValue: row.Item.Quantity.ToString("0.##", CultureInfo.InvariantCulture));
            if (text == null) return;
            if (!decimal.TryParse(text.Replace(',', '.'), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal quantity) || quantity <= 0)
            {
                await ShowAlert("כמות לא תקינה", "הקלידו מספר גדול מאפס");
                return;
            }
            decimal before = row.Item.Quantity;
            row.Item.Quantity = quantity;
            if (!await data.UpdateShoppingItemAsync(GlobalConst.CollectionShoppingListItem, row.Item))
            {
                row.Item.Quantity = before;
                await ShowAlert("השמירה נכשלה", "לא הצלחנו לעדכן את הכמות, בדקו את החיבור לאינטרנט");
            }
            row.QuantityChanged();
        }

        private async Task DeleteRows(List<ShoppingRow> toDelete)
        {
            if (toDelete.Count == 0) return;

            await gate.WaitAsync();
            try
            {
                var deleted = new List<ShoppingListItem>();
                foreach (var row in toDelete)
                {
                    if (await data.DeleteItemAsync(GlobalConst.CollectionShoppingListItem, row.Item.Id))
                    {
                        rows.RemoveAll(r => r.Item.Id == row.Item.Id);
                        deleted.Add(row.Item);
                    }
                }
                RefreshGroups();
                if (deleted.Count > 0)
                    Undo.Show(deleted.Count == 1 ? $"{deleted[0].Name} נמחק" : $"{deleted.Count} פריטים נמחקו", () => Restore(deleted));
                if (deleted.Count < toDelete.Count)
                    await ShowAlert("המחיקה נכשלה", "לא הצלחנו למחוק הכול, בדקו את החיבור לאינטרנט");
            }
            finally
            {
                gate.Release();
            }
        }

        private async Task Restore(List<ShoppingListItem> items)
        {
            await gate.WaitAsync();
            try
            {
                bool allSaved = true;
                foreach (var item in items)
                {
                    if (await data.SaveShoppingItemAsync(GlobalConst.CollectionShoppingListItem, item)) rows.Add(CreateRow(item));
                    else allSaved = false;
                }
                RefreshGroups();
                if (!allSaved) await ShowAlert("השחזור נכשל", "לא הצלחנו להחזיר הכול, בדקו את החיבור לאינטרנט");
            }
            finally
            {
                gate.Release();
            }
        }

        private async void SaveChecked(ShoppingRow row)
        {
            PlaceChecked(row);
            if (await data.UpdateShoppingItemAsync(GlobalConst.CollectionShoppingListItem, row.Item)) return;
            row.UndoCheck();
            PlaceChecked(row);
            await ShowAlert("השמירה נכשלה", "לא הצלחנו לעדכן את הפריט, בדקו את החיבור לאינטרנט");
        }

        // Moves the row after the check mark was drawn, because the list can't change while it is handling the tap.
        private void PlaceChecked(ShoppingRow row)
        {
            OnPropertyChanged(nameof(HasChecked));
            Shell.Current.Dispatcher.Dispatch(() => DepartmentGroups.FirstOrDefault(g => g.Contains(row))?.MoveToPlace(row));
        }

        private ShoppingRow CreateRow(ShoppingListItem item) => new(item, DeleteItemCommand, ChangeQuantityCommand, SaveChecked);

        private void RefreshGroups()
        {
            DepartmentGroups = rows
                .GroupBy(r => r.Item.Department ?? ShoppingCatalog.OtherDepartment)
                .OrderBy(g => ShoppingCatalog.GetDepartmentOrder(g.Key))
                .Select(g => new ShoppingGroup(g.Key, ShoppingGroup.Sort(g)))
                .ToList();
            OnPropertyChanged(nameof(HasChecked));
        }

        private static Task ShowAlert(string title, string message) =>
            Shell.Current.DisplayAlertAsync(title, message, "אישור");
    }
}
