using System.ComponentModel.DataAnnotations;

namespace SzallasfoglalasWebAPI.DTOs
{
    public class GuestCreateDto
    {
        [Required(ErrorMessage = "A név megadása kötelező.")]
        [StringLength(100, ErrorMessage = "A név maximum 100 karakter hosszú lehet.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Az e-mail cím megadása kötelező.")]
        [EmailAddress(ErrorMessage = "Az e-mail cím formátuma nem megfelelő.")]
        [StringLength(254, ErrorMessage = "Az e-mail cím maximum 254 karakter hosszú lehet.")]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "A telefonszám formátuma nem megfelelő.")]
        [StringLength(30, ErrorMessage = "A telefonszám maximum 30 karakter hosszú lehet.")]
        public string? Phone { get; set; }
    }
}
