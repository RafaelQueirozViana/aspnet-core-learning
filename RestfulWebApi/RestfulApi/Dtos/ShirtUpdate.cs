using System.ComponentModel.DataAnnotations;

public record ShirtUpdate(
   [Required][StringLength(50)] string Name,
   [Required] double Price
);