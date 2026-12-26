namespace ProjectAndroidRecipes.Helpers;

// Known shopping items by department. Used for suggestions while typing and
// for choosing a department automatically. Add items or departments here.
public static class ShoppingCatalog
{
    public const string OtherDepartment = "אחר";

    private static readonly (string Department, string[] Items)[] Catalog =
    [
        ("פירות וירקות", [
            "עגבניות", "עגבניות שרי", "מלפפונים", "בצל", "בצל ירוק", "בצל סגול", "שום", "תפוחי אדמה", "בטטה", "גזר",
            "פלפל", "פלפל אדום", "פלפל ירוק", "פלפל חריף", "חסה", "כרוב", "כרובית", "ברוקולי", "קישואים", "חציל", "דלעת",
            "פטריות", "תרד", "סלרי", "סלק", "צנונית", "תירס טרי", "אבוקדו", "לימון", "תפוחים", "בננות", "תפוזים",
            "קלמנטינות", "אגסים", "ענבים", "אבטיח", "מלון", "תותים", "אוכמניות", "אפרסקים", "שזיפים", "מנגו", "אננס",
            "קיווי", "רימון", "פטרוזיליה", "כוסברה", "שמיר", "נענע", "בזיליקום", "ג'ינג'ר"]),
        ("מוצרי חלב וביצים", [
            "חלב", "חלב סויה", "חלב שקדים", "ביצים", "חמאה", "גבינה", "גבינה לבנה", "גבינה צהובה", "גבינת שמנת", "גבינה בולגרית",
            "קוטג'", "מוצרלה", "פרמזן", "פטה", "שמנת מתוקה", "שמנת חמוצה", "יוגורט", "לבנה", "מעדן חלב", "מרגרינה"]),
        ("בשר, עוף ודגים", [
            "עוף", "חזה עוף", "כרעיים", "כנפיים", "עוף שלם", "שניצל", "בשר", "בשר טחון", "סטייק", "אנטריקוט", "צלי בקר", "כבש", "הודו",
            "נקניקיות", "נקניק", "פסטרמה", "קבב", "המבורגר", "סלמון", "דג", "פילה אמנון", "דניס"]),
        ("לחם ומאפים", [
            "לחם", "לחם מלא", "חלה", "פיתות", "לחמניות", "בגט", "טורטיות", "קרואסון", "עוגה", "בורקס", "פריכיות", "קרקרים"]),
        ("מזווה ותבלינים", [
            "אורז", "פסטה", "ספגטי", "פתיתים", "קוסקוס", "בורגול", "קינואה", "קמח", "קמח מלא", "קמח תירס", "סוכר",
            "סוכר חום", "אבקת סוכר", "סוכר וניל", "אבקת אפייה", "סודה לשתייה", "שמרים", "קורנפלור", "פירורי לחם",
            "שמן", "שמן זית", "שמן קנולה", "חומץ", "רוטב סויה", "קטשופ", "מיונז", "חרדל", "טחינה", "חומוס", "רסק עגבניות",
            "עגבניות מרוסקות", "תירס בקופסה", "טונה", "זיתים", "מלפפונים חמוצים", "עדשים", "שעועית", "גרגירי חומוס",
            "שיבולת שועל", "דגני בוקר", "קורנפלקס", "דבש", "ריבה", "סילאן", "חמאת בוטנים", "מלח", "פלפל שחור", "פפריקה",
            "כמון", "כורכום", "קינמון", "אורגנו", "אבקת מרק", "אגוזים", "שקדים", "צימוקים", "קקאו"]),
        ("קפואים", [
            "גלידה", "ארטיק", "אפונה קפואה", "ירקות קפואים", "פיצה קפואה", "בצק עלים", "צ'יפס קפוא", "מלאווח", "ג'חנון"]),
        ("חטיפים ומתוקים", [
            "שוקולד", "שוקולד צ'יפס", "ממרח שוקולד", "במבה", "ביסלי", "חטיף", "צ'יפס", "עוגיות", "וופלים", "סוכריות",
            "מסטיק", "פופקורן", "בייגלה", "גרעינים"]),
        ("משקאות", [
            "מים", "מים מינרליים", "סודה", "קולה", "מיץ תפוזים", "מיץ ענבים", "מיץ", "קפה", "קפה נמס", "תה", "בירה", "יין"]),
        ("ניקיון ובית", [
            "נייר טואלט", "מגבות נייר", "מפיות", "סבון כלים", "אבקת כביסה", "ג'ל כביסה", "מרכך כביסה", "אקונומיקה",
            "נוזל רצפות", "ספוגים", "מטליות", "שקיות אשפה", "שקיות אוכל", "נייר אפייה", "נייר כסף", "ניילון נצמד",
            "טבליות למדיח", "כלים חד פעמיים", "נרות", "סוללות", "נורה"]),
        ("טיפוח והיגיינה", [
            "שמפו", "מרכך שיער", "סבון", "סבון ידיים", "משחת שיניים", "מברשת שיניים", "דאודורנט", "קרם ידיים", "קרם הגנה",
            "סכיני גילוח", "טמפונים", "תחבושות", "צמר גפן", "פלסטרים"]),
        ("תינוקות", ["חיתולים", "מגבונים", "מטרנה", "דייסה לתינוק", "מחית פירות"]),
        ("חיות מחמד", ["אוכל לכלבים", "אוכל לחתולים", "חול לחתולים", "חטיף לכלב"]),
    ];

