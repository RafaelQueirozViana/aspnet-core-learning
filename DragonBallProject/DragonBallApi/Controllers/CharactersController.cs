using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace DragonBallApi.Controllers
{

    [ApiController]
    [Route("/api/[controller]")]
    public class CharactersController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetCharacters()
        {
            return Ok();
        }
    }
}