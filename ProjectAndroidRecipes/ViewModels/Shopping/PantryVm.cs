using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectAndroidRecipes.Helpers;
using ProjectAndroidRecipes.Models;
using ProjectAndroidRecipes.Services;
using ProjectAndroidRecipes.Views;

namespace ProjectAndroidRecipes.ViewModels
{
    public partial class PantryVm : ObservableObject
    {
        private readonly FireBaseServices data;
        private readonly List<PantryItem> items = [];
        private List<string> boughtNames = [];
        // Loading, adding and deleting run one at a time so they don't overwrite each other.
        private readonly SemaphoreSlim gate = new(1, 1);

        [ObservableProperty]
        private string _newItemText = string.Empty;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasSuggestions))]
        private List<ShoppingSuggestion> _suggestions = [];
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasBoughtItems))]
        private List<BoughtItem> _boughtItems = [];
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsEmpty))]
        private List<PantryGroup> _groups = [];
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsEmpty))]
        private bool _isReady;
        [ObservableProperty]
        private bool _isLoading;

        public PantryVm(FireBaseServices db)
        {
            data = db;
        }

        public bool HasSuggestions => Suggestions.Count > 0;
        public bool HasBoughtItems => BoughtItems.Count > 0;
        public bool IsEmpty => IsReady && Groups.Count == 0;
        public UndoVm Undo { get; } = new();

        partial void OnNewItemTextChanged(string value) =>
            Suggestions = ShoppingSuggestion.Create(value, AddItemCommand, foodOnly: true);

        [RelayCommand]
        private async Task Load()
        {
            await gate.WaitAsync();
            IsLoading = !IsReady;
            try
            {
                var pantry = await data.GetPantryItemsAsync(GlobalConst.CollectionPantryItem);
                var shopping = await data.GetShoppingItemsAsync(GlobalConst.CollectionShoppingListItem);

                items.Clear();
                items.AddRange(pantry);
                boughtNames = shopping
                    .Where(i => i.IsChecked && ShoppingCatalog.IsFood(i.Department))
                    .OrderBy(i => i.CreatedAtUtc)
                    .Select(i => i.Name)
                    .ToList();
                Refresh();
                IsReady = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading pantry: {ex.Message}");
                await ShowAlert("שגיאה", "לא הצלחנו לטעון את המזווה, בדקו את החיבור לאינטרנט");
            }
            finally
            {
                IsLoading = false;
                gate.Release();
            }
        }

        [RelayCommand]
        private Task ShowRecipes() => PageNavigation.OpenAsync(PageNavigation.Search,
            new ShellNavigationQueryParameters { [FilterAndSearchVm.PantryKey] = true });

        // The add button and the keyboard's done key pass no name, so they add the typed text.
        [RelayCommand]
        private async Task AddItem(string? name)
        {
            name = (name ?? NewItemText)?.Trim();
            if (string.IsNullOrEmpty(name)) return;

            await gate.WaitAsync();
            try
            {
                if (IsInPantry(name))
                {
                    NewItemText = string.Empty;
                    await ShowAlert("כבר במזווה", $"{name} כבר נמצא במזווה שלכם");
                    return;
                }
                if (!await SaveItem(name))
                {
                    await ShowSaveError();
                    return;
                }
                NewItemText = string.Empty;
                Refresh();
            }
            finally
            {
                gate.Release();
            }
        }

        // Adds an item bought in the shopping list, and keeps whatever is being typed.
        [RelayCommand]
        private Task AddBought(string name) => AddBoughtNames([name]);

        [RelayCommand]
        private Task AddAllBought() => AddBoughtNames(BoughtItems.Select(b => b.Name).ToList());

        private async Task AddBoughtNames(List<string> names)
        {
            await gate.WaitAsync();
            try
            {
                bool allSaved = true;
                foreach (string name in names.Where(n => !IsInPantry(n)))
                    allSaved &= await SaveItem(name);
                Refresh();
                if (!allSaved) await ShowSaveError();
            }
            finally
            {
                gate.Release();
            }
        }

        [RelayCommand]
        private async Task DeleteItem(PantryItem item)
        {
            await gate.WaitAsync();
            try
            {
                if (!await data.DeleteItemAsync(GlobalConst.CollectionPantryItem, item.Id))
                {
                    await ShowAlert("המחיקה נכשלה", "לא הצלחנו למחוק את המצרך, בדקו את החיבור לאינטרנט");
                    return;
                }
                items.RemoveAll(i => i.Id == item.Id);
                Refresh();
                Undo.Show($"{item.IngredientName} הוסר מהמזווה", () => Restore(item));
            }
            finally
            {
                gate.Release();
            }
        }

        private async Task Restore(PantryItem item)
        {
            await gate.WaitAsync();
            try
            {
                if (await data.SavePantryItemAsync(GlobalConst.CollectionPantryItem, item)) items.Add(item);
                else await ShowSaveError();
                Refresh();
            }
            finally
            {
                gate.Release();
            }
        }

        private bool IsInPantry(string name) =>
            items.Any(i => ShoppingCatalog.IsSameItem(i.IngredientName, name));

        private async Task<bool> SaveItem(string name)
        {
            var item = new PantryItem
            {
                IngredientName = name,
                Department = ShoppingCatalog.GetDepartment(name)
            };
            if (!await data.SavePantryItemAsync(GlobalConst.CollectionPantryItem, item)) return false;
            items.Add(item);
            return true;
        }

        private void Refresh()
        {
            Groups = items
                .GroupBy(i => i.Department ?? ShoppingCatalog.OtherDepartment)
                .OrderBy(g => ShoppingCatalog.GetDepartmentOrder(g.Key))
                .Select(g => new PantryGroup(g.Key,
                    g.OrderBy(i => i.AddedAtUtc).Select(i => new PantryRow(i, DeleteItemCommand)).ToList()))
                .ToList();

            BoughtItems = boughtNames
                .Where(n => !IsInPantry(n))
                .Select(n => new BoughtItem(n, AddBoughtCommand))
                .ToList();
        }

        private static Task ShowSaveError() =>
            ShowAlert("השמירה נכשלה", "לא הצלחנו לשמור במזווה, בדקו את החיבור לאינטרנט");

        private static Task ShowAlert(string title, string message) =>
            Shell.Current.DisplayAlertAsync(title, message, "אישור");
    }
}
