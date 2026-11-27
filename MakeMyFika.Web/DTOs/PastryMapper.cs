using MakeMyFika.Web.Models;

namespace MakeMyFika.Web.DTOs;

public static class PastryMapper
{

    public static Pastry ToPastry(PastryRequestDto pastryRequest)
    {
        return new Pastry { Name = pastryRequest.Name, Ingredients = pastryRequest.Ingredients, Rating = pastryRequest.Rating, Topping = pastryRequest.Topping };
    }

    public static PastryResponseDto ToPastryResponse(Pastry pastry)
    {
        return new PastryResponseDto(pastry.Id, pastry.Name, pastry.Ingredients, pastry.Rating, pastry.Topping);
    }
}
