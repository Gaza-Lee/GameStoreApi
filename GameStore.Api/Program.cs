using GameStore.Api.Dtos;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();


const string GetGameEndpointName = "GetGame";

List<GameDto> games = [
    new(1, "Elden Ring", "Action RPG", 59.99m, new DateOnly(2022, 2, 25)),
    new(2, "Stardew Valley", "Simulation", 14.99m, new DateOnly(2016, 2, 26)),
    new(3, "Hades", "Roguelike", 24.99m, new DateOnly(2020, 9, 17)),
    new(4, "Minecraft", "Sandbox", 26.95m, new DateOnly(2011, 11, 18)),
    new(5, "God of War", "Action", 49.99m, new DateOnly(2018, 4, 20))
];

//GET /games
app.MapGet("games", () => games);

//Get a single game example /game/1
app.MapGet("games/{id}", (int id) =>
{
    GameDto? game = games.Find(game => game.Id == id);
    return game is null ? Results.NotFound() : Results.Ok(game);
})
.WithName(GetGameEndpointName);

//POST /games
app.MapPost("games", (CreateGameDto newGame) =>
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
app.MapPut("games/{id}", (int id, UpdateGameDto updatedGame) =>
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
app.MapDelete("games/{id}", (int id) =>
{
    games.RemoveAll(games => games.Id == id);
    return Results.NoContent();
});

app.Run();
