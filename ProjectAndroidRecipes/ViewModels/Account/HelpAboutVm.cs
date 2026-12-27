using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectAndroidRecipes.Helpers;
using ProjectAndroidRecipes.Models;
using ProjectAndroidRecipes.Services;

namespace ProjectAndroidRecipes.ViewModels
{
    // One question. Tapping it shows or hides the answer.
    public partial class HelpItem(string question, string answer) : ObservableObject
    {
        public string Question { get; } = question;
        public string Answer { get; } = answer;

        [ObservableProperty]
        private bool _isOpen;

        [RelayCommand]
        private void Toggle() => IsOpen = !IsOpen;
    }

    public partial class HelpAboutVm : ObservableObject
    {
        private static readonly HelpItem[] All =
        [
            new("איך שומרים מתכון?", "פותחים מתכון ומקישים על הסימנייה למעלה. אפשר לבחור אוסף קיים או ליצור חדש. כל האוספים נמצאים בפרופיל, תחת \"האוספים שלי\"."),
            new("איך יוצרים רשימת קניות?", "פותחים מתכון ומקישים על \"הוספה לרשימת הקניות\". מה שכבר יש במזווה לא יתווסף. אפשר גם להקליד פריטים ישירות ברשימה."),
            new("איך מוצאים מתכון לפי מה שיש בבית?", "מוסיפים את המצרכים למזווה ומקישים על \"הצגת מתכונים מתאימים\". ראשונים יופיעו המתכונים שחסרים להם הכי מעט מצרכים."),
            new("איך מוסיפים מתכון משלי?", "בוחרים בתפריט \"הוספה ועריכת מתכון\". אפשר לשמור טיוטה ולהמשיך אחר כך, או לפרסם. מתכון חדש מופיע לכולם אחרי שהוא מאושר."),
            new("איך עורכים או מוחקים מתכון?", "בפרופיל, תחת \"המתכונים שלי\", פותחים את המתכון ומקישים על \"עריכת המתכון\". כפתור המחיקה נמצא בתחתית הטופס."),
            new("שכחתי סיסמה, מה עושים?", "בדף ההתחברות מקישים על \"שכחתם סיסמה?\" ושולחים בקשה. נקבע סיסמה חדשה ונחזור אליכם."),
        ];

        private readonly FireBaseServices data;
        private readonly UserSession session;

        [ObservableProperty]
        private string _searchText = string.Empty;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasNoItems))]
        private List<HelpItem> _items = [.. All];

        public HelpAboutVm(FireBaseServices db, UserSession userSession)
        {
            data = db;
            session = userSession;
        }

        public bool HasNoItems => Items.Count == 0;
        public string VersionText => $"גרסה {AppInfo.Current.VersionString}";

        partial void OnSearchTextChanged(string value)
        {
            var words = (value ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries);
            Items = All.Where(i => words.All(w => i.Question.Contains(w) || i.Answer.Contains(w))).ToList();
        }

        // The message waits on the admin page, with the reports.
        [RelayCommand]
        private async Task Contact()
        {
            string? text = await Shell.Current.DisplayPromptAsync("הודעה לתמיכה",
                session.IsSignedIn ? "במה אפשר לעזור?" : "במה אפשר לעזור? כתבו גם איך לחזור אליכם", "שליחה", "ביטול", maxLength: 500);
            if (!InputCheck.IsFilled(text)) return;
            var message = new ContentReport { ReporterId = session.UserId, Reason = ReportReason.Other, Details = text.Trim() };
            if (await data.SaveReportAsync(message)) await Shell.Current.DisplayAlertAsync("ההודעה נשלחה", "תודה, נקרא אותה בקרוב", "אישור");
            else await CollectionService.ShowSaveError();
        }

        [RelayCommand]
        private Task ShowTerms() => Shell.Current.DisplayAlertAsync("תנאי שימוש",
            "פרסמו רק מתכונים ותמונות שלכם, או כאלה שמותר לכם לשתף. מתכונים נבדקים לפני שהם מופיעים לכולם, ותוכן פוגעני יוסר. " +
            "סימוני התזונה מחושבים לפי שמות המצרכים, ולכן באלרגיה חשוב לבדוק גם את האריזות.", "סגירה");

        [RelayCommand]
        private Task ShowPrivacy() => Shell.Current.DisplayAlertAsync("מדיניות פרטיות",
            "במסד הנתונים של האפליקציה נשמרים פרטי החשבון שמסרתם, המתכונים והאוספים שלכם, רשימת הקניות, המזווה והודעות ששלחתם. " +
            "שם המשתמש מופיע ליד מתכונים שפרסמתם. ההגדרות והמתכונים שנצפו לאחרונה נשמרים רק בטלפון.", "סגירה");
    }
}
