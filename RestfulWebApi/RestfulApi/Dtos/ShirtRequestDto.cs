using System.ComponentModel.DataAnnotations;

public record ShirtRequestDto(
   [Required] string Brand,
   [Required] string Color,
   [Required] int Size,
   [Required] string Gender,
   [Required] decimal Price
);




