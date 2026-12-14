using Microsoft.AspNetCore.Mvc;
using SzallasfoglalasWebAPI.Common;
using SzallasfoglalasWebAPI.DTOs;
using SzallasfoglalasWebAPI.Models;
using SzallasfoglalasWebAPI.Services;

namespace SzallasfoglalasWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingsController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<BookingDto>>> GetBookings([FromQuery] BookingQuery query)
        {
            return Ok(await _bookingService.GetAllAsync(query));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BookingDto>> GetBooking(int id)
        {
            return Ok(await _bookingService.GetByIdAsync(id));
        }

        [HttpPost]
        public async Task<ActionResult<BookingDto>> CreateBooking(BookingCreateDto dto)
        {
            var created = await _bookingService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetBooking), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBooking(int id, BookingUpdateDto dto)
        {
            await _bookingService.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpPost("{id}/confirm")]
        public async Task<ActionResult<BookingDto>> ConfirmBooking(int id)
        {
            return Ok(await _bookingService.ChangeStatusAsync(id, BookingStatus.Confirmed));
        }

        [HttpPost("{id}/check-in")]
        public async Task<ActionResult<BookingDto>> CheckInBooking(int id)
        {
            return Ok(await _bookingService.ChangeStatusAsync(id, BookingStatus.CheckedIn));
        }

        [HttpPost("{id}/check-out")]
        public async Task<ActionResult<BookingDto>> CheckOutBooking(int id)
        {
            return Ok(await _bookingService.ChangeStatusAsync(id, BookingStatus.CheckedOut));
        }

        [HttpPost("{id}/cancel")]
        public async Task<ActionResult<BookingDto>> CancelBooking(int id)
        {
            return Ok(await _bookingService.ChangeStatusAsync(id, BookingStatus.Cancelled));
        }
    }
}
