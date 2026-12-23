using System.ComponentModel.DataAnnotations;

public record ShirtRequest(
   [Required][StringLength(50)] string Name,
   [Required] double Price
);




