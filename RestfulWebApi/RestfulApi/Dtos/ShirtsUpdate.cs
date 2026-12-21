using System.ComponentModel.DataAnnotations;

public record ShirtsUpdate(
    [Required][StringLength(50)] string Name,
    [Required] decimal Price
);