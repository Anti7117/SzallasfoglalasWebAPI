using SzallasfoglalasWebAPI.Common;
using SzallasfoglalasWebAPI.DTOs;

namespace SzallasfoglalasWebAPI.Services
{
    public interface IReviewService
    {
        Task<PagedResult<ReviewDto>> GetAllAsync(ReviewQuery query);
        Task<ReviewDto> GetByIdAsync(int id);
        Task<ReviewDto> CreateAsync(ReviewCreateDto dto);
    }
}
