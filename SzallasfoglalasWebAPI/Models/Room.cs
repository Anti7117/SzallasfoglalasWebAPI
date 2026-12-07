using System.ComponentModel.DataAnnotations;

namespace SzallasfoglalasWebAPI.Models
{
    public class Room
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "A szoba számának megadása kötelező.")]
        [Range(1, int.MaxValue, ErrorMessage = "A szobaszámnak pozitív számnak kell lennie.")]
        public int Number { get; set; }

        [Required(ErrorMessage = "A szint megadása kötelező.")]
        public int Floor { get; set; }

        [Required(ErrorMessage = "A szoba típusának megadása kötelező.")]
        public int RoomTypeId { get; set; }

        [Required(ErrorMessage = "Meg kell adni, hogy a szoba foglalható-e.")]
        public bool IsActive { get; set; }

        public RoomType RoomType { get; set; } = null!;
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
