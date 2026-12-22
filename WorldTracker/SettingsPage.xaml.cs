using WorldTracker.Models;
using WorldTracker.Services;

namespace WorldTracker;

	public partial class SettingsPage : ContentPage
	{
		private readonly SettingsService _service = new SettingsService();

		private readonly List<string> _themes = new List<string> { "System", "Light", "Dark" };
		private readonly List<string> _sort = new List<string>
		{
			"Name (A to Z)",
			"Population(High to Low)",
			"Area (Large to Small)",
			"Name (Z to A)"
		};

		public SettingsPage()
		{
			InitializeComponent();
			ThemePicker.ItemsSource = _themes;
			DefaultSortPicker.ItemsSource = _sort;
		}

		protected override async void OnAppearing()
		{
			base.OnAppearing();

			AppSettings settings = await _service.LoadAsync();

			int themeIndex = _themes.IndexOf(settings.Theme);
			ThemePicker.SelectedIndex = themeIndex >= 0 ? themeIndex : 0;

			int sortIndex = settings.DefaultSort;
			if (sortIndex < 0 || sortIndex >= _sort.Count)
				sortIndex = 0;
			DefaultSortPicker.SelectedIndex = sortIndex;

			StartFavouritesSwitch.IsToggled = settings.StartWithFavourites;
			StatusLabel.Text = "";
		}

		private async void Save_Clicked(object? sender, EventArgs e)
		{
			AppSettings settings = new AppSettings();
			settings.Theme = ThemePicker.SelectedItem as string ?? "System";
			settings.DefaultSort = DefaultSortPicker.SelectedIndex < 0 ? 0 : DefaultSortPicker.SelectedIndex;
			settings.StartWithFavourites = StartFavouritesSwitch.IsToggled;

			await _service.SaveAsync(settings);
			SettingsService.ApplyTheme(settings.Theme);

		StatusLabel.Text = "Settings saved";
		}
	}


//all working on android up to now