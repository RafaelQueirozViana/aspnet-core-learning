using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ShirtsController : ControllerBase
{
    private static List<ShirtResponseDto> ShirtsList = [
    new(1, "Nike", "Black", 40, "Male", 29.99m),
    new(2, "Adidas", "White", 38, "Female", 34.50m),
    new(3, "Zara", "Navy Blue", 42, "Male", 49.90m)];

    [HttpGet]
    public IActionResult GetShirts()
    {
        return Ok(ShirtsList);
    }

    [HttpGet("{id}")]
    public IActionResult GetShirtById(int id)
    {
        ShirtResponseDto? shirtMatch = ShirtsList.Find(shirt => shirt.ShirtId == id);
        return shirtMatch == null ? NotFound() : Ok(shirtMatch);
    }

    [HttpPost]
    public IActionResult PostShirt(ShirtRequestDto shirtRequest)
    {
        int nextId = ShirtsList.Any() ? ShirtsList.Max(s => s.ShirtId) + 1 : 1;

        ShirtResponseDto shirtToAdd = new ShirtResponseDto(
           nextId,
           shirtRequest.Brand,
           shirtRequest.Color,
           shirtRequest.Size,
           shirtRequest.Gender,
           shirtRequest.Price);

        ShirtsList.Add(shirtToAdd);
        return CreatedAtAction(nameof(GetShirtById), new { id = shirtToAdd.ShirtId }, shirtToAdd);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateShirt(int id, ShirtUpdateDto shirtUpdate)
    {
        int index = ShirtsList.FindIndex(shirt => shirt.ShirtId == id);
        if (index == -1) return NotFound();

        ShirtResponseDto shirtToUpdate = new ShirtResponseDto(id, shirtUpdate.Brand, shirtUpdate.Color, shirtUpdate.Size, shirtUpdate.Gender, shirtUpdate.Price);
        ShirtsList[index] = shirtToUpdate;

        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteShirt(int id)
    {
        int index = ShirtsList.FindIndex(shirt => shirt.ShirtId == id);
        if (index == -1) return NotFound();

        ShirtsList.RemoveAt(index);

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