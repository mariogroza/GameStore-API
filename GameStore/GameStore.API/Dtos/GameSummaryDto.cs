namespace GameStore.API.Dtos;

public record GameSummaryDto
(
    int Id,
    string Name,
    string Genre,
    double Price,
    DateOnly releaseDate
);
