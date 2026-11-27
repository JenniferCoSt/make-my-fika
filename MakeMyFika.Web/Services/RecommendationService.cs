
using MakeMyFika.Web.DTOs;
using MakeMyFika.Web.Models;

namespace MakeMyFika.Web.Services;

public static class RecommendationService
{


    public static string GetRecommendation(CurrentWeather? weather, Topping topping)
    {
        if (weather == null) return "Ta din fika inne för säkerhets skull";
        if (topping == Topping.Florsocker && weather.WindSpeed > 20) return "Det är blåsigt ute. Ditt florsocker kommer att blåsa bort. Stanna inne!";
        if (topping == Topping.Gradde && weather.Temperature > 18) return "Det är varmt ute. Grädden kommer smälta. Stanna inne!";
        if (topping == Topping.Glasyr && weather.Precipitation > 0) return "Det regnar ute. Din glasyr kommer att smälta. Stanna inne!";
        if (weather.Temperature < 5) return "Det är kallt ute. Njut av fikat inne!";
        return "Det är perfekt väder för en utefika!";
    }
}
