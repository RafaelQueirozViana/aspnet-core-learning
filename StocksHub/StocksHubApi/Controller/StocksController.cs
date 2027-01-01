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
        public IActionResult GetStocks()
        {
            var stocks = _dbContext.Stocks.ToList().Select(s => s.ConvertToDto());
      
            return Ok(stocks);
        }

        [HttpGet("{id}")]
        public IActionResult GetStockById(int id)
        {
            var stock = _dbContext.Stocks.Find(id);
            return stock == null ? NotFound() : Ok(stock);
        }

        [HttpPost]
        public IActionResult PostStock(CreateStockRequestDto stockRequest)
        {
            var stockToAdd = stockRequest.ToStockModel();
            _dbContext.Stocks.Add(stockToAdd);
            _dbContext.SaveChanges();
            return CreatedAtAction(nameof(GetStockById), new {id = stockToAdd.Id}, stockToAdd.ConvertToDto());
        }

        [HttpPut("{id}")]
        public IActionResult UpdateStock(int id, UpdateStockRequestDto updateStock)
        {
            var stockModel = _dbContext.Stocks.Find(id);

            if(stockModel == null) return NotFound();

            stockModel.Symbol = updateStock.Symbol;
            stockModel.CompanyName = updateStock.CompanyName;
            stockModel.Purchase = updateStock.Purchase;
            stockModel.LastDividend = updateStock.LastDividend;
            stockModel.Industry = updateStock.Industry;
            stockModel.MarketCap = updateStock.MarketCap;

            _dbContext.SaveChanges();
            return Ok(stockModel.ConvertToDto());
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteStock(int id)
        {
            var stock = _dbContext.Stocks.Find(id);

            if(stock == null) return NotFound();
            _dbContext.Stocks.Remove(stock);
            _dbContext.SaveChanges();

            return NoContent();


        }
        
    }
}