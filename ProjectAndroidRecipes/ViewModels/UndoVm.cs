using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ProjectAndroidRecipes.ViewModels
{
    // A short message with an undo button, shown for a few seconds after something was removed.
    public partial class UndoVm : ObservableObject
    {
        private static readonly TimeSpan ShowTime = TimeSpan.FromSeconds(6);

        private Func<Task>? undo;

        [ObservableProperty]
        private string _text = string.Empty;
        [ObservableProperty]
        private bool _isVisible;

        public async void Show(string text, Func<Task> undoAction)
        {
            undo = undoAction;
            Text = text;
            IsVisible = true;
            await Task.Delay(ShowTime);
            // A newer message keeps its own time.
            if (undo == undoAction) Hide();
        }

        [RelayCommand]
        private async Task Undo()
        {
            var action = undo;
            Hide();
            if (action != null) await action();
        }

        private void Hide()
        {
            undo = null;
            IsVisible = false;
        }
    }
}
