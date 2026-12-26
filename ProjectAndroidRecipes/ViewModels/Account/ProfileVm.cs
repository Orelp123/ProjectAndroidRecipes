using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectAndroidRecipes.Helpers;
using ProjectAndroidRecipes.Models;
using ProjectAndroidRecipes.Services;
using ProjectAndroidRecipes.Views;

namespace ProjectAndroidRecipes.ViewModels
{
    public partial class ProfileVm(FireBaseServices data, UserSession session, CollectionService collections) : ObservableObject
    {
        private User? user;

        [ObservableProperty]
        private bool _isSignedOut;
        [ObservableProperty]
        private bool _isReady;
        [ObservableProperty]
        private bool _isLoading;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasMessage))]
        private string _message = string.Empty;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsViewing))]
        private bool _isEditing;
        [ObservableProperty]
        private string _editedName = string.Empty;
        [ObservableProperty]
        private string _editedBio = string.Empty;
        [ObservableProperty]
        private int _publishedCount;
        [ObservableProperty]
        private int _cookedCount;
        [ObservableProperty]
        private int _collectionCount;

        public EmojiPickerVm Avatar { get; } = new(EmojiPickerVm.Avatars, "🧑‍🍳");
        public bool HasMessage => Message.Length > 0;
        public bool IsViewing => !IsEditing;
        public string UserName => user?.UserName ?? string.Empty;
        public string ShownName => string.IsNullOrWhiteSpace(user?.DisplayName) ? UserName : user.DisplayName;
        public string Email => user?.Email ?? string.Empty;
        public string Bio => user?.Bio ?? string.Empty;
        public bool HasBio => Bio.Length > 0;

        // Runs every time the page appears. While editing it waits, so nothing typed is lost.
        [RelayCommand]
        private async Task Load()
        {
            bool sameUser = user != null && user.Id == session.UserId;
            if (sameUser && IsEditing) return;
            if (!sameUser) Forget();
            Message = string.Empty;
            IsSignedOut = !session.IsSignedIn;
            if (IsSignedOut) return;

            IsLoading = !IsReady;
            try
            {
                var loadedUser = await session.LoadUserAsync();
                if (loadedUser == null)
                {
                    Forget();
                    IsSignedOut = true;
                    IsLoading = false;
                    return;
                }

                var mine = collections.GetMineAsync();
                var recipes = data.GetRecipesAsync(GlobalConst.CollectionRecipes);
                await Task.WhenAll(mine, recipes);
                // Same rules as the lists these numbers open.
                var ids = recipes.Result.Select(r => r.Id).ToHashSet();
                PublishedCount = recipes.Result.Count(r => r.AuthorId == loadedUser.Id);
                CookedCount = loadedUser.CookedRecipeIds.Count(ids.Contains);
                CollectionCount = mine.Result.Count;
                ShowUser(loadedUser);
                IsReady = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading profile: {ex.Message}");
                if (!IsReady) Message = "לא הצלחנו לטעון את הפרופיל. בדקו את החיבור לאינטרנט ונסו שוב";
            }
            IsLoading = false;
        }

        [RelayCommand]
        private void Edit()
        {
            EditedName = user?.DisplayName ?? string.Empty;
            EditedBio = Bio;
            IsEditing = true;
        }

        [RelayCommand]
        private void CancelEdit()
        {
            Avatar.Selected = user?.AvatarEmoji;
            IsEditing = false;
        }

        [RelayCommand]
        private async Task Save()
        {
            if (user == null) return;
            string name = (EditedName ?? string.Empty).Trim();
            string bio = (EditedBio ?? string.Empty).Trim();
            if (!await data.UpdateFieldsAsync(GlobalConst.CollectionUsers, user.Id,
                new { DisplayName = name, Bio = bio, AvatarEmoji = Avatar.Selected }))
            {
                await CollectionService.ShowSaveError();
                return;
            }
            user.DisplayName = name;
            user.Bio = bio;
            user.AvatarEmoji = Avatar.Selected;
            ShowUser(user);
            IsEditing = false;
        }

        [RelayCommand]
        private Task OpenPublished() => OpenList(RecipeListKind.Published);

        [RelayCommand]
        private Task OpenCooked() => OpenList(RecipeListKind.Cooked);

        [RelayCommand]
        private Task OpenCollections() => PageNavigation.GoToAsync("SavedCollectionsPage");

        [RelayCommand]
        private Task OpenAbout() => PageNavigation.GoToAsync("HelpAboutPage");

        [RelayCommand]
        private Task GoToLogin() => PageNavigation.GoToAsync("LoginPage");

        [RelayCommand]
        private async Task SignOut()
        {
            session.SignOut();
            Forget();
            await PageNavigation.GoToAsync("WelcomePage");
        }

        private static Task OpenList(RecipeListKind kind) => Shell.Current.GoToAsync("RecipeListPage",
            new ShellNavigationQueryParameters { [RecipeListVm.KindKey] = kind });

        private void Forget()
        {
            user = null;
            IsReady = IsEditing = false;
        }

        private void ShowUser(User shown)
        {
            user = shown;
            Avatar.Selected = shown.AvatarEmoji;
            OnPropertyChanged(nameof(UserName));
            OnPropertyChanged(nameof(ShownName));
            OnPropertyChanged(nameof(Email));
            OnPropertyChanged(nameof(Bio));
            OnPropertyChanged(nameof(HasBio));
        }
    }
}
