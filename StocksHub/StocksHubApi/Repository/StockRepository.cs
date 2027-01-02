using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using StocksHubApi.Data;
using StocksHubApi.Dtos.Stocks;
using StocksHubApi.Interfaces;
using StocksHubApi.Mappers;
using StocksHubApi.Models;

namespace StocksHubApi.Repository
{
    public class StockRepository : IStockRepository
    {
        private readonly ApplicationDbContext _dbContext;
        public StockRepository(ApplicationDbContext dbContext)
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

        public async Task<Stock?> UpdateAsync(int id, UpdateStockRequestDto updateStock)
        {
            var stock = await _dbContext.Stocks.FindAsync(id);
            if(stock == null) return null;

            stock.Symbol = updateStock.Symbol;
            stock.CompanyName = updateStock.CompanyName;
            stock.Purchase = updateStock.Purchase;
            stock.LastDividend = updateStock.LastDividend;
            stock.Industry = updateStock.Industry;
            stock.MarketCap = updateStock.MarketCap;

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