namespace SzallasfoglalasWebAPI.DTOs
{
    public class RevenueReportDto
    {
        public DateOnly From { get; set; }
        public DateOnly To { get; set; }
        public int BookingCount { get; set; }
        public int TotalRevenue { get; set; }
        public List<MonthlyRevenueDto> Months { get; set; } = new List<MonthlyRevenueDto>();
    }
}
