using MakeMyFika.Web.Models;

namespace MakeMyFika.Web.DTOs;

public record PastryRequestDto
{
    public string Name { get; init; }
    public List<string> Ingredients { get; init; }
    public int Rating { get; init; }
    
    public Topping Topping { get; init; }
}
