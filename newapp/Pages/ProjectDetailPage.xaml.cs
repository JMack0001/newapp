namespace newapp.Pages;

public partial class ProjectDetailPage : ContentPage
{
    public ProjectDetailPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        QuotesCollection.ItemsSource = null;
        QuotesCollection.ItemsSource = ManageMetaPage.SavedQuotes;

        await QuotesCollection.FadeTo(0, 200);
        await QuotesCollection.FadeTo(1, 500);
    }

    private void QuoteSearchBar_TextChanged(object sender, TextChangedEventArgs e)
    {
        string searchText = e.NewTextValue?.ToLower() ?? "";

        var filteredQuotes = ManageMetaPage.SavedQuotes
            .Where(q => q.ToLower().Contains(searchText))
            .ToList();

        QuotesCollection.ItemsSource = filteredQuotes;
    }
}