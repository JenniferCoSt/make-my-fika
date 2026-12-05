using MakeMyFika.Web.Models;

namespace MakeMyFika.Web.DTOs;

public record PastryResponseDto(int Id, string Name, List<string> Ingredients, int Rating, Topping Topping);
