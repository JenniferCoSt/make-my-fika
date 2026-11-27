using MakeMyFika.Web.DTOs;
using MakeMyFika.Web.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MakeMyFika.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PastriesApiController : ControllerBase
    {
        private readonly IPastryRepository _pastryRepository;

        public PastriesApiController(IPastryRepository pastryRepository)
        {
            _pastryRepository = pastryRepository;
        }

        [HttpGet]
        public ActionResult<List<PastryResponseDto>> GetAll()
        {
            var pastries = _pastryRepository.GetAll().Select((p) => PastryMapper.ToPastryResponse(p)).ToList();

            return pastries;
        }


        [HttpGet("{id}")]
        public ActionResult<PastryResponseDto> GetOnePastry(string id)
        {
            var pastry = _pastryRepository.GetById(id);
            if (pastry == null) return NotFound();
            var response = PastryMapper.ToPastryResponse(pastry);
            return Ok(response);
        }


        [HttpPost]
        public IActionResult Create(PastryRequestDto pastryRequest)
        {
            var pastry = PastryMapper.ToPastry(pastryRequest);
            _pastryRepository.Create(pastry);
            var response = PastryMapper.ToPastryResponse(pastry);
            return CreatedAtAction(nameof(GetOnePastry), new { id = pastry.Id }, response);
        }
    }
}
