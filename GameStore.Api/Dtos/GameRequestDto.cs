using System.ComponentModel.DataAnnotations;

public record GameRequestDto(
   [Required][StringLength(50)] string Name,
   [Required][StringLength(20)] string Genre,
   [Range(1, 200)] decimal Price,
    DateOnly ReleaseDate
);