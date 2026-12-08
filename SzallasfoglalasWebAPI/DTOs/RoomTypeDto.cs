namespace SzallasfoglalasWebAPI.DTOs
{
    public class RoomTypeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public int PricePerNight { get; set; }
        public string? Description { get; set; }
        public int RoomCount { get; set; }
    }
}
