namespace ProjectAndroidRecipes.Views;

public partial class SavedCollectionsPage : ContentPage
{
    public SavedCollectionsPage() => InitializeComponent();

    private async void OnCreateCollectionClicked(object sender, EventArgs e)
    {
        var name = await DisplayPromptAsync("אוסף חדש", "הקלידו שם לאוסף:", "יצירה", "ביטול", "שם האוסף");
        if (!string.IsNullOrWhiteSpace(name))
            await DisplayAlert("האוסף נשמר", $"האוסף '{name}' יתווסף לאחר חיבור שמירת הנתונים.", "אישור");
    }
}
