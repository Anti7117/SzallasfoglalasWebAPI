using Microsoft.EntityFrameworkCore;
using SzallasfoglalasWebAPI.Data;
using SzallasfoglalasWebAPI.DTOs;
using SzallasfoglalasWebAPI.Models;

namespace SzallasfoglalasWebAPI.Services
{
    public class StatisticsService : IStatisticsService
    {
        private readonly SzallasfoglalasDbContext _context;

        public StatisticsService(SzallasfoglalasDbContext context)
        {
            _context = context;
        }

        public async Task<List<RoomTypeOccupancyDto>> GetOccupancyByRoomTypeAsync(StatisticsPeriodQuery query)
        {
            var from = query.From.GetValueOrDefault();
            var to = query.To.GetValueOrDefault();
            var periodNights = BookingRules.CalculateNights(from, to);

            var bookedByRoomType = await _context.Bookings
                .Where(BookingRules.OverlapsWith(from, to))
                .GroupBy(booking => booking.Room.RoomTypeId)
                .Select(group => new
                {
                    RoomTypeId = group.Key,
                    BookingCount = group.Count(),
                    BookedNights = group.Sum(booking =>
                        SqliteFunctions.JulianDay(booking.CheckOut < to ? booking.CheckOut : to)
                        - SqliteFunctions.JulianDay(booking.CheckIn > from ? booking.CheckIn : from))
                })
                .ToDictionaryAsync(row => row.RoomTypeId);

            var roomTypes = await _context.RoomTypes
                .OrderBy(roomType => roomType.Name)
                .Select(roomType => new
                {
                    roomType.Id,
                    roomType.Name,
                    ActiveRoomCount = roomType.Rooms.Count(room => room.IsActive)
                })
                .ToListAsync();

            return roomTypes.Select(roomType =>
            {
                bookedByRoomType.TryGetValue(roomType.Id, out var booked);
                var bookedNights = (int)Math.Round(booked?.BookedNights ?? 0);
                var availableNights = roomType.ActiveRoomCount * periodNights;

                return new RoomTypeOccupancyDto
                {
                    RoomTypeId = roomType.Id,
                    RoomTypeName = roomType.Name,
                    ActiveRoomCount = roomType.ActiveRoomCount,
                    BookingCount = booked?.BookingCount ?? 0,
                    BookedNights = bookedNights,
                    AvailableNights = availableNights,
                    OccupancyPercent = availableNights == 0 ? 0 : Math.Round(100.0 * bookedNights / availableNights, 1)
                };
            }).ToList();
        }

        public async Task<RevenueReportDto> GetRevenueAsync(StatisticsPeriodQuery query)
        {
            var from = query.From.GetValueOrDefault();
            var to = query.To.GetValueOrDefault();

            var months = await _context.Bookings
                .Where(booking => booking.Status != BookingStatus.Cancelled && booking.Status != BookingStatus.Pending)
                .Where(booking => booking.CheckIn >= from && booking.CheckIn < to)
                .GroupBy(booking => new { booking.CheckIn.Year, booking.CheckIn.Month })
                .Select(group => new MonthlyRevenueDto
                {
                    Year = group.Key.Year,
                    Month = group.Key.Month,
                    BookingCount = group.Count(),
                    Revenue = group.Sum(booking => booking.TotalPrice)
                })
                .OrderBy(month => month.Year)
                .ThenBy(month => month.Month)
                .ToListAsync();

            return new RevenueReportDto
            {
                From = from,
                To = to,
                BookingCount = months.Sum(month => month.BookingCount),
                TotalRevenue = months.Sum(month => month.Revenue),
                Months = months
            };
        }

        public async Task<List<RoomRatingDto>> GetRoomRatingsAsync()
        {
            return await _context.Reviews
                .GroupBy(review => new
                {
                    review.Booking.RoomId,
                    review.Booking.Room.Number,
                    RoomTypeName = review.Booking.Room.RoomType.Name
                })
                .Select(group => new RoomRatingDto
                {
                    RoomId = group.Key.RoomId,
                    RoomNumber = group.Key.Number,
                    RoomTypeName = group.Key.RoomTypeName,
                    ReviewCount = group.Count(),
                    AverageRating = Math.Round(group.Average(review => (double)review.Rating), 2)
                })
                .OrderByDescending(rating => rating.AverageRating)
                .ThenBy(rating => rating.RoomNumber)
                .ToListAsync();
        }

        public async Task<List<TopGuestDto>> GetTopGuestsAsync(TopGuestsQuery query)
        {
            return await _context.Bookings
                .Where(booking => booking.Status != BookingStatus.Cancelled)
                .GroupBy(booking => new { booking.GuestId, booking.Guest.Name, booking.Guest.Email })
                .Select(group => new TopGuestDto
                {
                    GuestId = group.Key.GuestId,
                    Name = group.Key.Name,
                    Email = group.Key.Email,
                    BookingCount = group.Count(),
                    TotalSpent = group.Sum(booking => booking.TotalPrice)
                })
                .OrderByDescending(guest => guest.BookingCount)
                .ThenByDescending(guest => guest.TotalSpent)
                .Take(query.Top)
                .ToListAsync();
        }
    }
}
