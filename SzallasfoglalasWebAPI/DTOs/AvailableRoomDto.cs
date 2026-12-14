namespace SzallasfoglalasWebAPI.DTOs
{
    public class AvailableRoomDto
    {
        public int RoomId { get; set; }
        public int Number { get; set; }
        public int Floor { get; set; }
        public string RoomTypeName { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public int PricePerNight { get; set; }
        public int TotalPrice { get; set; }
    }
}
