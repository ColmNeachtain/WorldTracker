using System.Collections.ObjectModel;
using WorldTracker.Models;
using WorldTracker.Services;

namespace WorldTracker
{
    public partial class MainPage : ContentPage
    {
        private readonly CountryService _service = new CountryService();
        private readonly ObservableCollection<Country> _shown = new ObservableCollection<Country>();

        public MainPage()
        {
            InitializeComponent();
            CountriesView.ItemsSource = _shown;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (_shown.Count == 0)
                await LoadAsync(false);
        }

        private async void Refresh_Clicked(object sender, EventArgs e)
        {
            await LoadAsync(true);
        }
        private async Task LoadAsync(bool forceRefresh)
        {
            Spinner.IsRunning = true;
            StatusLabel.Text = "Loading...";

            List<Country> countries = await _service.GetCountriesAsync(forceRefresh);

            _shown.Clear();
            foreach (Country country in countries.OrderBy(c => c.Name.Common))
            {
                _shown.Add(country);
            }

            StatusLabel.Text = _service.StatusMessage;
            Spinner.IsRunning = false;
        }
    }
}