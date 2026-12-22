using System.Collections.ObjectModel;
using WorldTracker.Models;
using WorldTracker.Services;

namespace WorldTracker
{
    public partial class MainPage : ContentPage
    {
        private readonly CountryService _service = new CountryService();
        private readonly FavouritesService _favourites = new FavouritesService();
        private readonly ObservableCollection<Country> _shown = new ObservableCollection<Country>();
        
        // _all holds every country; _shown is what the list on screen displays
        private List<Country> _all = new List<Country>();
        private List<string> _favouriteNames = new List<string>();
        private readonly SettingsService _settingsService = new SettingsService();

        public MainPage()
        {
            InitializeComponent();
            CountriesView.ItemsSource = _shown;


            SortPicker.ItemsSource = new List<string>
            {
            "Name (A to Z)",
            "Population (High to Low)",
            "Area (Large to Small)",
            "Name (Z to A)"
            };
            SortPicker.SelectedIndex = 0;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            // Reload favourites each time, so changes from the detail page show up
            _favouriteNames = await _favourites.LoadAsync();

            if (_all.Count == 0)
            {
                //First time th list opens : apply saved settings
                AppSettings settings = await _settingsService.LoadAsync();
                SettingsService.ApplyTheme(settings.Theme);

                if (settings.DefaultSort >= 0 && settings.DefaultSort <= 3)
                    SortPicker.SelectedIndex = settings.DefaultSort;

                FavouritesSwitch.IsToggled = settings.StartWithFavourites;

                await LoadAsync(false);
            }
            else
            {
                ApplyFilters();
            }
        }

        private async void Refresh_Clicked(object sender, EventArgs e)
        {
            await LoadAsync(true);
        }

        // Search, region, sort and favourites all call the same ApplyFilters method
        private void Search_TextChanged(object? sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void Region_Changed(object? sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void Sort_Changed(object? sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void Favourites_Toggled(object? sender, ToggledEventArgs e)
        {
            ApplyFilters();
        }

        private async void Country_Selected(object? sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.Count == 0)
                return;

            Country? country = e.CurrentSelection[0] as Country;
            if (country == null)
                return;

            CountriesView.SelectedItem = null; //so the same country can be tapped again

            // Open the detail page and pass the country name in the address
            await Shell.Current.GoToAsync($"detail?name={Uri.EscapeDataString(country.Name.Common)}");
        }
        private async Task LoadAsync(bool forceRefresh)
        {
            Spinner.IsRunning = true;
            StatusLabel.Text = "Loading...";

            _all = await _service.GetCountriesAsync(forceRefresh);

            FillRegions();
            ApplyFilters();

            StatusLabel.Text = _service.StatusMessage;
            Spinner.IsRunning = false;
        }

        // Builds the region drop-down from the data, with "All regions" first
        private void FillRegions()
        {
            string previous = RegionPicker.SelectedItem as string ?? "All regions";

            List<string> regions = new List<string>();
            foreach (Country country in _all)
            {
                if (country.Region != "" && !regions.Contains(country.Region))
                    regions.Add(country.Region);
            }

            regions.Sort();
            regions.Insert(0, "All regions");

            RegionPicker.ItemsSource = regions;

            int index = regions.IndexOf(previous);
            RegionPicker.SelectedIndex = index >= 0 ? index : 0;
        }
        private void ApplyFilters()
        {
            string text = (SearchBox.Text ?? "").Trim();
            string region = RegionPicker.SelectedItem as string ?? "All regions";
            bool favouritesOnly = FavouritesSwitch.IsToggled;

            // 1. Keep only the countries that match the search and region
            List<Country> matches = new List<Country>();
            foreach (Country country in _all)
            {
                bool matchesText = text.Length == 0
                    || country.Name.Common.Contains(text, StringComparison.OrdinalIgnoreCase);

                bool matchesRegion = region == "All regions" || country.Region == region;

                bool matchesFavourite = !favouritesOnly || _favouriteNames.Contains(country.Name.Common);

                if (matchesText && matchesRegion && matchesFavourite)
                    matches.Add(country);
            }
            // 2. Sort them
            switch (SortPicker.SelectedIndex)
            {
                case 1:
                    matches.Sort((a, b) => b.Population.CompareTo(a.Population));
                    break;
                case 2:
                    matches.Sort((a, b) => b.Area.CompareTo(a.Area));
                    break;
                case 3:
                    matches.Sort((a, b) => string.Compare(b.Name.Common, a.Name.Common, StringComparison.OrdinalIgnoreCase));
                    break;
                default:
                    matches.Sort((a, b) => string.Compare(a.Name.Common, b.Name.Common, StringComparison.OrdinalIgnoreCase));
                    break;

            }
            // 3. Show them
            _shown.Clear();
            foreach (Country country in matches)
            {
                _shown.Add(country);
            }
        }
    }
}
