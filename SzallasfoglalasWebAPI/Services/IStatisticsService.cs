using SzallasfoglalasWebAPI.DTOs;

namespace SzallasfoglalasWebAPI.Services
{
    public interface IStatisticsService
    {
        Task<List<RoomTypeOccupancyDto>> GetOccupancyByRoomTypeAsync(StatisticsPeriodQuery query);
        Task<RevenueReportDto> GetRevenueAsync(StatisticsPeriodQuery query);
        Task<List<RoomRatingDto>> GetRoomRatingsAsync();
        Task<List<TopGuestDto>> GetTopGuestsAsync(TopGuestsQuery query);
    }
}
