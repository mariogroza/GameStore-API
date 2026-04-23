namespace GameStore.API.Dtos;

public record GameDetailsDto
(
    int Id,
    string Name,
    int GenreId,
    double Price,
    DateOnly releaseDate
);
