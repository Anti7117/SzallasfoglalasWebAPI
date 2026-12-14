using Microsoft.AspNetCore.Mvc;
using SzallasfoglalasWebAPI.Common;
using SzallasfoglalasWebAPI.DTOs;
using SzallasfoglalasWebAPI.Services;

namespace SzallasfoglalasWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomsController : ControllerBase
    {
        private readonly IRoomService _roomService;

        public RoomsController(IRoomService roomService)
        {
            _roomService = roomService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<RoomDto>>> GetRooms([FromQuery] RoomQuery query)
        {
            return Ok(await _roomService.GetAllAsync(query));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<RoomDto>> GetRoom(int id)
        {
            return Ok(await _roomService.GetByIdAsync(id));
        }

        [HttpPost]
        public async Task<ActionResult<RoomDto>> CreateRoom(RoomCreateDto dto)
        {
            var created = await _roomService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetRoom), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateRoom(int id, RoomUpdateDto dto)
        {
            await _roomService.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteRoom(int id)
        {
            await _roomService.DeleteAsync(id);
            return NoContent();
        }
    }
}
