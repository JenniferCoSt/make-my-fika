using MakeMyFika.Web.DTOs;


namespace MakeMyFika.Web.Clients;

public class WeatherClient
{
    private readonly HttpClient _httpClient;

    private readonly string BASE_URL = "https://api.open-meteo.com/v1";
    public WeatherClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<WeatherResponse?> GetWeatherAsync()
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<WeatherResponse>(BASE_URL + "/forecast?latitude=59.33&longitude=18.07&current=temperature_2m,precipitation,wind_speed_10m");
            return response;
        }
        catch
        {
            return null;
        }
    }
}
