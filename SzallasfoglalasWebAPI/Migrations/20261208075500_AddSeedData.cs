using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SzallasfoglalasWebAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Guests",
                columns: new[] { "Id", "Email", "Name", "Phone", "RegisteredAt" },
                values: new object[,]
                {
                    { 1, "kovacs.anna@example.com", "Kovács Anna", "+36 30 123 4567", new DateTime(2026, 8, 1, 10, 15, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "nagy.peter@example.com", "Nagy Péter", "+36 20 234 5678", new DateTime(2026, 8, 12, 14, 30, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "szabo.eszter@example.com", "Szabó Eszter", null, new DateTime(2026, 9, 3, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, "toth.gabor@example.com", "Tóth Gábor", "+36 70 345 6789", new DateTime(2026, 10, 20, 18, 45, 0, 0, DateTimeKind.Unspecified) },
                    { 5, "horvath.lilla@example.com", "Horváth Lilla", "+36 30 456 7890", new DateTime(2026, 11, 5, 11, 20, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "RoomTypes",
                columns: new[] { "Id", "Capacity", "Description", "Name", "PricePerNight" },
                values: new object[,]
                {
                    { 1, 1, "Kisebb szoba egy fő részére, zuhanyzós fürdővel.", "Egyágyas", 12000 },
                    { 2, 2, "Franciaágyas szoba két fő részére.", "Kétágyas", 18000 },
                    { 3, 4, "Két légterű szoba franciaággyal és két külön ággyal.", "Családi", 28000 },
                    { 4, 6, "Teakonyhás apartman nappalival, legfeljebb hat főre.", "Apartman", 42000 }
                });

            migrationBuilder.InsertData(
                table: "Rooms",
                columns: new[] { "Id", "Floor", "IsActive", "Number", "RoomTypeId" },
                values: new object[,]
                {
                    { 1, 1, true, 101, 1 },
                    { 2, 1, true, 102, 2 },
                    { 3, 1, true, 103, 2 },
                    { 4, 1, false, 104, 1 },
                    { 5, 2, true, 201, 3 },
                    { 6, 2, true, 202, 3 },
                    { 7, 2, true, 203, 4 },
                    { 8, 3, true, 301, 4 }
                });

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "Id", "CheckIn", "CheckOut", "CreatedAt", "GuestId", "NumberOfGuests", "RoomId", "Status", "TotalPrice" },
                values: new object[,]
                {
                    { 1, new DateOnly(2026, 9, 10), new DateOnly(2026, 9, 13), new DateTime(2026, 8, 20, 9, 30, 0, 0, DateTimeKind.Unspecified), 1, 2, 2, "CheckedOut", 54000 },
                    { 2, new DateOnly(2026, 10, 1), new DateOnly(2026, 10, 5), new DateTime(2026, 9, 1, 16, 0, 0, 0, DateTimeKind.Unspecified), 2, 4, 5, "CheckedOut", 112000 },
                    { 3, new DateOnly(2026, 10, 15), new DateOnly(2026, 10, 17), new DateTime(2026, 10, 1, 8, 45, 0, 0, DateTimeKind.Unspecified), 3, 1, 1, "CheckedOut", 24000 },
                    { 4, new DateOnly(2026, 11, 6), new DateOnly(2026, 11, 9), new DateTime(2026, 10, 10, 12, 10, 0, 0, DateTimeKind.Unspecified), 1, 5, 7, "CheckedOut", 126000 },
                    { 5, new DateOnly(2026, 11, 20), new DateOnly(2026, 11, 22), new DateTime(2026, 11, 1, 19, 25, 0, 0, DateTimeKind.Unspecified), 4, 2, 3, "Cancelled", 36000 },
                    { 6, new DateOnly(2026, 12, 5), new DateOnly(2026, 12, 12), new DateTime(2026, 11, 15, 10, 0, 0, 0, DateTimeKind.Unspecified), 5, 3, 6, "CheckedIn", 196000 },
                    { 7, new DateOnly(2027, 1, 8), new DateOnly(2027, 1, 11), new DateTime(2026, 11, 25, 13, 40, 0, 0, DateTimeKind.Unspecified), 2, 2, 2, "Confirmed", 54000 },
                    { 8, new DateOnly(2027, 2, 12), new DateOnly(2027, 2, 15), new DateTime(2026, 12, 1, 15, 5, 0, 0, DateTimeKind.Unspecified), 3, 6, 8, "Confirmed", 126000 },
                    { 9, new DateOnly(2027, 3, 5), new DateOnly(2027, 3, 8), new DateTime(2026, 12, 3, 20, 15, 0, 0, DateTimeKind.Unspecified), 4, 4, 5, "Pending", 84000 },
                    { 10, new DateOnly(2027, 4, 10), new DateOnly(2027, 4, 12), new DateTime(2026, 12, 5, 9, 50, 0, 0, DateTimeKind.Unspecified), 5, 1, 1, "Pending", 24000 }
                });

            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "BookingId", "Comment", "CreatedAt", "Rating" },
                values: new object[,]
                {
                    { 1, 1, "Tiszta szoba, kedves személyzet, bőséges reggeli.", new DateTime(2026, 9, 14, 10, 0, 0, 0, DateTimeKind.Unspecified), 5 },
                    { 2, 2, "A családi szoba tágas volt, csak a parkolás volt nehézkes.", new DateTime(2026, 10, 6, 17, 30, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 3, 3, "Megfelelő, de az utcára néző ablak miatt zajos volt.", new DateTime(2026, 10, 18, 8, 15, 0, 0, DateTimeKind.Unspecified), 3 },
                    { 4, 4, null, new DateTime(2026, 11, 10, 12, 0, 0, 0, DateTimeKind.Unspecified), 5 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "RoomTypes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "RoomTypes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "RoomTypes",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "RoomTypes",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
