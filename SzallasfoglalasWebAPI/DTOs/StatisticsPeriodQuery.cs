using System.ComponentModel.DataAnnotations;

namespace SzallasfoglalasWebAPI.DTOs
{
    public class StatisticsPeriodQuery : IValidatableObject
    {
        [Required(ErrorMessage = "Az időszak kezdetének megadása kötelező.")]
        public DateOnly? From { get; set; }

        [Required(ErrorMessage = "Az időszak végének megadása kötelező.")]
        public DateOnly? To { get; set; }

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
