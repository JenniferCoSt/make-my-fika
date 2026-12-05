using MakeMyFika.Web.Models;

namespace MakeMyFika.Web.Repositories;

public interface IPastryRepository
{
    Pastry Create(Pastry pastry);
    Pastry? GetById(int id);
    IEnumerable<Pastry> GetAll();

}
