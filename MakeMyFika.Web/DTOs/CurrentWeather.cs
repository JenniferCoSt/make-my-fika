using System.Text.Json.Serialization;

namespace MakeMyFika.Web.DTOs;

public record CurrentWeather
{

    [JsonPropertyName("temperature_2m")]
    public double Temperature { get; init; }
    public double Precipitation { get; init; }

    [JsonPropertyName("wind_speed_10m")]
    public double WindSpeed { get; init; }
}
