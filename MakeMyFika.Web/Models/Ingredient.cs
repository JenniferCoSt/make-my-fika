namespace MakeMyFika.Web.Models;

public class Ingredient
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public List<PastryIngredient> PastryIngredients { get; set; } = [];
}