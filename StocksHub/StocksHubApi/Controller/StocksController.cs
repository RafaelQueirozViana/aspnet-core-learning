using Microsoft.AspNetCore.Mvc;
using StocksHubApi.Dtos.Stocks;
using StocksHubApi.Interfaces;
using StocksHubApi.Mappers;

namespace StocksHubApi.Controller
{
    [ApiController]
    [Route("/api/[controller]")]
    public class StocksController : ControllerBase
    {
        private readonly IStockRepository _stockRepository;

        public StocksController(IStockRepository stockRepository)
        {
            _stockRepository = stockRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetStocks()
        {
            var stocksList = await _stockRepository.GetAllAsync();
            var stocksListDto = stocksList.Select(s => s.ConvertToDto());
            return Ok(stocksListDto);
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
            var createdStock = await _stockRepository.CreateAsync(stockModel);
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