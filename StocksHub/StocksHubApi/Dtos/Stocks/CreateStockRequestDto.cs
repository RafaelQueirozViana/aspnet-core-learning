using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace StocksHubApi.Dtos.Stocks
{
    public record CreateStockRequestDto
    {
        [Required]
        public string Symbol { get; set; } = string.Empty;
        [Required]
        public string CompanyName { get; set; } = string.Empty;
        [Range(0.01, 2000)]
        public decimal Purchase { get; set; }
        [Range(0.01, 2000)]
        public decimal LastDividend { get; set; }
        [Required]
        public string Industry { get; set; } = string.Empty;
        [Required]
        public long MarketCap { get; set; }
    }
}