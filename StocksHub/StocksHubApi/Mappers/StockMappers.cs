
using StocksHubApi.Dtos;
using StocksHubApi.Dtos.Stocks;
using StocksHubApi.Models;

namespace StocksHubApi.Mappers
{
    public static class StockToDtoMapper
    {
        public static StockResponseDto ConvertToDto(this Stock stockModel)
        {
            return new StockResponseDto(
                stockModel.Id,
                stockModel.Symbol,
                stockModel.CompanyName,
                stockModel.Purchase,
                stockModel.LastDividend,
                stockModel.Industry,
                stockModel.MarketCap
            );
        }

        public static Stock ToStockModel(this CreateStockRequestDto stockDto)
        {
            return new Stock()
            {
                Symbol = stockDto.Symbol,
                CompanyName = stockDto.CompanyName,
                Purchase = stockDto.Purchase,
                LastDividend = stockDto.LastDividend,
                Industry = stockDto.Industry,
                MarketCap = stockDto.MarketCap
            };
        }
    }
}