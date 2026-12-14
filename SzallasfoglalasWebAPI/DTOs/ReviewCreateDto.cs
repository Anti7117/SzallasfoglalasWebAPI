using System.ComponentModel.DataAnnotations;

namespace SzallasfoglalasWebAPI.DTOs
{
    public class ReviewCreateDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Az értékelt foglalás azonosítójának megadása kötelező.")]
        public int BookingId { get; set; }

        [Range(1, 5, ErrorMessage = "A pontszámnak 1 és 5 között kell lennie.")]
        public int Rating { get; set; }

        [StringLength(1000, ErrorMessage = "A vélemény maximum 1000 karakter hosszú lehet.")]
        public string? Comment { get; set; }
    }
}
