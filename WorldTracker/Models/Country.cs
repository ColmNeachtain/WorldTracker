using System.Text.Json.Serialization;

namespace WorldTracker.Models;

public class CountryName
{
    [JsonPropertyName("common")]
    public string Common { get; set; } = "";

    [JsonPropertyName("official")]
    public string official { get; set; } = "";
}

public class Flags
{
    [JsonPropertyName("png")]
    public string? Png { get; set; } = "";

    [JsonPropertyName("svg")]
    public string? Svg { get; set; } = "";
}

public class Currency
{
    [JsonPropertyName("code")]
    public string Code { get; set; } = "";

    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    [JsonPropertyName("symbol")]
    public string Symbol { get; set; } = "";

}

public class Country
{
    [JsonPropertyName("name")]
    public CountryName Name { get; set; } = new();

    [JsonPropertyName("capital")]
    public List<string> Capital { get; set; } = new();

    [JsonPropertyName("region")]
    public string Region { get; set; } = "";

    [JsonPropertyName("population")]
    public long Population { get; set; }

    [JsonPropertyName("area")]
    public double Area { get; set; } 

    [JsonPropertyName("flags")]
    public Flags Flag { get; set; } = new();

    [JsonPropertyName("languages")]
    public List<string> Languages { get; set; } = new();

    [JsonPropertyName("currencies")]
    public List<Currency> Currencies { get; set; } = new();

    [JsonPropertyName("borders")]
    public List<string> Borders { get; set; } = new();

    [JsonPropertyName("continents")]
    public List<string> Continents { get; set; } = new();

    [JsonPropertyName("latlng")]
    public List<double> LatLng { get; set; } = new();

    [JsonPropertyName("landlocked")]
    public bool LandLocked { get; set; }

    [JsonIgnore]
    public string CapitalText => Capital.Count > 0 ? string.Join(", ", Capital) : "No Capital";

    [JsonIgnore]
    public string LanguagesText => Languages.Count > 0 ? string.Join(", ", Languages) : "Not listed";

    [JsonIgnore]
    public string CurrenciesText => Currencies.Count > 0
        ? string.Join(", ", Currencies.Select(c => $"{c.Name} ({c.Symbol})"))
        : " Not listed";

    [JsonIgnore]
    public string FlagUrl => Flag.Png ?? "";

    [JsonIgnore]
    public bool HasFlag => !string.IsNullOrEmpty(Flag.Png);
}

