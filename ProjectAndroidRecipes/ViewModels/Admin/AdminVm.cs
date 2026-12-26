using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectAndroidRecipes.Helpers;
using ProjectAndroidRecipes.Models;
using ProjectAndroidRecipes.Services;
using ProjectAndroidRecipes.Views;

namespace ProjectAndroidRecipes.ViewModels
{
    public enum AdminSection { Overview, Users, Reports, Settings }

    // The admin page shows one section at a time. Recipes have a page of their own.
    public partial class AdminVm : ObservableObject
    {
        private const string BlockText = "חסימת המשתמש";
        private const string SuspendText = "השעיה לשבוע";
        private const string ActivateText = "החזרה לפעילות";
        private const string PasswordText = "קביעת סיסמה חדשה";
        private const int SuspensionDays = 7;

        private readonly FireBaseServices data;
        private readonly UserSession session;
        // Loading and saving run one at a time so they don't overwrite each other.
        private readonly SemaphoreSlim gate = new(1, 1);
        private List<User> users = [];
        private List<Recipe> recipes = [];
        private List<ContentReport> reports = [];
        private AppSettings settings = new();
        // True while the switches are set from the database, so that isn't saved back.
        private bool isApplyingSettings;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsOverview), nameof(IsUsers), nameof(IsReports), nameof(IsSettings))]
        private AdminSection _section = AdminSection.Overview;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasNoActivity), nameof(HasNoUsers), nameof(HasNoReports))]
        private bool _isLoaded;

        // A dash is shown until the numbers arrive.
        [ObservableProperty]
        private string _userCount = "–";
        [ObservableProperty]
        private string _recipeCount = "–";
        [ObservableProperty]
        private string _pendingRecipeCount = "–";
        [ObservableProperty]
        private string _openReportCount = "–";
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasNoActivity))]
        private List<AdminActivity> _activity = [];

        [ObservableProperty]
        private string _userSearchText = string.Empty;
        [ObservableProperty]
        private int _userFilterIndex;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasUsers), nameof(HasNoUsers))]
        private List<AdminUserRow> _userRows = [];

        [ObservableProperty]
        private int _reportFilterIndex;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasNoReports))]
        private List<AdminReportRow> _reportRows = [];

        [ObservableProperty]
        private bool _maintenanceMode;
        [ObservableProperty]
        private string _categoriesText = string.Empty;
        [ObservableProperty]
        private bool _isMessageOpen;
        [ObservableProperty]
        private string _messageTitle = string.Empty;
        [ObservableProperty]
        private string _messageText = string.Empty;

        public AdminVm(FireBaseServices db, UserSession userSession)
        {
            data = db;
            session = userSession;
        }

        public bool IsOverview => Section == AdminSection.Overview;
        public bool IsUsers => Section == AdminSection.Users;
        public bool IsReports => Section == AdminSection.Reports;
        public bool IsSettings => Section == AdminSection.Settings;

        public bool HasUsers => UserRows.Count > 0;
        public bool HasNoUsers => IsLoaded && UserRows.Count == 0;
        public bool HasNoReports => IsLoaded && ReportRows.Count == 0;
        public bool HasNoActivity => IsLoaded && Activity.Count == 0;

        partial void OnUserSearchTextChanged(string value) => RefreshUsers();
        partial void OnUserFilterIndexChanged(int value) => RefreshUsers();
        partial void OnReportFilterIndexChanged(int value) => RefreshReports();
        partial void OnMaintenanceModeChanged(bool value) => SaveSwitches();

        [RelayCommand]
        private void ShowSection(AdminSection section) => Section = section;

        [RelayCommand]
        private Task OpenRecipes() => PageNavigation.OpenAsync(PageNavigation.ManageRecipes);

        [RelayCommand]
        private void ToggleMessage() => IsMessageOpen = !IsMessageOpen;

        [RelayCommand]
        private async Task Load()
        {
            await gate.WaitAsync();
            try
            {
                var usersTask = data.GetUsersAsync(GlobalConst.CollectionUsers);
                var recipesTask = data.GetRecipesAsync(GlobalConst.CollectionRecipes);
                var reportsTask = data.GetReportsAsync(GlobalConst.CollectionContentReport);
                var settingsTask = data.GetAppSettingsAsync(GlobalConst.CollectionAppSettings);
                await Task.WhenAll(usersTask, recipesTask, reportsTask, settingsTask);

                users = usersTask.Result;
                recipes = recipesTask.Result;
                reports = reportsTask.Result;
                settings = settingsTask.Result ?? new AppSettings();
                RefreshAll();
                IsLoaded = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading admin page: {ex.Message}");
                await ShowAlert("שגיאה", "לא הצלחנו לטעון את נתוני הניהול, בדקו את החיבור לאינטרנט");
            }
            finally
            {
                gate.Release();
            }
        }

        [RelayCommand]
        private async Task ShowUserDetails(AdminUserRow row)
        {
            bool isActive = row.User.CurrentStatus() == UserStatus.Active;
            string title = $"{row.Name}\n{row.Email}\nהצטרפות: {row.User.CreatedAtUtc.ToLocalTime():d.M.yyyy} · {row.StatusText}";
            string choice = isActive
                ? await Shell.Current.DisplayActionSheetAsync(title, "סגירה", BlockText, SuspendText, PasswordText)
                : await Shell.Current.DisplayActionSheetAsync(title, "סגירה", null, ActivateText, PasswordText);

            if (choice == BlockText) await SetUserStatus(row.User, UserStatus.Blocked);
            else if (choice == SuspendText) await SetUserStatus(row.User, UserStatus.Suspended, DateTime.UtcNow.AddDays(SuspensionDays));
            else if (choice == ActivateText) await SetUserStatus(row.User, UserStatus.Active);
            else if (choice == PasswordText) await SetPassword(row);
        }

        // Whoever can do this can enter any account, so it needs a logged in user whose role is Admin.
        private async Task SetPassword(AdminUserRow row)
        {
            try
            {
                if ((await session.LoadUserAsync())?.Role != UserRole.Admin)
                {
                    await ShowAlert("רק למנהלים", "כדי לקבוע סיסמה צריך להיות מחוברים לחשבון שהתפקיד שלו הוא מנהל");
                    return;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error checking the role: {ex.Message}");
                await ShowSaveError();
                return;
            }

            string? password = await Shell.Current.DisplayPromptAsync($"סיסמה חדשה ל{row.Name}",
                $"לפחות {RegisterVm.MinPasswordLength} תווים. מסרו אותה רק אחרי שווידאתם מי ביקש", "שמירה", "ביטול");
            if (password == null) return;
            if (password.Length < RegisterVm.MinPasswordLength)
            {
                await ShowAlert("הסיסמה קצרה מדי", $"צריך לפחות {RegisterVm.MinPasswordLength} תווים");
                return;
            }
            if (await data.UpdateFieldsAsync(GlobalConst.CollectionUsers, row.User.Id, new { Password = password }))
                await ShowAlert("הסיסמה הוחלפה", $"{row.Name} יכולים להתחבר עם הסיסמה החדשה");
            else
                await ShowSaveError();
        }

        private async Task SetUserStatus(User user, UserStatus status, DateTime? until = null)
        {
            await gate.WaitAsync();
            try
            {
                if (!await data.UpdateFieldsAsync(GlobalConst.CollectionUsers, user.Id, new { Status = status, SuspendedUntilUtc = until }))
                {
                    await ShowSaveError();
                    return;
                }
                // A load may have replaced the list while the details were open.
                foreach (var u in users.Where(u => u.Id == user.Id))
                {
                    u.Status = status;
                    u.SuspendedUntilUtc = until;
                }
                RefreshUsers();
            }
            finally
            {
                gate.Release();
            }
        }

        [RelayCommand]
        private Task DismissReport(AdminReportRow row) => CloseReport(row.Report, ReportStatus.Dismissed);

        [RelayCommand]
        private async Task RemoveReported(AdminReportRow row)
        {
            bool confirmed = await Shell.Current.DisplayAlertAsync("הסרת התוכן",
                $"{row.Target} יוסתר מהמשתמשים", "הסרת התוכן", "ביטול");
            if (confirmed) await CloseReport(row.Report, ReportStatus.ContentRemoved);
        }

        // Removing content hides the recipe and keeps it in the database, so it can be restored.
        private async Task CloseReport(ContentReport report, ReportStatus status)
        {
            await gate.WaitAsync();
            try
            {
                if (status == ReportStatus.ContentRemoved)
                {
                    if (!await data.UpdateRecipeAsync(report.RecipeId ?? string.Empty,
                        new { Status = RecipeStatus.Hidden }))
                    {
                        await ShowSaveError();
                        return;
                    }
                    foreach (var r in recipes.Where(r => r.Id == report.RecipeId)) r.Status = RecipeStatus.Hidden;
                }

                if (await data.UpdateFieldsAsync(GlobalConst.CollectionContentReport, report.Id,
                    new { Status = status, ResolvedAtUtc = DateTime.UtcNow }))
                {
                    foreach (var r in reports.Where(r => r.Id == report.Id)) r.Status = status;
                }
                else
                {
                    await ShowSaveError();
                }
                RefreshAll();
            }
            finally
            {
                gate.Release();
            }
        }

        private async void SaveSwitches()
        {
            if (isApplyingSettings) return;
            await SaveSettings(MaintenanceMode, null);
        }

        [RelayCommand]
        private async Task EditCategories()
        {
            string? text = await Shell.Current.DisplayPromptAsync("קטגוריות", "הפרידו בין הקטגוריות בפסיק",
                "שמירה", "ביטול", initialValue: string.Join(", ", GetCategories()));
            if (text == null) return;

            var categories = text.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
                .Distinct().ToList();
            if (categories.Count == 0)
            {
                await ShowAlert("חסרה קטגוריה", "הקלידו לפחות קטגוריה אחת");
                return;
            }
            await SaveSettings(null, categories);
        }

        // Values that are null stay as they are.
        private async Task SaveSettings(bool? maintenance, List<string>? categories)
        {
            await gate.WaitAsync();
            try
            {
                var changed = new AppSettings
                {
                    MaintenanceMode = maintenance ?? settings.MaintenanceMode,
                    AllowComments = settings.AllowComments,
                    Categories = categories ?? settings.Categories
                };
                // Without a load first, saving would replace settings that were never read.
                if (IsLoaded && await data.SaveAppSettingsAsync(GlobalConst.CollectionAppSettings, changed))
                    settings = changed;
                else
                    await ShowSaveError();
                ApplySettings();
            }
            finally
            {
                gate.Release();
            }
        }

        [RelayCommand]
        private async Task SendMessage()
        {
            if (string.IsNullOrWhiteSpace(MessageTitle) || string.IsNullOrWhiteSpace(MessageText))
            {
                await ShowAlert("ההודעה לא מלאה", "הקלידו כותרת ותוכן להודעה");
                return;
            }
            if (!await Shell.Current.DisplayAlertAsync("שליחת הודעה", $"לשלוח את \"{MessageTitle.Trim()}\" לכל המשתמשים?", "שליחה", "ביטול"))
                return;
            if (await SaveMessage())
                await ShowAlert("ההודעה נשלחה", "היא תופיע למשתמשים בדף הבית");
            else
                await ShowSaveError();
        }

        private async Task<bool> SaveMessage()
        {
            var message = new Notification { Title = MessageTitle.Trim(), Message = MessageText.Trim() };
            if (!await data.SaveNotificationAsync(GlobalConst.CollectionNotification, message)) return false;
            MessageTitle = MessageText = string.Empty;
            IsMessageOpen = false;
            return true;
        }

        private void RefreshAll()
        {
            UserCount = users.Count.ToString("N0");
            RecipeCount = recipes.Count.ToString("N0");
            PendingRecipeCount = recipes.Count(r => r.Status == RecipeStatus.PendingApproval).ToString("N0");
            OpenReportCount = reports.Count(r => r.Status == ReportStatus.Pending).ToString("N0");

            // Recipes that came with the app have no author, so they aren't activity.
            Activity = users.Select(u => new AdminActivity($"משתמש חדש: {u.UserName}", u.CreatedAtUtc))
                .Concat(recipes
                    .Where(r => r.Status != RecipeStatus.Draft && !r.Id.StartsWith(StarterRecipes.IdPrefix))
                    .Select(r => new AdminActivity($"מתכון חדש: {r.Title}", r.CreatedAtUtc)))
                .OrderByDescending(a => a.AtUtc)
                .Take(5)
                .ToList();

            RefreshUsers();
            RefreshReports();
            ApplySettings();
        }

        private void RefreshUsers()
        {
            string search = UserSearchText?.Trim() ?? string.Empty;
            UserRows = users
                .Where(u => UserFilterIndex switch
                {
                    1 => u.CurrentStatus() == UserStatus.Active,
                    2 => u.CurrentStatus() == UserStatus.Suspended,
                    3 => u.CurrentStatus() == UserStatus.Blocked,
                    _ => true
                })
                .Where(u => search.Length == 0 ||
                    (u.UserName ?? string.Empty).Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    (u.Email ?? string.Empty).Contains(search, StringComparison.OrdinalIgnoreCase))
                .OrderBy(u => u.UserName, StringComparer.CurrentCultureIgnoreCase)
                .Select(u => new AdminUserRow(u, ShowUserDetailsCommand))
                .ToList();
        }

        private void RefreshReports()
        {
            ReportRows = reports
                .Where(r => r.Status == ReportStatus.Pending)
                .Where(r => ReportFilterIndex switch
                {
                    1 => r.RecipeId != null && r.ReviewId == null,
                    2 => r.RecipeId == null,
                    _ => true
                })
                .OrderByDescending(r => r.CreatedAtUtc)
                .Select(CreateReportRow)
                .ToList();
        }

        private AdminReportRow CreateReportRow(ContentReport report)
        {
            var recipe = recipes.FirstOrDefault(r => r.Id == report.RecipeId);
            string reporter = users.FirstOrDefault(u => u.Id == report.ReporterId)?.UserName ?? "אורח";
            string target = report.ReviewId != null ? "תגובה"
                : recipe != null ? $"המתכון {recipe.Title}"
                : report.ReportedUserId != null
                    ? $"המשתמש {users.FirstOrDefault(u => u.Id == report.ReportedUserId)?.UserName}"
                    : report.RecipeId != null ? "מתכון שנמחק"
                : string.Empty;
            return new AdminReportRow(report, target, reporter, recipe != null && report.ReviewId == null,
                DismissReportCommand, RemoveReportedCommand);
        }

        private void ApplySettings()
        {
            isApplyingSettings = true;
            MaintenanceMode = settings.MaintenanceMode;
            isApplyingSettings = false;
            CategoriesText = string.Join(" · ", GetCategories());
        }

        // Until categories are saved, the recipe form uses these.
        private List<string> GetCategories() => settings.Categories is { Count: > 0 } saved
            ? saved
            : RecipeEditingVm.DefaultCategories.ToList();

        private static Task ShowSaveError() =>
            ShowAlert("השמירה נכשלה", "לא הצלחנו לשמור את השינוי, בדקו את החיבור לאינטרנט");

        private static Task ShowAlert(string title, string message) =>
            Shell.Current.DisplayAlertAsync(title, message, "אישור");
    }
}
