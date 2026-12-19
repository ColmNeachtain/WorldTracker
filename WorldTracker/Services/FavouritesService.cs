using System.Security.Cryptography.X509Certificates;
using System.Text.Json;

namespace WorldTracker.Services;

public class FavouritesService
{
    private static readonly JsonSerializerOptions _options =
        new JsonSerializerOptions { WriteIndented = true };

    private readonly string _path =
        Path.Combine(FileSystem.Current.AppDataDirectory, "favourites.json");

    //Reads the saved list of favourite countrys
    public async Task<List<string>> LoadAsync()
    {
        if (!File.Exists(_path))
            return new List<string>(); //First Run no favourites yet

        try
        {
            string json = await File.ReadAllTextAsync(_path);
            List<string>? names = JsonSerializer.Deserialize<List<string>>(json);
            return names ?? new List<string>();
        }
        catch (Exception ex)
        { 
            System.Diagnostics.Debug.WriteLine(ex.Message);
            return new List<string>();      //start fresh file
        }    
    }

    public async Task SaveAsync(List<string> names)
    {
        try
        {
            string json = JsonSerializer.Serialize(names, _options);
            await File.WriteAllTextAsync(_path, json);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex.Message);
        }
    }

    public async Task<bool> IsFavouriteAsync(string name)
    {
        List<string> names = await LoadAsync();
        return names.Contains(name);
    }

    //adds or removes the country. Returns true if it is now a favourite
    public async Task<bool> ToggleAsync(string name)
    {
        List<string> names = await LoadAsync();
        bool nowFavourite;

        if(names.Contains(name))
        {
            names.Remove(name);
            nowFavourite = false;
        }
        else
        {
            names.Add(name);
            nowFavourite = true;
        }

        await SaveAsync(names);
        return nowFavourite;
    }
}