using ProjectAndroidRecipes.Models;

namespace ProjectAndroidRecipes.Helpers;

// Works out from the ingredients which diets a recipe fits. A diet is only claimed when every word
// of every ingredient is known, so a new ingredient hides the recipe instead of giving a wrong promise.
// Add words here to make more recipes count.
public static class DietGuide
{
    public const string Vegan = "טבעוני";
    public const string Vegetarian = "צמחוני";
    public const string GlutenFree = "ללא גלוטן";
    public const string Kosher = "כשר";

    public static readonly string[] All = [Vegan, Vegetarian, GlutenFree, Kosher];

    [Flags]
    private enum Contents { None = 0, Meat = 1, Fish = 2, Dairy = 4, Egg = 8, Honey = 16, Gluten = 32, NotKosher = 64 }

    // Checked before single words, because together the words mean something else.
    private static readonly List<(string[] Words, Contents Contents)> Phrases = Read(
        (Contents.None, ["חלב קוקוס", "חלב סויה", "חלב שקדים", "חמאת בוטנים", "אטריות אורז", "קמח תירס", "קמח אורז", "קמח שקדים"]),
        (Contents.Gluten, ["רוטב סויה", "משחת מיסו", "ציר ירקות", "חלב שיבולת שועל"]),
        (Contents.Meat | Contents.Gluten, ["ציר עוף", "ציר בקר"]),
        (Contents.Dairy | Contents.Gluten, ["רוטב בשמל"]));

    private static readonly Dictionary<string, Contents> Known = Read(
        (Contents.Meat, ["בשר", "בקר", "עוף", "כרעיים", "כנפיים", "פרגיות", "פרגית", "הודו", "כבש", "טלה", "סטייק", "אנטריקוט",
            "אווז", "נקניק", "נקניקיות", "פסטרמה", "קבב"]),
        (Contents.Fish, ["דג", "דגים", "סלמון", "טונה", "אמנון", "דניס", "אנשובי", "בקלה"]),
        (Contents.Meat | Contents.NotKosher, ["חזיר", "בייקון"]),
        (Contents.Fish | Contents.NotKosher, ["שרימפס", "חסילונים", "קלמארי", "צדפות", "סרטן", "לובסטר"]),
        (Contents.Dairy, ["חלב", "חמאה", "גבינה", "גבינת", "קוטג'", "מוצרלה", "פרמזן", "פקורינו", "פטה", "ריקוטה", "מסקרפונה", "שמנת", "יוגורט",
            "לבנה", "שוקולד"]),
        (Contents.Egg, ["ביצה", "ביצים", "חלמון", "חלמונים", "מיונז"]),
        (Contents.Honey, ["דבש"]),
        (Contents.Gluten, ["קמח", "לחם", "חלה", "פיתה", "פיתות", "לחמנייה", "לחמניות", "בגט", "טורטייה", "טורטיות", "פסטה", "ספגטי", "לזניה",
            "פתיתים", "קוסקוס", "בורגול", "סולת", "נודלס", "אטריות", "שיבולת", "שועל", "אפייה", "אודון", "בצק", "כוסמין", "שיפון", "מחמצת", "לוטוס"]),
        (Contents.Gluten | Contents.Egg | Contents.Dairy, ["עוגיות", "בישקוטים", "ביסקוויטים"]),
        // Fits every diet.
        (Contents.None, ["עגבנייה", "עגבניה", "עגבניות", "עגבניית", "שרי", "מלפפון", "מלפפונים", "בצל", "בצלים", "שום", "תפוח", "תפוחי", "תפוחים",
            "אדמה", "בטטה", "בטטות", "גזר", "גזרים", "פלפל", "פלפלים", "חסה", "כרוב", "כרובית", "ברוקולי", "קישוא", "קישואים", "חציל", "חצילים",
            "דלעת", "פטריות", "תרד", "סלרי", "סלק", "תירס", "אבוקדו", "לימון", "לימונים", "ליים", "בננה", "בננות", "תפוז", "תפוזים", "ענבים",
            "תות", "תותים", "אוכמניות", "מנגו", "אננס", "פטרוזיליה", "וכוסברה", "כוסברה", "שמיר", "נענע", "ונענע", "בזיליקום", "ג'ינג'ר", "נבטים",
            "אורז", "ארבוריו", "קינואה", "עדשים", "שעועית", "חומוס", "אפונה", "טופו", "אצות", "וואקמה", "סוכר", "סילאן", "מייפל", "סירופ",
            "ורדים", "קקאו", "אספרסו", "קפה", "קורנפלור", "שמרים", "סודה", "שמן", "זית", "קנולה", "חומץ", "טחינה", "שומשום", "קוקוס", "עמבה",
            "תמרינדי", "מלח", "פפריקה", "כמון", "כורכום", "קינמון", "אורגנו", "קארי", "צ'ילי", "וניל", "אגוזים", "שקדים", "בוטנים", "צנוברים",
            "חמוציות", "צימוקים", "זיתים", "מים", "מי",
            "יין", "וודקה", "חרדל", "קטשופ", "נורי", "קרח", "רוזמרין", "תימין", "שאלוט", "שמפיניון", "פורטובלו",
            // Words that only describe the ingredient.
            "בשל", "גדולים", "קטנים", "דקים", "קונכיות", "פרוסים", "מקולפות", "מלא", "מדומה", "מעושנת", "מרוכז", "פעילה", "צמחי", "קונפי", "קרה",
            "וקר", "רותחים", "ראשי", "ענף", "ענפי", "עלים", "קליפת", "ממרח", "עם", "עור", "וגרונות", "לבישול", "לסושי", "לפיצה", "לראמן", "שהוקפא", "מראש",
            "אדום", "אדומה", "אדומות", "ירוק", "ירוקה", "ירוקים", "ירוקות", "סגול", "לבן", "לבנים", "צהוב", "צהובה", "כתום", "כתומות", "שחור", "חום",
            "חריף", "חריפה", "מתוק", "מתוקה", "חמוצה", "חמוצים", "מריר", "גדול", "קטן", "טרי", "טרייה", "טריים", "קפוא", "קפואה", "יבש", "יבשים",
            "יבשות", "מיובשות", "קר", "קרים", "חם", "חמים", "פושרים", "רך", "רכה", "מומסת", "מוכן", "מוכנה", "ביתי", "גולמית", "בשלות", "בשלים",
            "דביק", "דק", "גס", "רחבות", "קלוי", "קלויים", "קצוץ", "קצוצה", "קצוצים", "מרוסקות", "מגורר", "מגוררת", "טחון", "טחונה", "גרוס",
            "פרוס", "מבושל", "מבושלת", "מבושלים", "כבושים", "מושרה", "מושרים", "לילה", "שעות", "שנשמר", "במקרר", "בקוביות", "לטיגון", "להגשה",
            "לשתייה", "משי", "קורט", "כפית", "כף", "שן", "שיני", "עלי", "עלה", "גבעול", "גבעולי", "שורש", "חתיכת", "פרוסות", "פירורי", "דפי",
            "גרגירי", "רסק", "מחית", "מיץ", "אבקת", "נתחי", "נתח", "פילה", "חזה", "צ'יפס", "4"]))
        .GroupBy(p => p.Words[0])
        .ToDictionary(g => g.Key, g => g.Aggregate(Contents.None, (all, p) => all | p.Contents));

