using System.ComponentModel.DataAnnotations;

namespace SzallasfoglalasWebAPI.DTOs
{
    public class TopGuestsQuery
    {
        [Range(1, 50, ErrorMessage = "A listázott vendégek száma 1 és 50 között lehet.")]
        public int Top { get; set; } = 5;
    }
}
