using System.ComponentModel.DataAnnotations;
using SzallasfoglalasWebAPI.Common;
using SzallasfoglalasWebAPI.Models;

namespace SzallasfoglalasWebAPI.DTOs
{
    public class BookingQuery : PageQuery, IValidatableObject
    {
        public DateOnly? From { get; set; }
        public DateOnly? To { get; set; }
        public BookingStatus? Status { get; set; }
        public int? GuestId { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (From.HasValue && To.HasValue && To <= From)
            {
                yield return new ValidationResult(
                    "Az időszak végének a kezdeténél későbbinek kell lennie.",
                    new[] { nameof(To) });
            }
        }
    }
}
