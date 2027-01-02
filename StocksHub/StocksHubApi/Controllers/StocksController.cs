
using Microsoft.AspNetCore.Mvc;
using StocksHubApi.Dtos.Stocks;
using StocksHubApi.Interfaces;
using StocksHubApi.Mappers;

namespace StocksHubApi.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class StocksController : ControllerBase
    {
        private readonly IStocksRepository _stocksRepository;
        public StocksController(IStocksRepository stocksRepository)
        {
            _stocksRepository = stocksRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetStocks()
        {
          var stocksList = await _stocksRepository.GetAllAsync();
          var stocksListDto = stocksList.Select(s => s.ConvertToDto());
          return Ok(stocksListDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetStockById(int id)
        {
            var stock = await _stocksRepository.GetByIdAsync(id);
            if(stock == null) return NotFound();

            return Ok(stock.ConvertToDto());
        }

        [HttpPost]
        public async Task<IActionResult> CreateStock(CreateStockRequestDto stockRequest)
        {
            var stockModel = stockRequest.ConvertDoModel();

            var createdStock = await _stocksRepository.CreateAsync(stockModel);
            return CreatedAtAction(nameof(GetStockById), new {id = createdStock.Id}, createdStock.ConvertToDto());
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStock(int id, UpdateStockRequestDto stockRequest)
        {
            var updatedStock = await _stocksRepository.UpdateAsync(id, stockRequest);
            if(updatedStock == null) return NotFound();
            return Ok(updatedStock.ConvertToDto());
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStock(int id)
        {
            var stock = await _stocksRepository.DeleteAsync(id);
            if(stock == null) return NotFound();
            return NoContent();
        }

    }
}