using MakeMyFika.Web.Models;

namespace MakeMyFika.Web.Repositories;

public interface IPastryRepository
{
    Task<Pastry> CreateAsync(Pastry pastry);
    Task<Pastry?> GetByIdAsync(int id);
    Task<IEnumerable<Pastry>> GetAllAsync();
    Task<List<Ingredient>> GetIngredientsByNameAsync(List<string> ingredients);
}
