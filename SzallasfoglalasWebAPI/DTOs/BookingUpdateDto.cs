using System.ComponentModel.DataAnnotations;

namespace SzallasfoglalasWebAPI.DTOs
{
    public class BookingUpdateDto : IValidatableObject
    {
        [Range(1, int.MaxValue, ErrorMessage = "A szoba azonosítójának megadása kötelező.")]
        public int RoomId { get; set; }

        [Required(ErrorMessage = "Az érkezés napjának megadása kötelező.")]
        public DateOnly? CheckIn { get; set; }

        [Required(ErrorMessage = "A távozás napjának megadása kötelező.")]
        public DateOnly? CheckOut { get; set; }

        [Range(1, 10, ErrorMessage = "A vendégek száma 1 és 10 között lehet.")]
        public int NumberOfGuests { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (CheckIn.HasValue && CheckOut.HasValue && CheckOut <= CheckIn)
            {
                yield return new ValidationResult(
                    "A távozás napjának az érkezés napjánál későbbinek kell lennie.",
                    new[] { nameof(CheckOut) });
            }
        }
    }
}
