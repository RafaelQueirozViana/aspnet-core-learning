using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ShirtsController : ControllerBase
{
    [HttpGet]
    public string GetShirts()
    {
        return "Reading all the shirts";
    }

    [HttpGet("{id}")]
    public string GetShirtById(int id, string? category)
    {
        return $"Reading shirt: {id}, category: {category}";
    }

    [HttpPost]
    public string CreateShirt(ShirtRequestDto shirtRequest)
    {
        return $"Created the shirt {shirtRequest}";
    }

    [HttpPut("{id}")]
    public string UpdateShirt(int id, ShirtUpdateDto shirtUpdate)
    {
        return $"Updated the shirt: {id}";
    }

    [HttpDelete("{id}")]
    public string DeleteShirt(int id)
    {
        return $"Deleted shirt {id}";
    }

    
}