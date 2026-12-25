using DragonBallApi.Data;
using Microsoft.AspNetCore.Mvc;

namespace DragonBallApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CharactersController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;

        public CharactersController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        


        [HttpGet]
        public IActionResult GetCharacters()
        {
            return Ok();
        }
        
    }
}