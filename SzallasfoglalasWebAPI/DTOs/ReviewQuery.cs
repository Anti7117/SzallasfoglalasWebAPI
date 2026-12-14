using System.ComponentModel.DataAnnotations;
using SzallasfoglalasWebAPI.Common;

namespace SzallasfoglalasWebAPI.DTOs
{
    public class ReviewQuery : PageQuery
    {
        public int? RoomId { get; set; }

        [Range(1, 5, ErrorMessage = "A minimális pontszám 1 és 5 között lehet.")]
        public int? MinRating { get; set; }
    }
}
