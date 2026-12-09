using System.ComponentModel.DataAnnotations;

namespace SzallasfoglalasWebAPI.DTOs
{
    public class RoomCreateDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "A szobaszámnak pozitív számnak kell lennie.")]
        public int Number { get; set; }

        [Range(0, 50, ErrorMessage = "Az emeletnek 0 és 50 között kell lennie.")]
        public int Floor { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "A szobatípus azonosítójának megadása kötelező.")]
        public int RoomTypeId { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
