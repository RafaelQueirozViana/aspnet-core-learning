public record GameRequestDto(
    string Name,
    string Genre,
    decimal Price,
    DateOnly ReleaseDate
);