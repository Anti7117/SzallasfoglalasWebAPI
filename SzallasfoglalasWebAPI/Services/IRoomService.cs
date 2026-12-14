using SzallasfoglalasWebAPI.Common;
using SzallasfoglalasWebAPI.DTOs;

namespace SzallasfoglalasWebAPI.Services
{
    public interface IRoomService
    {
        Task<PagedResult<RoomDto>> GetAllAsync(RoomQuery query);
        Task<RoomDto> GetByIdAsync(int id);
        Task<RoomDto> CreateAsync(RoomCreateDto dto);
        Task UpdateAsync(int id, RoomUpdateDto dto);
        Task DeleteAsync(int id);
    }
}
