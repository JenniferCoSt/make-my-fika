
using MakeMyFika.Web.DTOs;
using MakeMyFika.Web.Models;

namespace MakeMyFika.Web.Services;

public interface IPastryService
{
    Task<PastryResponseDto> CreateAsync(PastryRequestDto pastryRequest);
    Task<IEnumerable<PastryResponseDto>> GetAllAsync();
    Task<PastryResponseDto?> GetByIdAsync(int id);
}
