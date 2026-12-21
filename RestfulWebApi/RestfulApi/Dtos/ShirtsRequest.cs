using System.ComponentModel.DataAnnotations;

public record ShirtsRequest(
    [Required][StringLength(50)] string Name,
    [Required]decimal Price
);