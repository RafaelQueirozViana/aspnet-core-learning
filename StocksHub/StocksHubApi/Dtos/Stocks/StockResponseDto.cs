namespace StocksHubApi.Dtos.Stocks
{
    public record StockResponseDto(int Id, string Symbol, string CompanyName, decimal Purchase, decimal LastDividend, string Industry, long MarketCap);
}