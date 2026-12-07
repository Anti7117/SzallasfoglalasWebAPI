using System.ComponentModel.DataAnnotations;

namespace SzallasfoglalasWebAPI.Models
{
    public class RoomType
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "A név megadása kötelező.")]
        [StringLength(50, ErrorMessage = "A név maximum 50 karakter hosszú lehet.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "A kapacitás megadása kötelező.")]
        [Range(1, 10, ErrorMessage = "A kapacitásnak 1 és 10 között kell lennie.")]
        public int Capacity { get; set; }

        [Required(ErrorMessage = "Az ár megadása kötelező.")]
        [Range(1, int.MaxValue, ErrorMessage = "Az árnak pozitív számnak kell lennie.")]
        public int PricePerNight { get; set; }

        [StringLength(500, ErrorMessage = "A leírás maximum 500 karakter hosszú lehet.")]
        public string? Description { get; set; }

        public ICollection<Room> Rooms { get; set; } = new List<Room>();
    }
}
