namespace SzallasfoglalasWebAPI.DTOs
{
    public class RoomTypeOccupancyDto
    {
        public int RoomTypeId { get; set; }
        public string RoomTypeName { get; set; } = string.Empty;
        public int ActiveRoomCount { get; set; }
        public int BookingCount { get; set; }
        public int BookedNights { get; set; }
        public int AvailableNights { get; set; }
        public double OccupancyPercent { get; set; }
    }
}
