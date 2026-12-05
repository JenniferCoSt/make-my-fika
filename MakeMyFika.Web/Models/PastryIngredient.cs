
namespace MakeMyFika.Web.Models;

public class PastryIngredient
{
    public int PastryId { get; set; }
    public Pastry Pastry { get; set; }
    public int IngredientId { get; set; }
    public Ingredient Ingredient { get; set; }
    public string? Amount { get; set; }
}