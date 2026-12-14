using SzallasfoglalasWebAPI.Common;

namespace SzallasfoglalasWebAPI.DTOs
{
    public class RoomQuery : PageQuery
    {
        public int? RoomTypeId { get; set; }
        public int? Floor { get; set; }
        public bool? IsActive { get; set; }
    }
}
