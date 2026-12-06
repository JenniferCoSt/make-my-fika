
using MakeMyFika.Web.DTOs;
using MakeMyFika.Web.Repositories;

namespace MakeMyFika.Web.Services;

public class PastryService : IPastryService
{
    private readonly IPastryRepository _repository;

    public PastryService(IPastryRepository repository)
    {
        _repository = repository;
    }

    public async Task<PastryResponseDto> CreateAsync(PastryRequestDto pastryRequest)
    {
        var cleanedIngredients = pastryRequest.Ingredients
        .Select(i => i.ToLower().Trim())
        .Distinct()
        .ToList();

        var cleanedDto = pastryRequest with { Name = pastryRequest.Name.Trim(), Ingredients = cleanedIngredients };

        var existingIngredients = await _repository.GetIngredientsByNameAsync(cleanedIngredients);
        var pastry = PastryMapper.ToPastry(cleanedDto);

        foreach (var pi in pastry.Ingredients)
        {
            var matchingIngredient = existingIngredients.FirstOrDefault(e => e.Name == pi.Ingredient.Name);
            if (matchingIngredient != null)
            {
                pi.Ingredient = matchingIngredient;
            }
        }

        var savedPastry = await _repository.CreateAsync(pastry);
        return PastryMapper.ToPastryResponse(savedPastry);
    }

    public async Task<IEnumerable<PastryResponseDto>> GetAllAsync()
    {
        var pastries = await _repository.GetAllAsync();
        return pastries.Select(PastryMapper.ToPastryResponse).ToList();
    }

    public async Task<PastryResponseDto?> GetByIdAsync(int id)
    {
        var pastry = await _repository.GetByIdAsync(id);
        if (pastry == null) return null;

        return PastryMapper.ToPastryResponse(pastry);
    }
}