using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ProjectAndroidRecipes.ViewModels
{
    public partial class EmojiChoice(string emoji, IRelayCommand<EmojiChoice> chooseCommand) : ObservableObject
    {
        public string Emoji { get; } = emoji;
        public IRelayCommand<EmojiChoice> ChooseCommand { get; } = chooseCommand;

        [ObservableProperty]
        private bool _isChosen;
    }

    // A grid of emojis where one can be chosen. Used for recipes and for the profile picture.
    public partial class EmojiPickerVm : ObservableObject
    {
        public static readonly string[] Food =
        [
            "🍲", "🍳", "🥗", "🍝", "🍕", "🍔", "🥙", "🧆", "🍗", "🥩", "🍖", "🐟",
            "🍤", "🍣", "🍜", "🍛", "🍚", "🥘", "🥣", "🌮", "🌯", "🥪", "🌭", "🍟",
            "🥖", "🧀", "🥦", "🥕", "🍅", "🍆", "🌽", "🍄", "🥑", "🌶️", "🥞", "🧇",
            "🍰", "🎂", "🧁", "🍪", "🍩", "🍫", "🍦", "🍓", "🥭", "🍎", "☕", "🍹"
        ];

        public static readonly string[] Avatars =
        [
            "🧑‍🍳", "👩‍🍳", "👨‍🍳", "😀", "😎", "🤓", "🥳", "😋", "🐱", "🐶", "🦊", "🐼",
            "🍕", "🍔", "🥑", "🍓", "🍩", "🌶️"
        ];

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Shown))]
        private string? _selected;

        private readonly string fallback;

        public EmojiPickerVm(IEnumerable<string> emojis, string fallback)
        {
            this.fallback = fallback;
            Choices = emojis.Select(e => new EmojiChoice(e, ChooseCommand)).ToList();
        }

        public List<EmojiChoice> Choices { get; }
        public string Shown => Selected ?? fallback;

        [RelayCommand]
        private void Choose(EmojiChoice choice) => Selected = choice.Emoji;

        partial void OnSelectedChanged(string? value)
        {
            foreach (var choice in Choices) choice.IsChosen = choice.Emoji == value;
        }
    }
}
