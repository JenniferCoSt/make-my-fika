using MakeMyFika.Web.Models;

namespace MakeMyFika.Web.DTOs;

public static class PastryMapper
{

    public static Pastry ToPastry(PastryRequestDto pastryRequest)
    {
        return new Pastry
        {
            Name = pastryRequest.Name,
            Ingredients = pastryRequest.Ingredients
            .Select(i => new PastryIngredient { Ingredient = new Ingredient { Name = i } })
            .ToList(),
            Rating = pastryRequest.Rating,
            Topping = pastryRequest.Topping
        };
    }

    public static PastryResponseDto ToPastryResponse(Pastry pastry)
    {
        return new PastryResponseDto(
            pastry.Id,
            pastry.Name,
            pastry.Ingredients
            .Select(pi => pi.Ingredient.Name)
            .ToList(),
            pastry.Rating,
            pastry.Topping);
    }
}
