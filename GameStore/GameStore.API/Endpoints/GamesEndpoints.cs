using System.Dynamic;
using GameStore.API.Data;
using GameStore.API.Dtos;
using GameStore.API.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStore.API.Endpoints;

public static class GamesEndpoints
{
    const string GetGameEndpoint = "GetGame";

public static void MapGamesEndpoints(this WebApplication app)
{

    var group = app.MapGroup("/Games");

    /// GET /Games 
    group.MapGet("/", async (GameStoreContext dbContext) 
        => await dbContext.Games
                                .Include(Game=> Game.Genre)
                                .Select(Game=> new GameSummaryDto(
                                    Game.Id,
                                    Game.Name,
                                    Game.Genre!.Name, 
                                    Game.Price,
                                    Game.ReleaseDate
                                ))
                                .AsNoTracking()
                                .ToListAsync());



    /// GET /Games/id
    group.MapGet("/{id}", async (int id, GameStoreContext dbContext) =>
    {
    var game = await dbContext.Games.FindAsync(id);
    return game is null ? Results.NotFound() : Results.Ok(
        new GameDetailsDto(
            game.Id,
            game.Name,
            game.GenreId,
            game.Price,
            game.ReleaseDate
        )
    );
    })
    .WithName(GetGameEndpoint);

    /// POST /Games
    group.MapPost("/", async (CreateGameDto newGame, GameStoreContext DbContext) =>
    {
    
        Game game = new()
        {
            Name = newGame.Name,
            GenreId = newGame.GenreId,  
            Price = newGame.Price,
            ReleaseDate = newGame.releaseDate
        };

        DbContext.Games.Add(game);
        await DbContext.SaveChangesAsync();

        GameDetailsDto gameDto = new(
            game.Id,
            game.Name,
            game.GenreId,
            game.Price,
            game.ReleaseDate
        );

        return Results.CreatedAtRoute(GetGameEndpoint, new {id = gameDto.Id},gameDto);

    });

    /// PUT /Games/Id
    group.MapPut("/{id}", async (int id, UpdateGameDto updatedGame, GameStoreContext dbContext) =>
    {
        var existingGame = await dbContext.Games.FindAsync(id);

        if (existingGame is null)
        {
            return Results.NotFound();
        }


        existingGame.Name = updatedGame.Name;
        existingGame.GenreId = updatedGame.GenreId;
        existingGame.Price = updatedGame.Price;
        existingGame.ReleaseDate = updatedGame.releaseDate;

        await dbContext.SaveChangesAsync();

        return Results.NoContent();

        });

        ///DELETE /Games/Id
        group.MapDelete("/{id}", async (int id, GameStoreContext dbContext) =>
        {
            await dbContext.Games
                            .Where(Game => Game.Id == id)
                            .ExecuteDeleteAsync();
            return Results.NoContent();
        });
    }

}
