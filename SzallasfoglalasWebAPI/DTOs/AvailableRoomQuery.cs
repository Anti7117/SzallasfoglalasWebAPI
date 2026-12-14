using System.ComponentModel.DataAnnotations;
using SzallasfoglalasWebAPI.Common;

namespace SzallasfoglalasWebAPI.DTOs
{
    public class AvailableRoomQuery : PageQuery, IValidatableObject
    {
        [Required(ErrorMessage = "Az érkezés napjának megadása kötelező.")]
        public DateOnly? CheckIn { get; set; }

        [Required(ErrorMessage = "A távozás napjának megadása kötelező.")]
        public DateOnly? CheckOut { get; set; }

        [Range(1, 10, ErrorMessage = "A vendégek száma 1 és 10 között lehet.")]
        public int Guests { get; set; } = 1;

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