    private sealed record Entry(string Name, string Department, string Normalized, string[] Stems);

    private static readonly List<Entry> Entries = Catalog
        .SelectMany(d => d.Items.Select(i => new Entry(i, d.Department, Normalize(i), Stems(i))))
        .ToList();

    // Best matches first: starts with the text, then a later word starts with it, then contains it.
    public static List<string> Suggest(string? text, int max)
    {
        string query = Normalize(text);
        if (query.Length == 0) return [];

        return Entries
            .Select(e => (e.Name, Rank: Rank(e.Normalized, query)))
            .Where(m => m.Rank < 3)
            .OrderBy(m => m.Rank)
            .ThenBy(m => m.Name.Length)
            .Take(max)
            .Select(m => m.Name)
            .ToList();
    }

    // Exact item first, then the longest known item found inside the name ("חלב תנובה" -> "חלב").
    public static string GetDepartment(string? name)
    {
        string normalized = Normalize(name);
        var exact = Entries.FirstOrDefault(e => e.Normalized == normalized);
        if (exact != null) return exact.Department;

        string[] words = Stems(name);
        return Entries
            .Where(e => e.Stems.All(s => words.Contains(s)))
            .OrderByDescending(e => e.Stems.Length)
            .ThenByDescending(e => e.Normalized.Length)
            .FirstOrDefault()?.Department ?? OtherDepartment;
    }

    public static int GetDepartmentOrder(string department)
    {
        int index = Array.FindIndex(Catalog, d => d.Department == department);
        return index < 0 ? Catalog.Length : index;
    }

    public static bool IsSameItem(string? a, string? b) => Normalize(a) == Normalize(b);

    private static int Rank(string item, string query) =>
        item.StartsWith(query, StringComparison.Ordinal) ? 0
        : item.Contains(" " + query, StringComparison.Ordinal) ? 1
        : item.Contains(query, StringComparison.Ordinal) ? 2
        : 3;

    // Ignores case, extra spaces and apostrophes, so "ציפס" finds "צ'יפס".
    private static string Normalize(string? text) =>
        string.Join(' ', (text ?? string.Empty)
            .Replace("'", "").Replace("׳", "").Replace("’", "").Replace("\"", "").Replace("״", "")
            .ToLowerInvariant()
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    private static string[] Stems(string? text) =>
        Normalize(text).Split([' ', ',', '-', '(', ')'], StringSplitOptions.RemoveEmptyEntries).Select(Stem).ToArray();

    // Drops singular/plural endings so "עגבניה" matches "עגבניות".
    private static string Stem(string word)
    {
        foreach (string ending in new[] { "ייה", "יות", "יה", "ים", "ות", "ה", "ת" })
        {
            if (word.Length - ending.Length >= 3 && word.EndsWith(ending, StringComparison.Ordinal))
            {
                word = word[..^ending.Length];
                break;
            }
        }
        return word.Replace('ם', 'מ').Replace('ן', 'נ').Replace('ץ', 'צ').Replace('ף', 'פ').Replace('ך', 'כ');
    }
}
