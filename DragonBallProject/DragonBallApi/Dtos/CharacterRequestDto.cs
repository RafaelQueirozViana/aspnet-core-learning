using System.ComponentModel.DataAnnotations;

namespace DragonBallApi.Dtos
{
    public record CharacterRequestDto
    {
        [Required]
        public string Name { get; init; }

        [Required]
        public string Power { get; init; }

        [Range(1, 100)]
        public double Health { get; init; }
    }
}