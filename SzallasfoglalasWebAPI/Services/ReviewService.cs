using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SzallasfoglalasWebAPI.Common;
using SzallasfoglalasWebAPI.Data;
using SzallasfoglalasWebAPI.DTOs;
using SzallasfoglalasWebAPI.Exceptions;
using SzallasfoglalasWebAPI.Models;

namespace SzallasfoglalasWebAPI.Services
{
    public class ReviewService : IReviewService
    {
        private static readonly Expression<Func<Review, ReviewDto>> ToDto = review => new ReviewDto
        {
            Id = review.Id,
            BookingId = review.BookingId,
            GuestName = review.Booking.Guest.Name,
            RoomNumber = review.Booking.Room.Number,
            Rating = review.Rating,
            Comment = review.Comment,
            CreatedAt = review.CreatedAt
        };

        private readonly SzallasfoglalasDbContext _context;
        private readonly TimeProvider _timeProvider;

        public ReviewService(SzallasfoglalasDbContext context, TimeProvider timeProvider)
        {
            _context = context;
            _timeProvider = timeProvider;
        }

        public async Task<PagedResult<ReviewDto>> GetAllAsync(ReviewQuery query)
        {
            IQueryable<Review> reviews = _context.Reviews;

            if (query.RoomId.HasValue)
            {
                var roomId = query.RoomId.Value;
                reviews = reviews.Where(review => review.Booking.RoomId == roomId);
            }

            if (query.MinRating.HasValue)
            {
                var minRating = query.MinRating.Value;
                reviews = reviews.Where(review => review.Rating >= minRating);
            }

            var sorted = query.SortBy?.ToLowerInvariant() switch
            {
                "rating" => query.Descending
                    ? reviews.OrderByDescending(review => review.Rating)
                    : reviews.OrderBy(review => review.Rating),
                _ => query.Descending
                    ? reviews.OrderByDescending(review => review.CreatedAt)
                    : reviews.OrderBy(review => review.CreatedAt)
            };

            return await sorted
                .ThenBy(review => review.Id)
                .Select(ToDto)
                .ToPagedResultAsync(query.Page, query.PageSize);
        }

        public async Task<ReviewDto> GetByIdAsync(int id)
        {
            var review = await _context.Reviews
                .Where(review => review.Id == id)
                .Select(ToDto)
                .FirstOrDefaultAsync();

            return review ?? throw new NotFoundException($"A(z) {id} azonosítójú értékelés nem található.");
        }

        public async Task<ReviewDto> CreateAsync(ReviewCreateDto dto)
        {
            var booking = await _context.Bookings
                .Include(booking => booking.Review)
                .FirstOrDefaultAsync(booking => booking.Id == dto.BookingId)
                ?? throw new NotFoundException($"A(z) {dto.BookingId} azonosítójú foglalás nem található.");

            BookingRules.EnsureCanBeReviewed(booking);

            var review = new Review
            {
                BookingId = booking.Id,
                Rating = dto.Rating,
                Comment = dto.Comment,
                CreatedAt = _timeProvider.GetLocalNow().DateTime
            };

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(review.Id);
        }
    }
}
