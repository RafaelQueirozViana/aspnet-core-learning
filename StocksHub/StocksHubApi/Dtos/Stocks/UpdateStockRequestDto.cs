
using System.ComponentModel.DataAnnotations;

namespace StocksHubApi.Dtos.Stocks
{
    public record UpdateStockRequestDto
    {
        [Required]
        public string Symbol { get; set; } = string.Empty;
        [Required]
        public string CompanyName { get; set; } = string.Empty;
        [Range(0.01, 10000)]
        public decimal Purchase { get; set; }
        [Range(0.01, 10000)]
        public decimal LastDividend { get; set; }
        [Required]
        public string Industry { get; set; } = string.Empty;
        [Range(1, 3000000)]
        public long MarketCap { get; set; }
    }
}