    public static HashSet<string> GetDiets(Recipe recipe)
    {
        // What the author wrote also counts.
        var diets = new HashSet<string>(recipe.DietaryLabels ?? []);
        if (diets.Contains(Vegan)) diets.Add(Vegetarian);

        var ingredients = recipe.Ingredients ?? [];
        if (ingredients.Count == 0) return diets;

        var all = Contents.None;
        foreach (var ingredient in ingredients)
        {
            if (FindContents(ingredient.Name) is not { } contents) return diets;
            all |= contents;
        }

        const Contents animal = Contents.Meat | Contents.Fish;
        if ((all & animal) == 0) diets.Add(Vegetarian);
        if ((all & (animal | Contents.Dairy | Contents.Egg | Contents.Honey)) == 0) diets.Add(Vegan);
        if ((all & Contents.Gluten) == 0) diets.Add(GlutenFree);
        bool mixesMeatAndMilk = all.HasFlag(Contents.Meat) && all.HasFlag(Contents.Dairy);
        if (!all.HasFlag(Contents.NotKosher) && !mixesMeatAndMilk) diets.Add(Kosher);
        return diets;
    }

    // Returns null when a word is not known.
    private static Contents? FindContents(string? ingredient)
    {
        var words = ShoppingCatalog.Words(ingredient).ToList();
        if (words.Count == 0) return null;

        var found = Contents.None;
        foreach (var phrase in Phrases.Where(p => p.Words.All(words.Contains)))
        {
            found |= phrase.Contents;
            words.RemoveAll(phrase.Words.Contains);
        }
        foreach (string word in words)
        {
            if (!Known.TryGetValue(word, out var contents)) return null;
            found |= contents;
        }
        return found;
    }

    private static List<(string[] Words, Contents Contents)> Read(params (Contents Contents, string[] Names)[] groups) =>
        groups.SelectMany(g => g.Names.Select(n => (ShoppingCatalog.Words(n), g.Contents))).ToList();
}
