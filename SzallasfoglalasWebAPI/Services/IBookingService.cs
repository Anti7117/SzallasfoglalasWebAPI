using SzallasfoglalasWebAPI.Common;
using SzallasfoglalasWebAPI.DTOs;
using SzallasfoglalasWebAPI.Models;

namespace SzallasfoglalasWebAPI.Services
{
    public interface IBookingService
    {
        Task<PagedResult<BookingDto>> GetAllAsync(BookingQuery query);
        Task<BookingDto> GetByIdAsync(int id);
        Task<BookingDto> CreateAsync(BookingCreateDto dto);
        Task UpdateAsync(int id, BookingUpdateDto dto);
        Task<BookingDto> ChangeStatusAsync(int id, BookingStatus target);
        Task<PagedResult<AvailableRoomDto>> GetAvailableRoomsAsync(AvailableRoomQuery query);
    }
}
