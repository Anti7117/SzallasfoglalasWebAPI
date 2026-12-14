using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SzallasfoglalasWebAPI.Common;
using SzallasfoglalasWebAPI.Data;
using SzallasfoglalasWebAPI.DTOs;
using SzallasfoglalasWebAPI.Exceptions;
using SzallasfoglalasWebAPI.Models;

namespace SzallasfoglalasWebAPI.Services
{
    public class BookingService : IBookingService
    {
        private static readonly Expression<Func<Booking, BookingDto>> ToDto = booking => new BookingDto
        {
            Id = booking.Id,
            GuestId = booking.GuestId,
            GuestName = booking.Guest.Name,
            RoomId = booking.RoomId,
            RoomNumber = booking.Room.Number,
            RoomTypeName = booking.Room.RoomType.Name,
            CheckIn = booking.CheckIn,
            CheckOut = booking.CheckOut,
            NumberOfGuests = booking.NumberOfGuests,
            Status = booking.Status,
            TotalPrice = booking.TotalPrice,
            CreatedAt = booking.CreatedAt,
            HasReview = booking.Review != null
        };

        private readonly SzallasfoglalasDbContext _context;
        private readonly TimeProvider _timeProvider;

        public BookingService(SzallasfoglalasDbContext context, TimeProvider timeProvider)
        {
            _context = context;
            _timeProvider = timeProvider;
        }

        private DateTime Now => _timeProvider.GetLocalNow().DateTime;

        private DateOnly Today => DateOnly.FromDateTime(Now);

        public async Task<PagedResult<BookingDto>> GetAllAsync(BookingQuery query)
        {
            IQueryable<Booking> bookings = _context.Bookings;

            if (query.From.HasValue)
            {
                var from = query.From.Value;
                bookings = bookings.Where(booking => booking.CheckOut > from);
            }

            if (query.To.HasValue)
            {
                var to = query.To.Value;
                bookings = bookings.Where(booking => booking.CheckIn < to);
            }

            if (query.Status.HasValue)
            {
                var status = query.Status.Value;
                bookings = bookings.Where(booking => booking.Status == status);
            }

            if (query.GuestId.HasValue)
            {
                var guestId = query.GuestId.Value;
                bookings = bookings.Where(booking => booking.GuestId == guestId);
            }

            var sorted = query.SortBy?.ToLowerInvariant() switch
            {
                "checkout" => query.Descending
                    ? bookings.OrderByDescending(booking => booking.CheckOut)
                    : bookings.OrderBy(booking => booking.CheckOut),
                "totalprice" => query.Descending
                    ? bookings.OrderByDescending(booking => booking.TotalPrice)
                    : bookings.OrderBy(booking => booking.TotalPrice),
                "createdat" => query.Descending
                    ? bookings.OrderByDescending(booking => booking.CreatedAt)
                    : bookings.OrderBy(booking => booking.CreatedAt),
                _ => query.Descending
                    ? bookings.OrderByDescending(booking => booking.CheckIn)
                    : bookings.OrderBy(booking => booking.CheckIn)
            };

            return await sorted
                .ThenBy(booking => booking.Id)
                .Select(ToDto)
                .ToPagedResultAsync(query.Page, query.PageSize);
        }

        public async Task<BookingDto> GetByIdAsync(int id)
        {
            var booking = await _context.Bookings
                .Where(booking => booking.Id == id)
                .Select(ToDto)
                .FirstOrDefaultAsync();

            return booking ?? throw new NotFoundException($"A(z) {id} azonosítójú foglalás nem található.");
        }

