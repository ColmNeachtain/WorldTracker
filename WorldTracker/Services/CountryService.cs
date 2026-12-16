using System.Text.Json;
using WorldTracker.Models;

namespace WorldTracker.Services;

public class CountryService
{
    private const string DataUrl =
        "https://raw.githubusercontent.com/DonH-ITS/jsonfiles/main/countries-2026.json";

    private static readonly HttpClient _http = new HttpClient();

    private readonly string _cachePath =
        Path.Combine(FileSystem.Current.AppDataDirectory, "countries.json");

    //A message the page can show the user
    public string StatusMessage { get; private set; } = "";

    public async Task<List<Country>> GetCountriesAsync(bool forcefresh = false)
    {
        StatusMessage = "";

        //1. Use the saved copy if we have one
        if(!forcefresh)
        {
            List<Country>? cached = await LoadFromCacheAsync();
            if(cached != null)
            {
                StatusMessage = "Loaded from saved data.";
                return cached;
            }
        }

        //2. Otherwise download
        try
        {
            using var response = await _http.GetAsync(DataUrl);

            if (response.IsSuccessStatusCode)
            {
                string json = await response.Content.ReadAsStringAsync();
                List<Country>? downloaded = Parse(json);

                if (downloaded != null)
                {
                    //Only save once we know the data is valid
                    await File.WriteAllTextAsync(_cachePath, json);
                    StatusMessage = "downloaded fresh data.";
                    return downloaded;
                }

                StatusMessage = "The data was not in the expected format.";
            }
            else
            {
                StatusMessage = "Could not download the data.";
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex.Message);
            StatusMessage = "Coild not download the data. Check your connection.";
        }

        //3.Download failed: fall back to the saved copy
        List<Country>? fallback = await LoadFromCacheAsync();
        if (fallback != null)
        {
            StatusMessage += " Showing saved data instead.";
            return fallback;
        }

        StatusMessage += "No saved data yet. ";
        return new List<Country>(); 
    }
    private async Task<List<Country>?> LoadFromCacheAsync()
    {
        if (!File.Exists(_cachePath))
            return null;

        try
        {
            string json = await File.ReadAllTextAsync(_cachePath);
            return Parse(json);
        }
        catch(Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex.Message);
            return null;
        }
    }

    private static List<Country>? Parse(string json)
    {
        try
        {
            List<Country>? list = JsonSerializer.Deserialize<List<Country>>(json);

            if (list == null || list.Count == 0)
                return null;

            return list.Where(c => !string.IsNullOrWhiteSpace(c.Name.Common)).ToList();
        }
        catch(JsonException ex)
        {
            System.Diagnostics.Debug.WriteLine(ex.Message);
            return null;
        }
    }
}

