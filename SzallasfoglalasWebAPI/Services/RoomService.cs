using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SzallasfoglalasWebAPI.Common;
using SzallasfoglalasWebAPI.Data;
using SzallasfoglalasWebAPI.DTOs;
using SzallasfoglalasWebAPI.Exceptions;
using SzallasfoglalasWebAPI.Models;

namespace SzallasfoglalasWebAPI.Services
{
    public class RoomService : IRoomService
    {
        private static readonly Expression<Func<Room, RoomDto>> ToDto = room => new RoomDto
        {
            Id = room.Id,
            Number = room.Number,
            Floor = room.Floor,
            RoomTypeId = room.RoomTypeId,
            RoomTypeName = room.RoomType.Name,
            Capacity = room.RoomType.Capacity,
            PricePerNight = room.RoomType.PricePerNight,
            IsActive = room.IsActive,
            BookingCount = room.Bookings.Count
        };

        private readonly SzallasfoglalasDbContext _context;

        public RoomService(SzallasfoglalasDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<RoomDto>> GetAllAsync(RoomQuery query)
        {
            IQueryable<Room> rooms = _context.Rooms;

            if (query.RoomTypeId.HasValue)
            {
                var roomTypeId = query.RoomTypeId.Value;
                rooms = rooms.Where(room => room.RoomTypeId == roomTypeId);
            }

            if (query.Floor.HasValue)
            {
                var floor = query.Floor.Value;
                rooms = rooms.Where(room => room.Floor == floor);
            }

            if (query.IsActive.HasValue)
            {
                var isActive = query.IsActive.Value;
                rooms = rooms.Where(room => room.IsActive == isActive);
            }

            var sorted = query.SortBy?.ToLowerInvariant() switch
            {
                "floor" => query.Descending
                    ? rooms.OrderByDescending(room => room.Floor)
                    : rooms.OrderBy(room => room.Floor),
                "price" => query.Descending
                    ? rooms.OrderByDescending(room => room.RoomType.PricePerNight)
                    : rooms.OrderBy(room => room.RoomType.PricePerNight),
                _ => query.Descending
                    ? rooms.OrderByDescending(room => room.Number)
                    : rooms.OrderBy(room => room.Number)
            };

            return await sorted
                .ThenBy(room => room.Id)
                .Select(ToDto)
                .ToPagedResultAsync(query.Page, query.PageSize);
        }

        public async Task<RoomDto> GetByIdAsync(int id)
        {
            var room = await _context.Rooms
                .Where(room => room.Id == id)
                .Select(ToDto)
                .FirstOrDefaultAsync();

            return room ?? throw new NotFoundException($"A(z) {id} azonosítójú szoba nem található.");
        }

        public async Task<RoomDto> CreateAsync(RoomCreateDto dto)
        {
            await EnsureRoomTypeExistsAsync(dto.RoomTypeId);
            await EnsureNumberIsUniqueAsync(dto.Number, null);

            var room = new Room
            {
                Number = dto.Number,
                Floor = dto.Floor,
                RoomTypeId = dto.RoomTypeId,
                IsActive = dto.IsActive
            };

            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(room.Id);
        }

        public async Task UpdateAsync(int id, RoomUpdateDto dto)
        {
            var room = await FindAsync(id);
            await EnsureRoomTypeExistsAsync(dto.RoomTypeId);
            await EnsureNumberIsUniqueAsync(dto.Number, id);

            room.Number = dto.Number;
            room.Floor = dto.Floor;
            room.RoomTypeId = dto.RoomTypeId;
            room.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var room = await FindAsync(id);

            if (await _context.Bookings.AnyAsync(booking => booking.RoomId == id))
            {
                throw new ConflictException(
                    "A szoba nem törölhető, mert foglalások tartoznak hozzá. Ha már nem foglalható, állítsd inaktívra (isActive: false).");
            }

            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync();
        }

        private async Task<Room> FindAsync(int id)
        {
            return await _context.Rooms.FindAsync(id)
                ?? throw new NotFoundException($"A(z) {id} azonosítójú szoba nem található.");
        }

        private async Task EnsureRoomTypeExistsAsync(int roomTypeId)
        {
            if (!await _context.RoomTypes.AnyAsync(roomType => roomType.Id == roomTypeId))
            {
                throw new NotFoundException($"A(z) {roomTypeId} azonosítójú szobatípus nem található.");
            }
        }

        private async Task EnsureNumberIsUniqueAsync(int number, int? currentId)
        {
            var numberTaken = await _context.Rooms
                .AnyAsync(room => room.Number == number && room.Id != currentId);

            if (numberTaken)
            {
                throw new ConflictException($"Már létezik {number}. számú szoba.");
            }
        }
    }
}
