using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectAndroidRecipes.Helpers;
using ProjectAndroidRecipes.Services;
using ProjectAndroidRecipes.Views;

namespace ProjectAndroidRecipes.ViewModels
{
    // Every choice is saved right away, on this phone.
    public partial class SettingsVm : ObservableObject
    {
        private static readonly Dictionary<string, AppTheme> Themes = new()
        {
            ["כמו בטלפון"] = AppTheme.Unspecified,
            ["בהיר"] = AppTheme.Light,
            ["כהה"] = AppTheme.Dark,
        };

        private readonly UserSession session;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(FoodText))]
        private bool _isFoodOpen;
        [ObservableProperty]
        private bool _showMessages = AppPreferences.ShowMessages;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(FoodText))]
        private string _avoidedText = string.Join(", ", AppPreferences.AvoidedIngredients);

        public SettingsVm(UserSession userSession)
        {
            session = userSession;
            var chosen = AppPreferences.Diets;
            Diets = DietGuide.All.Select(d => new FilterChip(d, SaveDiets) { IsOn = chosen.Contains(d) }).ToList();
        }

        public List<FilterChip> Diets { get; }
        public bool IsSignedIn => session.IsSignedIn;
        public bool IsSignedOut => !IsSignedIn;
        public string UserName => session.UserName;
        public string ThemeText => Themes.First(t => t.Value == AppPreferences.Theme).Key;
        public string FoodText
        {
            get
            {
                var chosen = AppPreferences.Diets.Concat(AppPreferences.AvoidedIngredients.Select(a => $"בלי {a}")).ToList();
                return IsFoodOpen || chosen.Count == 0 ? string.Empty : string.Join(", ", chosen);
            }
        }

        partial void OnShowMessagesChanged(bool value) => AppPreferences.ShowMessages = value;

        partial void OnAvoidedTextChanged(string value) => AppPreferences.AvoidedIngredients = (value ?? string.Empty)
            .Split([',', '،'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Distinct().ToList();

        // Diets is still empty while the first chips are created with their saved choice.
        private void SaveDiets()
        {
            if (Diets == null) return;
            AppPreferences.Diets = Diets.Where(d => d.IsOn).Select(d => d.Name).ToList();
            OnPropertyChanged(nameof(FoodText));
        }

        // Runs every time the page appears, because people log in and out on other pages.
        [RelayCommand]
        private void Load()
        {
            OnPropertyChanged(nameof(IsSignedIn));
            OnPropertyChanged(nameof(IsSignedOut));
            OnPropertyChanged(nameof(UserName));
        }

        [RelayCommand]
        private Task OpenAccount() => PageNavigation.OpenAsync(PageNavigation.Profile);

        [RelayCommand]
        private void ToggleFood() => IsFoodOpen = !IsFoodOpen;

        [RelayCommand]
        private async Task ChooseTheme()
        {
            string choice = await Shell.Current.DisplayActionSheetAsync("מראה האפליקציה", "ביטול", null, Themes.Keys.ToArray());
            if (choice == null || !Themes.TryGetValue(choice, out var theme)) return;
            AppPreferences.Theme = theme;
            OnPropertyChanged(nameof(ThemeText));
        }

        [RelayCommand]
        private Task SignIn() => PageNavigation.OpenAsync(PageNavigation.SignIn);

        [RelayCommand]
        private Task SignOut() => session.AskSignOutAsync();
    }
}
