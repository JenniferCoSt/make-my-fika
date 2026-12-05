using MakeMyFika.Web.DTOs;
using MakeMyFika.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace MakeMyFika.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PastriesApiController : ControllerBase
    {
        private readonly IPastryService _pastryService;

        public PastriesApiController(IPastryService pastryService)
        {
            _pastryService = pastryService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PastryResponseDto>>> GetAll()
        {
            var pastries = await _pastryService.GetAllAsync();

            return Ok(pastries);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<PastryResponseDto>> GetOnePastry(int id)
        {
            var pastry = await _pastryService.GetByIdAsync(id);
            if (pastry == null) return NotFound();
            return Ok(pastry);
        }


        [HttpPost]
        public async Task<IActionResult> Create(PastryRequestDto pastryRequest)
        {
            var pastry = await _pastryService.CreateAsync(pastryRequest);
            return CreatedAtAction(nameof(GetOnePastry), new { id = pastry.Id }, pastry);
        }
    }
}
