using WorldTracker.Models;
using WorldTracker.Services;

namespace WorldTracker
{
    [QueryProperty(nameof(CountryName), "name")]
    public partial class CountryDetailPage : ContentPage
    {
    private readonly CountryService _service = new CountryService();
        private readonly FavouritesService _favourites = new FavouritesService();

    //Filled in automatically from the name value in the navigation query
    public string CountryName { get; set; } = "";

    public CountryDetailPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        Content.Opacity = 0;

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
                FavouriteButton.IsVisible = false;
                CompareButton.IsVisible = false;
                Content.Opacity = 1;
            return;
        }
        BindingContext = found;

            bool isFavourite = await _favourites.IsFavouriteAsync(found.Name.Common);
            ShowFavouriteState(isFavourite);
            await Content.FadeTo(1, 600);
        }

        private async void Favourite_Clicked(object? sender, EventArgs e)
        {
            Country? country = BindingContext as Country;
            if (country == null)
                return;

            bool nowFavourite = await _favourites.ToggleAsync(country.Name.Common);
            ShowFavouriteState(nowFavourite);
        }

        private async void Compare_Clicked(object? sender, EventArgs e)
        {
            Country? country = BindingContext as Country;
            if (country == null)
                return;

            if(CompareState.First == null)
            {
                CompareState.First = country;
                MessageLabel.Text = country.Name.Common + "selected. Go back, open another country and tap Compare";
                return;
            }

            if(CompareState.First.Name.Common == country.Name.Common)
            {
                MessageLabel.Text = "Pick a diffrent country to compare with.";
                return;
            }

            //Second country: show the compare page
            CompareState.Second = country;
            await Shell.Current.GoToAsync("compare");
        }

        private void ShowFavouriteState(bool isFavourite)
        {
            FavouriteButton.Text = isFavourite ? "♥ Remove from favourites" : "♡ Add to favourites";
        }
           
    }
}