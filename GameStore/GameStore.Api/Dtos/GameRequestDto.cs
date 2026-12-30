using System.ComponentModel.DataAnnotations;

public record GameRequestDto(
   [Required]
   [StringLength(50)]
    string Name,

   [Range(1,50)] 
   int GenreId,

   [Range(1, 200)] 
   decimal Price,
   
   DateOnly ReleaseDate
);