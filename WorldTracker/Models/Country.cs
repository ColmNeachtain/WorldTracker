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
