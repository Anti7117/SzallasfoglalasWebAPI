using SzallasfoglalasWebAPI.Common;
using SzallasfoglalasWebAPI.DTOs;

namespace SzallasfoglalasWebAPI.Services
{
    public interface IGuestService
    {
        Task<PagedResult<GuestDto>> GetAllAsync(GuestQuery query);
        Task<GuestDto> GetByIdAsync(int id);
        Task<GuestDto> CreateAsync(GuestCreateDto dto);
        Task UpdateAsync(int id, GuestUpdateDto dto);
        Task DeleteAsync(int id);
    }
}
