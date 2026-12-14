using Microsoft.AspNetCore.Mvc;
using SzallasfoglalasWebAPI.Common;
using SzallasfoglalasWebAPI.DTOs;
using SzallasfoglalasWebAPI.Services;

namespace SzallasfoglalasWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GuestsController : ControllerBase
    {
        private readonly IGuestService _guestService;

        public GuestsController(IGuestService guestService)
        {
            _guestService = guestService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<GuestDto>>> GetGuests([FromQuery] GuestQuery query)
        {
            return Ok(await _guestService.GetAllAsync(query));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<GuestDto>> GetGuest(int id)
        {
            return Ok(await _guestService.GetByIdAsync(id));
        }

        [HttpPost]
        public async Task<ActionResult<GuestDto>> CreateGuest(GuestCreateDto dto)
        {
            var created = await _guestService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetGuest), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateGuest(int id, GuestUpdateDto dto)
        {
            await _guestService.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGuest(int id)
        {
            await _guestService.DeleteAsync(id);
            return NoContent();
        }
    }
}
