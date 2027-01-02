
using StocksHubApi.Dtos.Stocks;
using StocksHubApi.Models;

namespace StocksHubApi.Interfaces
{
    public interface IStockRepository
    {
       Task<List<Stock>> GetAllAsync();
       Task<Stock?> GetByIdAsync(int id);
       Task<Stock> CreateSync(Stock stockModel);
       Task<Stock?> UpdateAsync(int id, UpdateStockRequestDto stockDto);
       Task<Stock?> DeleteAsync(int id);


       
    }
}