using ProjectAndroidRecipes.Models;

namespace ProjectAndroidRecipes.Helpers;

// What a recipe can be. The text is also shown to people as the reason for a match.
public static class Traits
{
    public const string Quick = "מהיר";
    public const string Medium = "לא מסובך";
    public const string Slow = "בישול בנחת";
    public const string Light = "קליל";
    public const string Cozy = "מנחם";
    public const string Bold = "עם אופי";
    public const string Italian = "איטלקי";
    public const string Asian = "אסייתי";
    public const string Israeli = "ישראלי";
    public const string Solo = "מנה אישית";
    public const string Pair = "לשניים";
    public const string Crowd = "מספיק לכולם";
    public const string Sweet = "מתוק";
    public const string Green = "בלי בשר";
    public const string Hearty = "משביע";
}

public record QuizAnswer(string Emoji, string Text, Dictionary<string, int> Weights);

public record QuizQuestion(string Text, List<QuizAnswer> Answers);

public record RecipeMatch(Recipe Recipe, string Emoji, HashSet<string> Traits, int Score, List<string> Reasons);

// The questions never ask about food directly. Each answer adds points to traits,
// and the recipes with the most points win.
public static class RecipeMatcher
{
    public static readonly List<QuizQuestion> Questions =
    [
        new("איך נגמר היום שלכם?",
        [
            new("🛋️", "כבר על הספה, לא זזים", new() { [Traits.Quick] = 5 }),
            new("🚲", "נשאר עוד קצת כוח", new() { [Traits.Medium] = 4, [Traits.Quick] = 2 }),
            new("🎶", "שמים מוזיקה ומתחילים ערב", new() { [Traits.Slow] = 5, [Traits.Medium] = 2 }),
        ]),
        new("מה מזג האוויר בראש?",
        [
            new("☀️", "שמש ורוח קלה", new() { [Traits.Light] = 4 }),
            new("🌧️", "גשם, שמיכה וסדרה", new() { [Traits.Cozy] = 4 }),
            new("⛈️", "סערה, ואנחנו בעד", new() { [Traits.Bold] = 4 }),
        ]),
        new("הדלת נפתחת. איפה אתם?",
        [
            new("🛵", "בסמטה ברומא", new() { [Traits.Italian] = 5 }),
            new("🏮", "בשוק לילה בבנגקוק", new() { [Traits.Asian] = 5 }),
            new("🏖️", "על החוף בתל אביב", new() { [Traits.Israeli] = 5 }),
            new("🗺️", "לא משנה, רק לא כאן", new()),
        ]),
        new("מי עוד בתמונה?",
        [
            new("🎧", "רק אני", new() { [Traits.Solo] = 2 }),
            new("🕯️", "עוד מישהו אחד", new() { [Traits.Pair] = 2 }),
            new("🎉", "כל החבורה", new() { [Traits.Crowd] = 3 }),
        ]),
        new("איזה סוף של סרט עושה לכם טוב?",
        [
            new("💌", "סוף מתוק", new() { [Traits.Sweet] = 10 }),
            new("🌿", "סוף שקט בטבע", new() { [Traits.Green] = 4 }),
            new("💥", "סוף גדול עם פיצוץ", new() { [Traits.Hearty] = 4 }),
        ]),
    ];

    public static List<RecipeMatch> Match(IEnumerable<QuizAnswer> answers, IEnumerable<Recipe> savedRecipes, int count)
    {
        var weights = answers
            .SelectMany(a => a.Weights)
            .GroupBy(w => w.Key)
            .ToDictionary(g => g.Key, g => g.Sum(w => w.Value));

        // The built-in copy only fills in when the database gave too few recipes.
        var recipes = savedRecipes.Where(CanShow).ToList();
        if (recipes.Count < count) recipes = recipes.Concat(StarterRecipes.All).DistinctBy(r => r.Id).ToList();

        return recipes
            .Select(r => (Recipe: r, Traits: GetTraits(r)))
            .Select(r => (r.Recipe, Emoji: r.Recipe.Emoji ?? GetEmoji(r.Traits), r.Traits))
            .Select(r => new RecipeMatch(r.Recipe, r.Emoji, r.Traits, Score(r.Traits, weights),
                weights.Where(w => r.Traits.Contains(w.Key)).OrderByDescending(w => w.Value).Select(w => w.Key).ToList()))
            .OrderByDescending(m => m.Score)
            // Equal matches change places, so answering again can bring something new.
            .ThenBy(_ => Random.Shared.Next())
            .Take(count)
            .ToList();
    }

