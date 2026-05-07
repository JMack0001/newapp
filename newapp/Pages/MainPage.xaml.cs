namespace newapp.Pages;

public partial class MainPage : ContentPage
{
    private readonly string[] quotes =
    {
        "Believe in yourself and keep going.",
        "Small steps every day lead to big results.",
        "You are stronger than you think.",
        "Success starts with effort.",
        "Do not quit. Your future self is counting on you."
    };

    private readonly Random random = new Random();

    public MainPage()
    {
        InitializeComponent();
    }

    private async void NewQuote_Clicked(object sender, EventArgs e)
    {
        QuoteLabel.Text = quotes[random.Next(quotes.Length)];

        await QuoteLabel.FadeTo(0, 250);
        await QuoteLabel.FadeTo(1, 250);
    }

    private async void AddQuote_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("addquote");
    }

    private async void SavedQuotes_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("savedquotes");
    }
}