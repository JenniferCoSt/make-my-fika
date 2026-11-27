using MakeMyFika.Web.Models;

namespace MakeMyFika.Web.Repositories;

public class PastryRepository : IPastryRepository
{
    private readonly List<Pastry> _pastries = new List<Pastry>();

    public PastryRepository()
    {
        Create(new Pastry { Name = "Kanelbulle", Ingredients = ["vetemjöl", "smör", "kanel", "socker"], Rating = 5, Topping = Topping.Parlsocker });
        Create(new Pastry { Name = "Kladdkaka", Ingredients = ["vetemjöl", "smör", "kakao"], Rating = 4, Topping = Topping.Florsocker });
        Create(new Pastry { Name = "Semla", Ingredients = ["vetemjöl", "kardemumma", "mandelmassa", "grädde"], Rating = 5, Topping = Topping.Gradde });
        Create(new Pastry { Name = "Choklad cupcake", Ingredients = ["vetemjöl", "kakao", "smör"], Rating = 3, Topping = Topping.Glasyr });
        Create(new Pastry { Name = "Lussekatt", Ingredients = ["vetemjöl", "smör", "saffran"], Rating = 4, Topping = Topping.None });
    }

    public Pastry Create(Pastry pastry)
    {
        pastry.Id = "pastry_" + Guid.NewGuid().ToString();
        _pastries.Add(pastry);
        return pastry;
    }

    public IEnumerable<Pastry> GetAll()
    {
        return _pastries;
    }

    public Pastry? GetById(string id)
    {
        return _pastries.FirstOrDefault((p) => p.Id == id);

    }
}
