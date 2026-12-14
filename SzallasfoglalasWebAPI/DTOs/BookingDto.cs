using SzallasfoglalasWebAPI.Models;

namespace SzallasfoglalasWebAPI.DTOs
{
    public class BookingDto
    {
        public int Id { get; set; }
        public int GuestId { get; set; }
        public string GuestName { get; set; } = string.Empty;
        public int RoomId { get; set; }
        public int RoomNumber { get; set; }
        public string RoomTypeName { get; set; } = string.Empty;
        public DateOnly CheckIn { get; set; }
        public DateOnly CheckOut { get; set; }
        public int Nights => CheckOut.DayNumber - CheckIn.DayNumber;
        public int NumberOfGuests { get; set; }
        public BookingStatus Status { get; set; }
        public int TotalPrice { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool HasReview { get; set; }
    }
}
