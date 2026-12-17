using Microsoft.EntityFrameworkCore;
using SzallasfoglalasWebAPI.Models;

namespace SzallasfoglalasWebAPI.Data
{
    public class SzallasfoglalasDbContext : DbContext
    {
        public SzallasfoglalasDbContext(DbContextOptions<SzallasfoglalasDbContext> options) : base(options)
        {
        }

        public DbSet<RoomType> RoomTypes { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Guest> Guests { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Review> Reviews { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RoomType>(entity =>
            {
                entity.ToTable(table =>
                {
                    table.HasCheckConstraint("CK_RoomTypes_Capacity", "Capacity BETWEEN 1 AND 10");
                    table.HasCheckConstraint("CK_RoomTypes_PricePerNight", "PricePerNight > 0");
                });
                entity.HasIndex(roomType => roomType.Name).IsUnique();
            });

            modelBuilder.Entity<Room>(entity =>
            {
                entity.ToTable(table =>
                {
                    table.HasCheckConstraint("CK_Rooms_Number", "Number > 0");
                });
                entity.HasIndex(room => room.Number).IsUnique();
                entity.HasOne(room => room.RoomType)
                    .WithMany(roomType => roomType.Rooms)
                    .HasForeignKey(room => room.RoomTypeId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Guest>(entity =>
            {
                entity.Property(guest => guest.Email).UseCollation("NOCASE");
                entity.HasIndex(guest => guest.Email).IsUnique();
            });

            var allowedStatuses = string.Join(", ", Enum.GetNames<BookingStatus>().Select(name => $"'{name}'"));

            modelBuilder.Entity<Booking>(entity =>
            {
                entity.ToTable(table =>
                {
                    table.HasCheckConstraint("CK_Bookings_Dates", "CheckOut > CheckIn");
                    table.HasCheckConstraint("CK_Bookings_NumberOfGuests", "NumberOfGuests >= 1");
                    table.HasCheckConstraint("CK_Bookings_TotalPrice", "TotalPrice >= 0");
                    table.HasCheckConstraint("CK_Bookings_Status", $"Status IN ({allowedStatuses})");
                });
                entity.Property(booking => booking.Status)
                    .HasConversion<string>()
                    .HasMaxLength(20);
                entity.HasOne(booking => booking.Guest)
                    .WithMany(guest => guest.Bookings)
                    .HasForeignKey(booking => booking.GuestId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(booking => booking.Room)
                    .WithMany(room => room.Bookings)
                    .HasForeignKey(booking => booking.RoomId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasIndex(booking => new { booking.RoomId, booking.CheckIn, booking.CheckOut });
            });

            modelBuilder.Entity<Review>(entity =>
            {
                entity.ToTable(table =>
                {
                    table.HasCheckConstraint("CK_Reviews_Rating", "Rating BETWEEN 1 AND 5");
                });
                entity.HasOne(review => review.Booking)
                    .WithOne(booking => booking.Review)
                    .HasForeignKey<Review>(review => review.BookingId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasIndex(review => review.BookingId).IsUnique();
            });

            modelBuilder.HasDbFunction(typeof(SqliteFunctions).GetMethod(nameof(SqliteFunctions.JulianDay))!)
                .HasName("julianday")
                .IsBuiltIn();


            SeedData.Seed(modelBuilder);
        }
    }
}
