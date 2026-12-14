using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SzallasfoglalasWebAPI.Common;
using SzallasfoglalasWebAPI.Data;
using SzallasfoglalasWebAPI.DTOs;
using SzallasfoglalasWebAPI.Exceptions;
using SzallasfoglalasWebAPI.Models;

namespace SzallasfoglalasWebAPI.Services
{
    public class GuestService : IGuestService
    {
        private static readonly Expression<Func<Guest, GuestDto>> ToDto = guest => new GuestDto
        {
            Id = guest.Id,
            Name = guest.Name,
            Email = guest.Email,
            Phone = guest.Phone,
            RegisteredAt = guest.RegisteredAt,
            BookingCount = guest.Bookings.Count
        };

        private readonly SzallasfoglalasDbContext _context;
        private readonly TimeProvider _timeProvider;

        public GuestService(SzallasfoglalasDbContext context, TimeProvider timeProvider)
        {
            _context = context;
            _timeProvider = timeProvider;
        }

        public async Task<PagedResult<GuestDto>> GetAllAsync(GuestQuery query)
        {
            IQueryable<Guest> guests = _context.Guests;

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var pattern = $"%{query.Search.Trim()}%";
                guests = guests.Where(guest =>
                    EF.Functions.Like(guest.Name, pattern) || EF.Functions.Like(guest.Email, pattern));
            }

            var sorted = query.SortBy?.ToLowerInvariant() switch
            {
                "email" => query.Descending
                    ? guests.OrderByDescending(guest => guest.Email)
                    : guests.OrderBy(guest => guest.Email),
                "registeredat" => query.Descending
                    ? guests.OrderByDescending(guest => guest.RegisteredAt)
                    : guests.OrderBy(guest => guest.RegisteredAt),
                _ => query.Descending
                    ? guests.OrderByDescending(guest => guest.Name)
                    : guests.OrderBy(guest => guest.Name)
            };

            return await sorted
                .ThenBy(guest => guest.Id)
                .Select(ToDto)
                .ToPagedResultAsync(query.Page, query.PageSize);
        }

        public async Task<GuestDto> GetByIdAsync(int id)
        {
            var guest = await _context.Guests
                .Where(guest => guest.Id == id)
                .Select(ToDto)
                .FirstOrDefaultAsync();

            return guest ?? throw new NotFoundException($"A(z) {id} azonosítójú vendég nem található.");
        }

        public async Task<GuestDto> CreateAsync(GuestCreateDto dto)
        {
            await EnsureEmailIsUniqueAsync(dto.Email, null);

            var guest = new Guest
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                RegisteredAt = _timeProvider.GetLocalNow().DateTime
            };

            _context.Guests.Add(guest);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(guest.Id);
        }

        public async Task UpdateAsync(int id, GuestUpdateDto dto)
        {
            var guest = await FindAsync(id);
            await EnsureEmailIsUniqueAsync(dto.Email, id);

            guest.Name = dto.Name;
            guest.Email = dto.Email;
            guest.Phone = dto.Phone;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var guest = await FindAsync(id);

            if (await _context.Bookings.AnyAsync(booking => booking.GuestId == id))
            {
                throw new ConflictException("A vendég nem törölhető, mert foglalások tartoznak hozzá.");
            }

            _context.Guests.Remove(guest);
            await _context.SaveChangesAsync();
        }

        private async Task<Guest> FindAsync(int id)
        {
            return await _context.Guests.FindAsync(id)
                ?? throw new NotFoundException($"A(z) {id} azonosítójú vendég nem található.");
        }

        private async Task EnsureEmailIsUniqueAsync(string email, int? currentId)
        {
            var emailTaken = await _context.Guests
                .AnyAsync(guest => guest.Email == email && guest.Id != currentId);

            if (emailTaken)
            {
                throw new ConflictException($"A(z) {email} e-mail címmel már regisztrált vendég.");
            }
        }
    }
}
