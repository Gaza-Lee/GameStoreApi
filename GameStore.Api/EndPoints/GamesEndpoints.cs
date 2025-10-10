using GameStore.Api.Dtos;

namespace GameStore.Api.EndPoints;

public static class GamesEndpoints
{
    const string GetGameEndpointName = "GetGame";

    private static readonly List<GameDto> games = [
        new(1, "Elden Ring", "Action RPG", 59.99m, new DateOnly(2022, 2, 25)),
        new(2, "Stardew Valley", "Simulation", 14.99m, new DateOnly(2016, 2, 26)),
        new(3, "Hades", "Roguelike", 24.99m, new DateOnly(2020, 9, 17)),
        new(4, "Minecraft", "Sandbox", 26.95m, new DateOnly(2011, 11, 18)),
        new(5, "God of War", "Action", 49.99m, new DateOnly(2018, 4, 20))
    ];

    public static RouteGroupBuilder MapGamesEndpoints(this WebApplication app)
    {

        var group = app.MapGroup("games")
                    .WithParameterValidation();
        
        //GET /games
        group.MapGet("/", () => games);

        //Get a single game example /game/1
        app.MapGet("/{id}", (int id) =>
        {
            GameDto? game = games.Find(game => game.Id == id);
            return game is null ? Results.NotFound() : Results.Ok(game);
        })
        .WithName(GetGameEndpointName);

        //POST /games
        group.MapPost("/", (CreateGameDto newGame) =>
        {
            GameDto game = new(
                games.Count + 1,
                newGame.Name,
                newGame.Genre,
                newGame.Price,
                newGame.ReleaseDate);
            games.Add(game);

            return Results.CreatedAtRoute(GetGameEndpointName, new { id = game.Id }, game);
        });

        //Put /games
        group.MapPut("/{id}", (int id, UpdateGameDto updatedGame) =>
        {
            var index = games.FindIndex(game => game.Id == id);

            if (index == -1)
                return Results.NotFound();

            games[index] = new GameDto(
                id,
                updatedGame.Name,
                updatedGame.Genre,
                updatedGame.Price,
                updatedGame.ReleaseDate
            );
            return Results.NoContent();
        });


        //DELETE /games/1
        group.MapDelete("/{id}", (int id) =>
        {
            games.RemoveAll(games => games.Id == id);
            return Results.NoContent();
        });

        return group;
    }
}