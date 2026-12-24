using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Mvc;
using RestfulApi.Filters;

[ApiController]
[Route("api/[controller]")]
public class ShirtsController : ControllerBase
{

    [HttpGet]
    public IActionResult GetShirts()
    {
        return Ok();
    }

    [HttpGet("{id}")]
    [ValidateShirtId]
    public IActionResult GetShirtById(int id)
    {
        return Ok(ShirtsRepository.GetShirtById(id)); 

    }

    [HttpPost]
    public IActionResult PostShirt(ShirtRequestDto shirtRequest)
    {
       

        ShirtResponseDto shirtToAdd = new ShirtResponseDto(
           1,
           shirtRequest.Brand,
           shirtRequest.Color,
           shirtRequest.Size,
           shirtRequest.Gender,
           shirtRequest.Price);

 
        return CreatedAtAction(nameof(GetShirtById), new { id = shirtToAdd.ShirtId }, shirtToAdd);
    }

    [HttpPut("{id}")]
    [ValidateShirtId]
    public IActionResult UpdateShirt(int id, ShirtUpdateDto shirtUpdate)
    {
        int index = ShirtsRepository.FindIndex(id);  
        ShirtResponseDto shirtToUpdate = new ShirtResponseDto(id, shirtUpdate.Brand, shirtUpdate.Color, shirtUpdate.Size, shirtUpdate.Gender, shirtUpdate.Price);
       

        return NoContent();
    }

    [HttpDelete("{id}")]
    [ValidateShirtId]
    public IActionResult DeleteShirt(int id)
    {
        int index = ShirtsRepository.FindIndex(id);
        return NoContent();
    }
}




// using Microsoft.AspNetCore.Mvc;

// [ApiController]
// [Route("api/[controller]")]
// public class ShirtsController : ControllerBase
// {
//     private List<ShirtResponseDto> ShirtsList = [ 
//     new(1, "Nike", "Black", 40, "Male", 29.99m),
//     new(2, "Adidas", "White", 38, "Female", 34.50m),
//     new(3, "Zara", "Navy Blue", 42, "Male", 49.90m)];

//     [HttpGet]   
//     public string GetShirts()
//     {
//         return "Reading all the shirts";
//     }


//     [HttpGet("{id}")]
//     public IActionResult GetShirtById(int id, string? category)
//     {
//         ShirtResponseDto? ShirtMatch = ShirtsList.Find(shirt => shirt.ShirtId == id);   
//         return ShirtMatch == null ? NotFound() : Ok(ShirtMatch);
//     }


//     [HttpPost]
//     public string CreateShirt(ShirtRequestDto shirtRequest)
//     {
//         return $"Created the shirt {shirtRequest}";
//     }

//     [HttpPut("{id}")]
//     public string UpdateShirt(int id, ShirtUpdateDto shirtUpdate)
//     {
//         return $"Updated the shirt: {id}";
//     }

//     [HttpDelete("{id}")]
//     public string DeleteShirt(int id)
//     {
//         return $"Deleted shirt {id}";
//     }


// }