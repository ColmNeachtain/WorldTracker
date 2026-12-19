using WorldTracker.Models;
using WorldTracker.Services;

namespace WorldTracker
{
    [QueryProperty(nameof(CountryName), "name")]
    public partial class CountryDetailPage : ContentPage
    {
    private readonly CountryService _service = new CountryService();

    //Filled in automatically from the name value in the navigation query
    public string CountryName { get; set; } = "";

    public CountryDetailPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        List<Country> countries = await _service.GetCountriesAsync();

        Country? found = null;
        foreach (Country country in countries) 
        {
            if (country.Name.Common == CountryName)
            { 
                found = country;
            break;
            }
        }

    if (found == null)
        {
            MessageLabel.Text = "Sorry, that country could not be found.";
            return;
        }
        BindingContext = found;
        }
    }
}