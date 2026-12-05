
namespace MakeMyFika.Web.Models;

public class Pastry
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public List<PastryIngredient> Ingredients { get; set; } = [];
    public int Rating { get; set; }

    public Topping Topping { get; set; }
}
