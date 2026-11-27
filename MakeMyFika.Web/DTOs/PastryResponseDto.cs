using MakeMyFika.Web.Models;

namespace MakeMyFika.Web.DTOs;

public record PastryResponseDto(string Id, string Name, List<string> Ingredients, int Rating, Topping Topping);
