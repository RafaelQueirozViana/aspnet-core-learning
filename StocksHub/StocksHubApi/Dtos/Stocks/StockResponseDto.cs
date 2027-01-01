using StocksHubApi.Models;

namespace StocksHubApi.Dtos
{
    public record StockResponseDto(
        int Id,
        string Symbol,
        string CompanyName,
        decimal Purchase,
        decimal LastDividend,
        string Industry,
        long MarketCap
        //comment
      
    );
}