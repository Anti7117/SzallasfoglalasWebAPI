using System.ComponentModel.DataAnnotations;

namespace SzallasfoglalasWebAPI.Common
{
    public class PageQuery
    {
        [Range(1, int.MaxValue, ErrorMessage = "Az oldalszámnak legalább 1-nek kell lennie.")]
        public int Page { get; set; } = 1;

        [Range(1, 100, ErrorMessage = "Az oldalméretnek 1 és 100 között kell lennie.")]
        public int PageSize { get; set; } = 10;

        public string? SortBy { get; set; }

        public bool Descending { get; set; }
    }
}