    // Recipes waiting for approval are included because nothing in the app approves them yet.
    public static bool CanShow(Recipe recipe) =>
        recipe.Status is RecipeStatus.Published or RecipeStatus.PendingApproval &&
        !string.IsNullOrWhiteSpace(recipe.Title);

    private static int Score(HashSet<string> traits, Dictionary<string, int> weights)
    {
        int score = weights.Where(w => traits.Contains(w.Key)).Sum(w => w.Value);

        // Dessert only when asked for, and nothing long for someone who is tired.
        if (traits.Contains(Traits.Sweet) && !weights.ContainsKey(Traits.Sweet)) score -= 10;
        if (traits.Contains(Traits.Slow) && weights.ContainsKey(Traits.Quick)) score -= 4;
        return score;
    }

    public static HashSet<string> GetTraits(Recipe recipe)
    {
        var traits = new HashSet<string>(recipe.Tags ?? []);

        if (recipe.PreparationTimeMinutes > 0)
            traits.Add(recipe.PreparationTimeMinutes switch { <= 20 => Traits.Quick, < 45 => Traits.Medium, _ => Traits.Slow });

        traits.Add(recipe.Servings switch { <= 1 => Traits.Solo, <= 4 => Traits.Pair, _ => Traits.Crowd });
        if (recipe.Servings == 2) traits.Add(Traits.Solo);

        // Starter recipes are fully tagged. For saved ones, work the rest out from what was typed.
        if (recipe.Tags is { Count: > 0 }) return traits;

        string title = recipe.Title;
        if (recipe.Category == "קינוחים" || HasAny(title, "עוגה", "עוגת", "עוגיות", "שוקולד", "גלידה", "קינוח")) traits.Add(Traits.Sweet);
        if (recipe.Category == Traits.Italian || HasAny(title, "פסטה", "ספגטי", "פיצה", "ריזוטו", "לזניה")) traits.Add(Traits.Italian);
        if (recipe.Category == Traits.Asian || HasAny(title, "נודלס", "מוקפץ", "סושי", "קארי", "ראמן")) traits.Add(Traits.Asian);
        if (recipe.Category == Traits.Israeli || HasAny(title, "שקשוקה", "חומוס", "פלאפל", "סביח")) traits.Add(Traits.Israeli);
        if (HasAny(title, "סלט")) traits.Add(Traits.Light);
        if (HasAny(title, "מרק", "תבשיל", "חמין", "קדירה", "פשטידה")) traits.Add(Traits.Cozy);
        if (HasAny(title, "חריף", "צ'ילי", "חריימה")) traits.Add(Traits.Bold);

        var departments = (recipe.Ingredients ?? []).Select(i => ShoppingCatalog.GetDepartment(i.Name)).ToList();
        if (departments.Contains(ShoppingCatalog.MeatDepartment)) traits.Add(Traits.Hearty);
        // Only claim "no meat" when every ingredient is recognized.
        else if (departments.Count > 0 && !departments.Contains(ShoppingCatalog.OtherDepartment)) traits.Add(Traits.Green);

        return traits;
    }

    public static string GetEmoji(HashSet<string> traits) =>
        traits.Contains(Traits.Sweet) ? "🍰"
        : traits.Contains(Traits.Italian) ? "🍝"
        : traits.Contains(Traits.Asian) ? "🍜"
        : traits.Contains(Traits.Israeli) ? "🧆"
        : traits.Contains(Traits.Light) ? "🥗"
        : "🍲";

    private static bool HasAny(string text, params string[] words) => words.Any(text.Contains);
}
