using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StocksHubApi.Data;
using StocksHubApi.Dtos;
using StocksHubApi.Dtos.Stocks;
using StocksHubApi.Mappers;

namespace StocksHubApi.Controller
{
    [ApiController]
    [Route("/api/[controller]")]
    public class StocksController : ControllerBase
    {
        private ApplicationDbContext _dbContext;
        public StocksController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> GetStocks()
        {
            var stocks = await _dbContext.Stocks.ToListAsync();
            var stockDto = stocks.Select(s => s.ConvertToDto());

            return Ok(stocks);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetStockById(int id)
        {
            var stock = await _dbContext.Stocks.FindAsync(id);
            return stock == null ? NotFound() : Ok(stock);
        }

        [HttpPost]
        public async Task<IActionResult> PostStock(CreateStockRequestDto stockRequest)
        {
            var stockToAdd = stockRequest.ToStockModel();
            await _dbContext.Stocks.AddAsync(stockToAdd);
            await _dbContext.SaveChangesAsync();
            return CreatedAtAction(nameof(GetStockById), new { id = stockToAdd.Id }, stockToAdd.ConvertToDto());
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStock(int id, UpdateStockRequestDto updateStock)
        {
            var stockModel = await _dbContext.Stocks.FindAsync(id);

            if (stockModel == null) return NotFound();

            stockModel.Symbol = updateStock.Symbol;
            stockModel.CompanyName = updateStock.CompanyName;
            stockModel.Purchase = updateStock.Purchase;
            stockModel.LastDividend = updateStock.LastDividend;
            stockModel.Industry = updateStock.Industry;
            stockModel.MarketCap = updateStock.MarketCap;

            await _dbContext.SaveChangesAsync();
            return Ok(stockModel.ConvertToDto());
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStock(int id)
        {
            var stock = _dbContext.Stocks.Find(id);

            if (stock == null) return NotFound();
            _dbContext.Stocks.Remove(stock);
            await _dbContext.SaveChangesAsync();

            return NoContent();


        }

    }
}