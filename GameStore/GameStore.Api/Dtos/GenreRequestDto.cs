
using System.ComponentModel.DataAnnotations;

namespace GameStore.Api.Dtos
{
    public record GenreRequestDto
    {   
        [Required]
        public string Name {get; set;} = string.Empty;
    }
}