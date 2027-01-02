using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StocksHubApi.Data;
using StocksHubApi.Dtos;
using StocksHubApi.Dtos.Stocks;
using StocksHubApi.Interfaces;
using StocksHubApi.Mappers;

namespace StocksHubApi.Controller
{
    [ApiController]
    [Route("/api/[controller]")]
    public class StocksController : ControllerBase
    {
        private IStockRepository _stockRepository;

        public StocksController(IStockRepository stockRepository)
        {
            _stockRepository = stockRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetStocks()
        {
            var stocksList = await _stockRepository.GetAllAsync();
            return Ok(stocksList);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> GetStockById(int id)
        {
            var stock = await _stockRepository.GetByIdAsync(id);
            if(stock == null) return NotFound();
            return Ok(stock.ConvertToDto());
            
        }

        [HttpPost]
        public async Task<IActionResult> PostStock(CreateStockRequestDto stockRequest)
        {
            var stockModel = stockRequest.ToStockModel();
            var createdStock = await _stockRepository.CreateSync(stockModel);
            return CreatedAtAction(nameof(GetStockById), new {id = createdStock.Id}, createdStock.ConvertToDto());
        }
        
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStock(int id, UpdateStockRequestDto updateStock)
        {
            var stock = await _stockRepository.UpdateAsync(id, updateStock);
            if(stock == null) return NotFound();
            return Ok(stock.ConvertToDto());
        
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStock(int id)
        {
            var stock = await _stockRepository.DeleteAsync(id);
            if(stock == null) return NotFound();

            return NoContent();
       



        }

    }
}