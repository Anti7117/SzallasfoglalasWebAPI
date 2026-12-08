using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SzallasfoglalasWebAPI.Common;
using SzallasfoglalasWebAPI.Data;
using SzallasfoglalasWebAPI.DTOs;
using SzallasfoglalasWebAPI.Exceptions;
using SzallasfoglalasWebAPI.Models;

namespace SzallasfoglalasWebAPI.Services
{
    public class RoomTypeService : IRoomTypeService
    {
        private static readonly Expression<Func<RoomType, RoomTypeDto>> ToDto = roomType => new RoomTypeDto
        {
            Id = roomType.Id,
            Name = roomType.Name,
            Capacity = roomType.Capacity,
            PricePerNight = roomType.PricePerNight,
            Description = roomType.Description,
            RoomCount = roomType.Rooms.Count
        };

        private readonly SzallasfoglalasDbContext _context;

        public RoomTypeService(SzallasfoglalasDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<RoomTypeDto>> GetAllAsync(PageQuery query)
        {
            IQueryable<RoomType> roomTypes = _context.RoomTypes;

            roomTypes = query.SortBy?.ToLowerInvariant() switch
            {
                "capacity" => query.Descending
                    ? roomTypes.OrderByDescending(roomType => roomType.Capacity)
                    : roomTypes.OrderBy(roomType => roomType.Capacity),
                "price" => query.Descending
                    ? roomTypes.OrderByDescending(roomType => roomType.PricePerNight)
                    : roomTypes.OrderBy(roomType => roomType.PricePerNight),
                _ => query.Descending
                    ? roomTypes.OrderByDescending(roomType => roomType.Name)
                    : roomTypes.OrderBy(roomType => roomType.Name)
            };

            return await roomTypes
                .Select(ToDto)
                .ToPagedResultAsync(query.Page, query.PageSize);
        }

        public async Task<RoomTypeDto> GetByIdAsync(int id)
        {
            var roomType = await _context.RoomTypes
                .Where(roomType => roomType.Id == id)
                .Select(ToDto)
                .FirstOrDefaultAsync();

            return roomType ?? throw new NotFoundException($"A(z) {id} azonosítójú szobatípus nem található.");
        }

        public async Task<RoomTypeDto> CreateAsync(RoomTypeCreateDto dto)
        {
            await EnsureNameIsUniqueAsync(dto.Name, null);

            var roomType = new RoomType
            {
                Name = dto.Name,
                Capacity = dto.Capacity,
                PricePerNight = dto.PricePerNight,
                Description = dto.Description
            };

            _context.RoomTypes.Add(roomType);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(roomType.Id);
        }

        public async Task UpdateAsync(int id, RoomTypeUpdateDto dto)
        {
            var roomType = await FindAsync(id);
            await EnsureNameIsUniqueAsync(dto.Name, id);

            roomType.Name = dto.Name;
            roomType.Capacity = dto.Capacity;
            roomType.PricePerNight = dto.PricePerNight;
            roomType.Description = dto.Description;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var roomType = await FindAsync(id);

            if (await _context.Rooms.AnyAsync(room => room.RoomTypeId == id))
            {
                throw new ConflictException("A szobatípus nem törölhető, mert szobák tartoznak hozzá.");
            }

            _context.RoomTypes.Remove(roomType);
            await _context.SaveChangesAsync();
        }

        private async Task<RoomType> FindAsync(int id)
        {
            return await _context.RoomTypes.FindAsync(id)
                ?? throw new NotFoundException($"A(z) {id} azonosítójú szobatípus nem található.");
        }

        private async Task EnsureNameIsUniqueAsync(string name, int? currentId)
        {
            var nameTaken = await _context.RoomTypes
                .AnyAsync(roomType => roomType.Name == name && roomType.Id != currentId);

            if (nameTaken)
            {
                throw new ConflictException($"Már létezik \"{name}\" nevű szobatípus.");
            }
        }
    }
}
