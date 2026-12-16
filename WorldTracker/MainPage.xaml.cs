using System.Text.Json;
using WorldTracker.Models;

namespace WorldTracker
{
    public partial class MainPage : ContentPage
    {
        private readonly HttpClient _http = new HttpClient();

        public MainPage()
        {
            InitializeComponent();
        }

        private async void Download_Clicked(object sender, EventArgs e)
        { 
        string url = "https://raw.githubusercontent.com/DonH-ITS/jsonfiles/main/countries-2026.json";

            try
            {
                Spinner.IsRunning = true;
                ResultLabel.Text = "Count Not download data.";
                
                using var response = await _http.GetAsync(url);

                if (response.IsSuccessStatusCode) 
                {
                    ResultLabel.Text = "Could not download the data";
                    return;
                }
        
            string json = await response.Content.ReadAsStringAsync();
            List<Country>? countries = JsonSerializer.Deserialize<List<Country>>(json);

                if (countries == null || countries.Count == 0)
            {
                ResultLabel.Text = "No countries found in the data.";
                    return;
            }

                ResultLabel.Text = $"Loaded{countries.Count} countries. First {countries[0].Name.Common}";
            }

            catch (Exception)
            {
                ResultLabel.Text = "Something went wrong. Check your connection.";
            }
            finally
            {
                 Spinner.IsRunning = false;
            }

        }
    }
}