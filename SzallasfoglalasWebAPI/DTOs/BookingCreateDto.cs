using System.ComponentModel.DataAnnotations;

namespace SzallasfoglalasWebAPI.DTOs
{
    public class BookingCreateDto : BookingUpdateDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "A vendég azonosítójának megadása kötelező.")]
        public int GuestId { get; set; }
    }
}
