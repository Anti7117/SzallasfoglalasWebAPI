using SzallasfoglalasWebAPI.Common;

namespace SzallasfoglalasWebAPI.DTOs
{
    public class GuestQuery : PageQuery
    {
        public string? Search { get; set; }
    }
}
