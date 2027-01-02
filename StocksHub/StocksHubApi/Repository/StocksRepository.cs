using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using StocksHubApi.Data;
using StocksHubApi.Dtos.Stocks;
using StocksHubApi.Interfaces;
using StocksHubApi.Models;

namespace StocksHubApi.Repository
{
    public class StocksRepository : IStocksRepository
    {
        private readonly AppDbContext _dbContext;
        public StocksRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Stock>> GetAllAsync()
        {
           return await _dbContext.Stocks.ToListAsync();
        }

        public async Task<Stock?> GetByIdAsync(int id)
        {
         var stock = await _dbContext.Stocks.FindAsync(id);
         if(stock == null) return null;
         return stock;

        }
        public async Task<Stock> CreateAsync(Stock stockModel)
        {
            await _dbContext.Stocks.AddAsync(stockModel);
            await _dbContext.SaveChangesAsync();
            return stockModel;
        }

        public async Task<Stock?> UpdateAsync(int id, UpdateStockRequestDto updateStockDto)
        {
            var stock = await _dbContext.Stocks.FindAsync(id);
            if(stock == null) return null;

            stock.Symbol = updateStockDto.Symbol;
            stock.CompanyName = updateStockDto.CompanyName;
            stock.Purchase = updateStockDto.Purchase;
            stock.LastDividend = updateStockDto.LastDividend;
            stock.Industry = updateStockDto.Industry;
            stock.MarketCap = updateStockDto.MarketCap;

            await _dbContext.SaveChangesAsync();
            return stock;
        }

        
        public async Task<Stock?> DeleteAsync(int id)
        {
            var stock = await _dbContext.Stocks.FindAsync(id);
            if(stock == null) return null;
            _dbContext.Stocks.Remove(stock);
           await _dbContext.SaveChangesAsync();
            return stock;
        }
    }
}