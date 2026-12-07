using System.ComponentModel.DataAnnotations;

namespace SzallasfoglalasWebAPI.Models
{
    public class Review
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Az értékelt foglalás megadása kötelező.")]
        public int BookingId { get; set; }

        [Required(ErrorMessage = "A pontszám megadása kötelező.")]
        [Range(1, 5, ErrorMessage = "A pontszámnak 1 és 5 között kell lennie.")]
        public int Rating { get; set; }

        [StringLength(1000, ErrorMessage = "A vélemény maximum 1000 karakter hosszú lehet.")]
        public string? Comment { get; set; }

        [Required(ErrorMessage = "Az értékelés ideje kötelező.")]
        public DateTime CreatedAt { get; set; }

        public Booking Booking { get; set; } = null!;
    }
}
