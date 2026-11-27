using MakeMyFika.Web.Models;

namespace MakeMyFika.Web.Repositories;

public interface IPastryRepository
{
    Pastry Create(Pastry pastry);
    Pastry? GetById(string id);
    IEnumerable<Pastry> GetAll();

}
