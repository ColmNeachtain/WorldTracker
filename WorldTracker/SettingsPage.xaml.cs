using WorldTracker.Models;
using WorldTracker.Services;

namespace WorldTracker;

public partial class SettingsPage : ContentPage
{
	private readonly SettingsService _service = new SettingsService();

    // The loaded settings. Kept in a field so the picture name isn't lost when saving.
    private AppSettings _settings = new AppSettings();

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

		ShowPicture();
	}

	private void ShowPicture()
	{
		if(_settings.ProfileImage == "")
		{
			PictureView.Source = null;
			return;
		}

		string path = Path.Combine(FileSystem.Current.AppDataDirectory, _settings.ProfileImage);
		if (File.Exists(path))
			PictureView.Source = ImageSource.FromFile(path);
		else
			PictureView.Source = null;	//saved picture is missing
	}

	private async void Save_Clicked(object? sender, EventArgs e)
	{
		AppSettings settings = new AppSettings();
        // Update the existing settings, so the picture name is kept
        settings.Theme = ThemePicker.SelectedItem as string ?? "System";
		settings.DefaultSort = DefaultSortPicker.SelectedIndex < 0 ? 0 : DefaultSortPicker.SelectedIndex;
		settings.StartWithFavourites = StartFavouritesSwitch.IsToggled;

		await _service.SaveAsync(settings);
		SettingsService.ApplyTheme(settings.Theme);

	StatusLabel.Text = "Settings saved";
	}

	private async void ChooseImage_Clicked(object? sender, EventArgs e)
	{
		try
		{
			FileResult? file = await FilePicker.Default.PickAsync(new PickOptions
			{
				PickerTitle = "Choose a picture",
				FileTypes = FilePickerFileType.Images
			});

			if (file == null)
				return;     //the user cancelled


			//Copy the picture into the apps own Folder with a new name
			string extension = Path.GetExtension(file.FileName);
            string newName = "profile_" + DateTime.Now.Ticks + extension;
            string newPath = Path.Combine(FileSystem.Current.AppDataDirectory, newName);

			using (Stream source = await file.OpenReadAsync())
			using (FileStream target = File.Create(newPath))
			{
				await source.CopyToAsync(target);
			}

			//Remove the previous picture
			if (_settings.ProfileImage != "")
			{
				string oldPath = Path.Combine(FileSystem.Current.AppDataDirectory, _settings.ProfileImage);
				if (File.Exists(oldPath))
					File.Delete(oldPath);
			}

            // Save the new file name in the settings JSON
            _settings.ProfileImage = newName;
			await _service.SaveAsync(_settings);

			ShowPicture();
			StatusLabel.Text = "Picture saved";
		}
		catch (Exception ex)
		{
			System.Diagnostics.Debug.WriteLine(ex.Message);
			StatusLabel.Text = "Could not load that picture.";
		}
	}
}


