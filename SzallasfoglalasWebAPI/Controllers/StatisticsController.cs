using Microsoft.AspNetCore.Mvc;
using SzallasfoglalasWebAPI.DTOs;
using SzallasfoglalasWebAPI.Services;

namespace SzallasfoglalasWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatisticsController : ControllerBase
    {
        private readonly IStatisticsService _statisticsService;

        public StatisticsController(IStatisticsService statisticsService)
        {
            _statisticsService = statisticsService;
        }

        [HttpGet("occupancy")]
        public async Task<ActionResult<List<RoomTypeOccupancyDto>>> GetOccupancy([FromQuery] StatisticsPeriodQuery query)
        {
            return Ok(await _statisticsService.GetOccupancyByRoomTypeAsync(query));
        }

        [HttpGet("revenue")]
        public async Task<ActionResult<RevenueReportDto>> GetRevenue([FromQuery] StatisticsPeriodQuery query)
        {
            return Ok(await _statisticsService.GetRevenueAsync(query));
        }

        [HttpGet("room-ratings")]
        public async Task<ActionResult<List<RoomRatingDto>>> GetRoomRatings()
        {
            return Ok(await _statisticsService.GetRoomRatingsAsync());
        }

        [HttpGet("top-guests")]
        public async Task<ActionResult<List<TopGuestDto>>> GetTopGuests([FromQuery] TopGuestsQuery query)
        {
            return Ok(await _statisticsService.GetTopGuestsAsync(query));
        }
    }
}
