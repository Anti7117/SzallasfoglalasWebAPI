using Microsoft.EntityFrameworkCore;
using SzallasfoglalasWebAPI.Models;

namespace SzallasfoglalasWebAPI.Data
{
    public static class SeedData
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RoomType>().HasData(
                new RoomType { Id = 1, Name = "Egyágyas", Capacity = 1, PricePerNight = 12000, Description = "Kisebb szoba egy fő részére, zuhanyzós fürdővel." },
                new RoomType { Id = 2, Name = "Kétágyas", Capacity = 2, PricePerNight = 18000, Description = "Franciaágyas szoba két fő részére." },
                new RoomType { Id = 3, Name = "Családi", Capacity = 4, PricePerNight = 28000, Description = "Két légterű szoba franciaággyal és két külön ággyal." },
                new RoomType { Id = 4, Name = "Apartman", Capacity = 6, PricePerNight = 42000, Description = "Teakonyhás apartman nappalival, legfeljebb hat főre." }
            );

            modelBuilder.Entity<Room>().HasData(
                new Room { Id = 1, Number = 101, Floor = 1, RoomTypeId = 1, IsActive = true },
                new Room { Id = 2, Number = 102, Floor = 1, RoomTypeId = 2, IsActive = true },
                new Room { Id = 3, Number = 103, Floor = 1, RoomTypeId = 2, IsActive = true },
                new Room { Id = 4, Number = 104, Floor = 1, RoomTypeId = 1, IsActive = false },
                new Room { Id = 5, Number = 201, Floor = 2, RoomTypeId = 3, IsActive = true },
                new Room { Id = 6, Number = 202, Floor = 2, RoomTypeId = 3, IsActive = true },
                new Room { Id = 7, Number = 203, Floor = 2, RoomTypeId = 4, IsActive = true },
                new Room { Id = 8, Number = 301, Floor = 3, RoomTypeId = 4, IsActive = true }
            );

            modelBuilder.Entity<Guest>().HasData(
                new Guest { Id = 1, Name = "Kovács Anna", Email = "kovacs.anna@example.com", Phone = "+36 30 123 4567", RegisteredAt = new DateTime(2026, 8, 1, 10, 15, 0) },
                new Guest { Id = 2, Name = "Nagy Péter", Email = "nagy.peter@example.com", Phone = "+36 20 234 5678", RegisteredAt = new DateTime(2026, 8, 12, 14, 30, 0) },
                new Guest { Id = 3, Name = "Szabó Eszter", Email = "szabo.eszter@example.com", Phone = null, RegisteredAt = new DateTime(2026, 9, 3, 9, 0, 0) },
                new Guest { Id = 4, Name = "Tóth Gábor", Email = "toth.gabor@example.com", Phone = "+36 70 345 6789", RegisteredAt = new DateTime(2026, 10, 20, 18, 45, 0) },
                new Guest { Id = 5, Name = "Horváth Lilla", Email = "horvath.lilla@example.com", Phone = "+36 30 456 7890", RegisteredAt = new DateTime(2026, 11, 5, 11, 20, 0) }
            );

            modelBuilder.Entity<Booking>().HasData(
                new Booking { Id = 1, GuestId = 1, RoomId = 2, CheckIn = new DateOnly(2026, 9, 10), CheckOut = new DateOnly(2026, 9, 13), NumberOfGuests = 2, Status = BookingStatus.CheckedOut, TotalPrice = 54000, CreatedAt = new DateTime(2026, 8, 20, 9, 30, 0) },
                new Booking { Id = 2, GuestId = 2, RoomId = 5, CheckIn = new DateOnly(2026, 10, 1), CheckOut = new DateOnly(2026, 10, 5), NumberOfGuests = 4, Status = BookingStatus.CheckedOut, TotalPrice = 112000, CreatedAt = new DateTime(2026, 9, 1, 16, 0, 0) },
                new Booking { Id = 3, GuestId = 3, RoomId = 1, CheckIn = new DateOnly(2026, 10, 15), CheckOut = new DateOnly(2026, 10, 17), NumberOfGuests = 1, Status = BookingStatus.CheckedOut, TotalPrice = 24000, CreatedAt = new DateTime(2026, 10, 1, 8, 45, 0) },
                new Booking { Id = 4, GuestId = 1, RoomId = 7, CheckIn = new DateOnly(2026, 11, 6), CheckOut = new DateOnly(2026, 11, 9), NumberOfGuests = 5, Status = BookingStatus.CheckedOut, TotalPrice = 126000, CreatedAt = new DateTime(2026, 10, 10, 12, 10, 0) },
                new Booking { Id = 5, GuestId = 4, RoomId = 3, CheckIn = new DateOnly(2026, 11, 20), CheckOut = new DateOnly(2026, 11, 22), NumberOfGuests = 2, Status = BookingStatus.Cancelled, TotalPrice = 36000, CreatedAt = new DateTime(2026, 11, 1, 19, 25, 0) },
                new Booking { Id = 6, GuestId = 5, RoomId = 6, CheckIn = new DateOnly(2026, 12, 5), CheckOut = new DateOnly(2026, 12, 12), NumberOfGuests = 3, Status = BookingStatus.CheckedIn, TotalPrice = 196000, CreatedAt = new DateTime(2026, 11, 15, 10, 0, 0) },
                new Booking { Id = 7, GuestId = 2, RoomId = 2, CheckIn = new DateOnly(2027, 1, 8), CheckOut = new DateOnly(2027, 1, 11), NumberOfGuests = 2, Status = BookingStatus.Confirmed, TotalPrice = 54000, CreatedAt = new DateTime(2026, 11, 25, 13, 40, 0) },
                new Booking { Id = 8, GuestId = 3, RoomId = 8, CheckIn = new DateOnly(2027, 2, 12), CheckOut = new DateOnly(2027, 2, 15), NumberOfGuests = 6, Status = BookingStatus.Confirmed, TotalPrice = 126000, CreatedAt = new DateTime(2026, 12, 1, 15, 5, 0) },
                new Booking { Id = 9, GuestId = 4, RoomId = 5, CheckIn = new DateOnly(2027, 3, 5), CheckOut = new DateOnly(2027, 3, 8), NumberOfGuests = 4, Status = BookingStatus.Pending, TotalPrice = 84000, CreatedAt = new DateTime(2026, 12, 3, 20, 15, 0) },
                new Booking { Id = 10, GuestId = 5, RoomId = 1, CheckIn = new DateOnly(2027, 4, 10), CheckOut = new DateOnly(2027, 4, 12), NumberOfGuests = 1, Status = BookingStatus.Pending, TotalPrice = 24000, CreatedAt = new DateTime(2026, 12, 5, 9, 50, 0) }
            );

            modelBuilder.Entity<Review>().HasData(
                new Review { Id = 1, BookingId = 1, Rating = 5, Comment = "Tiszta szoba, kedves személyzet, bőséges reggeli.", CreatedAt = new DateTime(2026, 9, 14, 10, 0, 0) },
                new Review { Id = 2, BookingId = 2, Rating = 4, Comment = "A családi szoba tágas volt, csak a parkolás volt nehézkes.", CreatedAt = new DateTime(2026, 10, 6, 17, 30, 0) },
                new Review { Id = 3, BookingId = 3, Rating = 3, Comment = "Megfelelő, de az utcára néző ablak miatt zajos volt.", CreatedAt = new DateTime(2026, 10, 18, 8, 15, 0) },
                new Review { Id = 4, BookingId = 4, Rating = 5, Comment = null, CreatedAt = new DateTime(2026, 11, 10, 12, 0, 0) }
            );
        }
    }
}
