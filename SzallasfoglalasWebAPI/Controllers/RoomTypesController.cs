using Microsoft.AspNetCore.Mvc;
using SzallasfoglalasWebAPI.Common;
using SzallasfoglalasWebAPI.DTOs;
using SzallasfoglalasWebAPI.Services;

namespace SzallasfoglalasWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomTypesController : ControllerBase
    {
        private readonly IRoomTypeService _roomTypeService;

        public RoomTypesController(IRoomTypeService roomTypeService)
        {
            _roomTypeService = roomTypeService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<RoomTypeDto>>> GetRoomTypes([FromQuery] PageQuery query)
        {
            return Ok(await _roomTypeService.GetAllAsync(query));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RoomTypeDto>> GetRoomType(int id)
        {
            return Ok(await _roomTypeService.GetByIdAsync(id));
        }

        [HttpPost]
        public async Task<ActionResult<RoomTypeDto>> CreateRoomType(RoomTypeCreateDto dto)
        {
            var created = await _roomTypeService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetRoomType), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRoomType(int id, RoomTypeUpdateDto dto)
        {
            await _roomTypeService.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRoomType(int id)
        {
            await _roomTypeService.DeleteAsync(id);
            return NoContent();
        }
    }
}
