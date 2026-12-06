using MakeMyFika.Web.Data;
using MakeMyFika.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace MakeMyFika.Web.Repositories;

public class PastryRepository : IPastryRepository
{
    private readonly FikaDbContext _context;

    public PastryRepository(FikaDbContext context)
    {
        _context = context;
    }

    public async Task<Pastry> CreateAsync(Pastry pastry)
    {
        _context.Pastries.Add(pastry);
        await _context.SaveChangesAsync();
        return pastry;
    }

    public async Task<IEnumerable<Pastry>> GetAllAsync()
    {
        return await _context.Pastries
        .Include(p => p.Ingredients)
        .ThenInclude(pi => pi.Ingredient)
        .ToListAsync();
    }
    public async Task<Pastry?> GetByIdAsync(int id)
    {
        return await _context.Pastries
        .Include(p => p.Ingredients)
        .ThenInclude(pi => pi.Ingredient)
        .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<List<Ingredient>> GetIngredientsByNameAsync(List<string> ingredients)
    {
        return await _context.Ingredients
        .Where(i => ingredients
        .Contains(i.Name))
        .ToListAsync();
    }
}
