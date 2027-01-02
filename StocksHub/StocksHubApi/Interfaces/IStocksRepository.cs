using StocksHubApi.Dtos.Stocks;
using StocksHubApi.Models;

namespace StocksHubApi.Interfaces
{
    public interface IStocksRepository
    {
        Task<List<Stock>> GetAllAsync();
        Task<Stock?> GetByIdAsync(int id);
        Task<Stock> CreateAsync(Stock stockModel);
        Task<Stock?> UpdateAsync(int id, UpdateStockRequestDto updateStockDto);
        Task<Stock?> DeleteAsync(int id);
    }
}