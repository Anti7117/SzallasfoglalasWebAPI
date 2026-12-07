using System.ComponentModel.DataAnnotations;

namespace SzallasfoglalasWebAPI.Models
{
    public class Booking
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "A vendég megadása kötelező.")]
        public int GuestId { get; set; }

        [Required(ErrorMessage = "A szoba megadása kötelező.")]
        public int RoomId { get; set; }

        [Required(ErrorMessage = "Az érkezés napja kötelező.")]
        public DateOnly CheckIn { get; set; }

        [Required(ErrorMessage = "A távozás napja kötelező.")]
        public DateOnly CheckOut { get; set; }

        [Required(ErrorMessage = "A vendégek száma kötelező.")]
        [Range(1, int.MaxValue, ErrorMessage = "A vendégek száma legalább 1.")]
        public int NumberOfGuests { get; set; }

        [Required(ErrorMessage = "A foglalás állapota kötelező.")]
        public BookingStatus Status { get; set; }

        [Required(ErrorMessage = "A teljes ár kötelező.")]
        [Range(0, int.MaxValue, ErrorMessage = "A teljes ár nem lehet negatív.")]
        public int TotalPrice { get; set; }

        [Required(ErrorMessage = "A foglalás rögzítésének ideje kötelező.")]
        public DateTime CreatedAt { get; set; }

        public Guest Guest { get; set; } = null!;
        public Room Room { get; set; } = null!;
        public Review? Review { get; set; }


    }
}
