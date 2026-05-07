namespace newapp.Pages;

public partial class ManageMetaPage : ContentPage
{
    public static List<string> SavedQuotes = new List<string>();

    public ManageMetaPage()
    {
        InitializeComponent();
    }

    private async void SaveQuote_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameEntry.Text) ||
            string.IsNullOrWhiteSpace(QuoteEntry.Text) ||
            string.IsNullOrWhiteSpace(CategoryEntry.Text) ||
            string.IsNullOrWhiteSpace(DateEntry.Text))
        {
            await DisplayAlert("Error", "Please fill in all fields.", "OK");
            return;
        }

        string quote = $"{QuoteEntry.Text} - {NameEntry.Text} ({CategoryEntry.Text}, {DateEntry.Text})";

        SavedQuotes.Add(quote);

        await DisplayAlert("Success", "Quote added!", "OK");

        NameEntry.Text = "";
        QuoteEntry.Text = "";
        CategoryEntry.Text = "";
        DateEntry.Text = "";
    }
}