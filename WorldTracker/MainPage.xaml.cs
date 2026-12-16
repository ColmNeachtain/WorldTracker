using System.Text.Json;
using WorldTracker.Models;
using WorldTracker.Services;

namespace WorldTracker
{
    public partial class MainPage : ContentPage
    {
        private readonly CountryService _service = new CountryService();

        public MainPage()
        {
            InitializeComponent();
        }

        private async void Download_Clicked(object? sender, EventArgs e)
        {
            Spinner.IsRunning = true;
            ResultLabel.Text = "Loading...";

            List<Country> countries = await _service.GetCountriesAsync();

            if (countries.Count == 0)
                ResultLabel.Text = _service.StatusMessage;
            else
                ResultLabel.Text = $"Loaded {countries.Count} countries. {_service.StatusMessage}";

            Spinner.IsRunning = false; 
        }
    }
}