        public async Task<BookingDto> CreateAsync(BookingCreateDto dto)
        {
            var checkIn = dto.CheckIn.GetValueOrDefault();
            var checkOut = dto.CheckOut.GetValueOrDefault();

            if (!await _context.Guests.AnyAsync(guest => guest.Id == dto.GuestId))
            {
                throw new NotFoundException($"A(z) {dto.GuestId} azonosítójú vendég nem található.");
            }

            var room = await FindRoomAsync(dto.RoomId);

            BookingRules.EnsureNotInPast(checkIn, Today);
            BookingRules.EnsureRoomCanHost(room, dto.NumberOfGuests);
            await EnsureRoomIsFreeAsync(room, checkIn, checkOut, null);

            var booking = new Booking
            {
                GuestId = dto.GuestId,
                RoomId = room.Id,
                CheckIn = checkIn,
                CheckOut = checkOut,
                NumberOfGuests = dto.NumberOfGuests,
                Status = BookingStatus.Pending,
                TotalPrice = BookingRules.CalculateTotalPrice(checkIn, checkOut, room.RoomType.PricePerNight),
                CreatedAt = Now
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(booking.Id);
        }

        public async Task UpdateAsync(int id, BookingUpdateDto dto)
        {
            var checkIn = dto.CheckIn.GetValueOrDefault();
            var checkOut = dto.CheckOut.GetValueOrDefault();

            var booking = await FindBookingAsync(id);
            BookingRules.EnsureCanBeModified(booking);

            var room = await FindRoomAsync(dto.RoomId);

            BookingRules.EnsureNotInPast(checkIn, Today);
            BookingRules.EnsureRoomCanHost(room, dto.NumberOfGuests);
            await EnsureRoomIsFreeAsync(room, checkIn, checkOut, booking.Id);

            booking.RoomId = room.Id;
            booking.CheckIn = checkIn;
            booking.CheckOut = checkOut;
            booking.NumberOfGuests = dto.NumberOfGuests;
            booking.TotalPrice = BookingRules.CalculateTotalPrice(checkIn, checkOut, room.RoomType.PricePerNight);

            await _context.SaveChangesAsync();
        }

        public async Task<BookingDto> ChangeStatusAsync(int id, BookingStatus target)
        {
            var booking = await FindBookingAsync(id);

            BookingRules.EnsureCanChangeStatus(booking, target, Today);
            booking.Status = target;

            await _context.SaveChangesAsync();

            return await GetByIdAsync(id);
        }

        public async Task<PagedResult<AvailableRoomDto>> GetAvailableRoomsAsync(AvailableRoomQuery query)
        {
            var checkIn = query.CheckIn.GetValueOrDefault();
            var checkOut = query.CheckOut.GetValueOrDefault();
            var guests = query.Guests;

            BookingRules.EnsureNotInPast(checkIn, Today);

            var nights = BookingRules.CalculateNights(checkIn, checkOut);
            var overlapping = BookingRules.OverlapsWith(checkIn, checkOut);

            var rooms = _context.Rooms
                .Where(room => room.IsActive && room.RoomType.Capacity >= guests)
                .Where(room => !room.Bookings.AsQueryable().Any(overlapping));

            var sorted = query.SortBy?.ToLowerInvariant() switch
            {
                "price" => query.Descending
                    ? rooms.OrderByDescending(room => room.RoomType.PricePerNight)
                    : rooms.OrderBy(room => room.RoomType.PricePerNight),
                "capacity" => query.Descending
                    ? rooms.OrderByDescending(room => room.RoomType.Capacity)
                    : rooms.OrderBy(room => room.RoomType.Capacity),
                _ => query.Descending
                    ? rooms.OrderByDescending(room => room.Number)
                    : rooms.OrderBy(room => room.Number)
            };

            return await sorted
                .Select(room => new AvailableRoomDto
                {
                    RoomId = room.Id,
                    Number = room.Number,
                    Floor = room.Floor,
                    RoomTypeName = room.RoomType.Name,
                    Capacity = room.RoomType.Capacity,
                    PricePerNight = room.RoomType.PricePerNight,
                    TotalPrice = room.RoomType.PricePerNight * nights
                })
                .ToPagedResultAsync(query.Page, query.PageSize);
        }

        private async Task<Booking> FindBookingAsync(int id)
        {
            return await _context.Bookings.FindAsync(id)
                ?? throw new NotFoundException($"A(z) {id} azonosítójú foglalás nem található.");
        }

        private async Task<Room> FindRoomAsync(int id)
        {
            return await _context.Rooms
                .Include(room => room.RoomType)
                .FirstOrDefaultAsync(room => room.Id == id)
                ?? throw new NotFoundException($"A(z) {id} azonosítójú szoba nem található.");
        }

        private async Task EnsureRoomIsFreeAsync(Room room, DateOnly checkIn, DateOnly checkOut, int? excludedBookingId)
        {
            var isTaken = await _context.Bookings
                .Where(booking => booking.RoomId == room.Id && booking.Id != excludedBookingId)
                .Where(BookingRules.OverlapsWith(checkIn, checkOut))
                .AnyAsync();

            if (isTaken)
            {
                throw new ConflictException($"A(z) {room.Number}. szoba a megadott időszakban már foglalt.");
            }
        }
    }
}
