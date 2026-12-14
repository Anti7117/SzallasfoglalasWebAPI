namespace SzallasfoglalasWebAPI.DTOs
{
    public class RoomDto
    {
        public int Id { get; set; }
        public int Number { get; set; }
        public int Floor { get; set; }
        public int RoomTypeId { get; set; }
        public string RoomTypeName { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public int PricePerNight { get; set; }
        public bool IsActive { get; set; }
        public int BookingCount { get; set; }
    }
}
