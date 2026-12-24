using System.ComponentModel.DataAnnotations;

public record ShirtRequestDto
{
   [Required]
   public string Brand {get; init;} = string.Empty;
   
   [Required]
   public string Color {get; init;} = string.Empty;
   
   [Range(1, 100)]
   public int Size {get; init;}

   [Required]
   public string Gender {get; init;} = string.Empty;

   [Range(0.01, 1000)]
   public decimal Price {get; init;}
   
   }
