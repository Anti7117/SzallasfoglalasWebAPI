using SzallasfoglalasWebAPI.Common;
using SzallasfoglalasWebAPI.DTOs;

namespace SzallasfoglalasWebAPI.Services
{
    public interface IRoomTypeService
    {
        Task<PagedResult<RoomTypeDto>> GetAllAsync(PageQuery query);
        Task<RoomTypeDto> GetByIdAsync(int id);
        Task<RoomTypeDto> CreateAsync(RoomTypeCreateDto dto);
        Task UpdateAsync(int id, RoomTypeUpdateDto dto);
        Task DeleteAsync(int id);
    }
}
