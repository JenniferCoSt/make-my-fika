using MakeMyFika.Web.Models;

namespace MakeMyFika.Web.Repositories;

public class PastryRepository : IPastryRepository
{
    private readonly List<Pastry> _pastries = new List<Pastry>();

    public PastryRepository()
    {
    }

    public Pastry Create(Pastry pastry)
    {
        pastry.Id = Random.Shared.Next();
        _pastries.Add(pastry);
        return pastry;
    }

    public IEnumerable<Pastry> GetAll()
    {
        return _pastries;
    }

    public Pastry? GetById(int id)
    {
        return _pastries.FirstOrDefault((p) => p.Id == id);

    }
}
