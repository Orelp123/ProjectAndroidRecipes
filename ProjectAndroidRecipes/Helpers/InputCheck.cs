using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.RegularExpressions;
using ProjectAndroidRecipes.Models;

namespace ProjectAndroidRecipes.Helpers
{
    // Checks what the user typed.
    public static partial class InputCheck
    {
        public const int MinPasswordLength = 8;

        public static bool IsFilled([NotNullWhen(true)] string? text) => !string.IsNullOrWhiteSpace(text);

        public static bool IsEmail([NotNullWhen(true)] string? text) => text != null && EmailPattern().IsMatch(text);

        // People log in with their name or their email, so a name can't be someone's email either.
        public static bool IsNameTaken(IEnumerable<User> users, string name) =>
            users.Any(u => IsSame(u.UserName, name) || IsSame(u.Email, name));

        public static bool IsEmailTaken(IEnumerable<User> users, string email) => users.Any(u => IsSame(u.Email, email));

        // What has to be fixed in a new password, or empty when it's fine. Not for logging in: older passwords may be simpler.
        public static string FindPasswordMistake(string? password) =>
            !IsLongEnough(password) ? $"הסיסמה צריכה להיות באורך {MinPasswordLength} תווים לפחות"
            : !HasLetter(password) ? "הוסיפו לסיסמה לפחות אות אחת"
            : !HasDigit(password) ? "הוסיפו לסיסמה לפחות ספרה אחת"
            : string.Empty;

        // The rules, with a check mark next to each one that the password already meets.
        public static string GetPasswordGuide(string? password)
        {
            string guide = string.Join('\n',
                Mark(IsLongEnough(password), $"לפחות {MinPasswordLength} תווים"),
                Mark(HasLetter(password), "לפחות אות אחת"),
                Mark(HasDigit(password), "לפחות ספרה אחת"),
                Mark(HasSymbol(password), "סימן כמו ! או ? (מומלץ)"));
            if (string.IsNullOrEmpty(password)) return guide;

            string strength = FindPasswordMistake(password).Length > 0 ? "חלשה" : HasSymbol(password) ? "חזקה" : "בינונית";
            return $"{guide}\nחוזק הסיסמה: {strength}";
        }

        // A whole number above zero, such as minutes or servings.
        public static bool TryReadNumber(string? text, out int value) => int.TryParse(text, out value) && value > 0;

        // An amount such as 1.5 or 1,5. Zero is allowed, a minus sign isn't.
        public static bool TryReadQuantity(string? text, out decimal value) =>
            decimal.TryParse(text?.Replace(',', '.'), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out value);

        private static bool IsLongEnough(string? text) => text?.Length >= MinPasswordLength;
        private static bool HasLetter(string? text) => text?.Any(char.IsLetter) == true;
        private static bool HasDigit(string? text) => text?.Any(char.IsDigit) == true;
        private static bool HasSymbol(string? text) => text?.Any(c => !char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c)) == true;
        private static string Mark(bool isMet, string rule) => $"{(isMet ? "✓" : "○")} {rule}";
        private static bool IsSame(string? a, string? b) => string.Equals(a?.Trim(), b?.Trim(), StringComparison.OrdinalIgnoreCase);

        [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
        private static partial Regex EmailPattern();
    }
}
