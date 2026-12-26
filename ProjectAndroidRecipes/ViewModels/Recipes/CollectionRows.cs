using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectAndroidRecipes.Models;

namespace ProjectAndroidRecipes.ViewModels
{
    // One of the four squares on a collection's tile. Empty when the collection has fewer recipes.
    public record MosaicCell(string Emoji, ImageSource? Photo, Brush? Background)
    {
        public static readonly MosaicCell Empty = new(string.Empty, null, null);
    }

    public class CollectionTile
    {
        private const int CellCount = 4;

        public CollectionTile(RecipeCollection collection, List<QuizResult> recipes, IRelayCommand<CollectionTile> openCommand)
        {
            Collection = collection;
            OpenCommand = openCommand;
            CountText = CountRecipes(recipes.Count);
            Cells = recipes.Take(CellCount)
                .Select(r => new MosaicCell(r.HasNoPhoto ? r.Emoji : string.Empty, r.Photo, r.Background))
                .Concat(Enumerable.Repeat(MosaicCell.Empty, CellCount))
                .Take(CellCount)
                .ToList();
        }

        public RecipeCollection Collection { get; }
        public IRelayCommand<CollectionTile> OpenCommand { get; }
        public string Name => Collection.Name;
        public string CountText { get; }
        public string Description => $"{Name}, {CountText}";
        public List<MosaicCell> Cells { get; }

        public static string CountRecipes(int count) => count switch
        {
            0 => "עדיין ריק",
            1 => "מתכון אחד",
            _ => $"{count} מתכונים"
        };
    }

    // A recipe in a list. The note says something about it, like "waiting for approval".
    public class RecipeListRow(QuizResult recipe, string note, bool canRemove)
    {
        public QuizResult Recipe { get; } = recipe;
        public string Note { get; } = note;
        public bool HasNote => Note.Length > 0;
        public bool CanRemove { get; } = canRemove;
    }

    public partial class PickRow(QuizResult recipe, bool isPicked) : ObservableObject
    {
        public QuizResult Recipe { get; } = recipe;

        [ObservableProperty]
        private bool _isPicked = isPicked;

        [RelayCommand]
        private void Toggle() => IsPicked = !IsPicked;
    }
}
