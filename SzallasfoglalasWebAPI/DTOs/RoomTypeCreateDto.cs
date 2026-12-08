using System.ComponentModel.DataAnnotations;

namespace SzallasfoglalasWebAPI.DTOs
{
    public class RoomTypeCreateDto
    {
        [Required(ErrorMessage = "A név megadása kötelező.")]
        [StringLength(50, ErrorMessage = "A név maximum 50 karakter hosszú lehet.")]
        public string Name { get; set; } = string.Empty;

        [Range(1, 10, ErrorMessage = "A kapacitásnak 1 és 10 között kell lennie.")]
        public int Capacity { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Az árnak pozitív számnak kell lennie.")]
        public int PricePerNight { get; set; }

        [StringLength(500, ErrorMessage = "A leírás maximum 500 karakter hosszú lehet.")]
        public string? Description { get; set; }
    }
}
