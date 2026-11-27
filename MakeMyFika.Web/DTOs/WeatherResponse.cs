namespace MakeMyFika.Web.DTOs;

public record  WeatherResponse
{
    public CurrentWeather Current { get; init; }
}
