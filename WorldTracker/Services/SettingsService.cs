using System.Text.Json;
using WorldTracker.Models;

namespace WorldTracker.Services;

public class SettingsService
{
    private static readonly JsonSerializerOptions _options =
        new JsonSerializerOptions { WriteIndented = true };

    private readonly string _path =
        Path.Combine(FileSystem.Current.AppDataDirectory, "settings.json");

    public async Task <AppSettings> LoadAsync()
    {
        if (!File.Exists(_path))
            return new AppSettings();  //first run: defaults

        try
        {
            string json = await File.ReadAllTextAsync(_path);
            AppSettings? settings = JsonSerializer.Deserialize<AppSettings>(json);
            return settings ?? new AppSettings();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex.Message);
            return new AppSettings();   //damaged file: use defaults
        }
    }

    public async Task SaveAsync(AppSettings settings)
    {
        try
        {
            string json = JsonSerializer.Serialize(settings, _options);
            await File.WriteAllTextAsync(_path, json);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex.Message);
        }
    }
    
    //Switches the whole app between dark and light mode
    public static void ApplyTheme(string theme)
    {
        if (Application.Current == null)
            return;

        if (theme == "Light")
            Application.Current.UserAppTheme = AppTheme.Light;
        else if (theme == "Dark")
            Application.Current.UserAppTheme = AppTheme.Dark;
        else
            Application.Current.UserAppTheme = AppTheme.Unspecified;
    }
}
