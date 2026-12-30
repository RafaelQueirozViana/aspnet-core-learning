using Microsoft.AspNetCore.Mvc;
using DragonBallApi.Data;

namespace DragonBallApi.Controller
{
    [ApiController]
    [Route("/api/[controller]")]
    public class Characters : ControllerBase
    {
        private AppDbContext _appDatabase;

        public Characters(AppDbContext appDbContext)
        {
            _appDatabase = appDbContext;
        }


        [HttpGet]
        public IActionResult GetCharacters()
        {
            return Ok();
        }
    }
}