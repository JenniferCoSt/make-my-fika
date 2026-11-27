using System.ComponentModel.DataAnnotations;
using MakeMyFika.Web.Models;

namespace MakeMyFika.Web.DTOs;

public record PastryRequestDto
{
    [Required(ErrorMessage = "Bullar måste ha namn")]
    [MinLength(3, ErrorMessage = "Namn måste vara 3-20 tecken långt")]
    [MaxLength(20, ErrorMessage = "Namn måste vara 3-20 tecken långt")]
    public string Name { get; init; }

    [Required(ErrorMessage = "En bulle kan inte skapas ur tomma intet")]
    [MinLength(2, ErrorMessage = "En bulle består inte av en enda ingrediens")]
    public List<string> Ingredients { get; init; }

    [Range(1, 5, ErrorMessage = "Rating måste vara mellan 1-5")]
    public int Rating { get; init; }

    public Topping Topping { get; init; }
}
