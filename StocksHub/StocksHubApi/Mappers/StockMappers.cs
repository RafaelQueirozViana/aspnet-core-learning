using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StocksHubApi.Dtos.Stocks;
using StocksHubApi.Models;

namespace StocksHubApi.Mappers
{
    public static class StockMappers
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

        public static Stock ConvertDoModel(this CreateStockRequestDto stockRequest) 
        {
            return new Stock()
            {
                Symbol = stockRequest.Symbol,
                CompanyName = stockRequest.CompanyName,
                Purchase = stockRequest.Purchase,
                LastDividend = stockRequest.LastDividend,
                Industry = stockRequest.Industry,
                MarketCap = stockRequest.MarketCap,
            };
        }
    }
}