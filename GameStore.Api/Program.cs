var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

DateOnly today = DateOnly.FromDateTime(DateTime.Now);

const string GameRouteName = "GamesRoute";

List<GameDto> gamesList = [new GameDto(1,"god of war", "action, adventure", 179.99m, today )];

app.MapGet("/games", () => gamesList);

app.MapGet("/games/{id}", (int id) => gamesList.Find(game => game.Id == id)).WithName(GameRouteName);

app.MapPost("/games", (PostGameDto gameData) =>
{
    GameDto gameToCreate = new GameDto(gamesList.Count + 1, gameData.Name, gameData.Genre, gameData.Price, gameData.ReleaseDate);
    gamesList.Add(gameToCreate);

    return Results.CreatedAtRoute(GameRouteName, new {id = gameToCreate.Id}, gameToCreate);
});


app.Run();



































// DateOnly today = DateOnly.FromDateTime(DateTime.Now);

// List<GameDto> gamesList = [];

// const string GetGameRoute = "GetGame";

// app.MapGet("/", () => gamesList);

// app.MapGet("/games/{id}", (int id) => gamesList.Find(game => game.Id == id)).WithName(GetGameRoute);

// app.MapPost("/games", (CreateGameDto gameData) =>
// {
//     GameDto gameToPost = new GameDto(gamesList.Count + 1, gameData.Name,gameData.Genre, gameData.Price, gameData.ReleaseDate);
//     gamesList.Add(gameToPost);

//     return Results.CreatedAtRoute(GetGameRoute, new {id = gameToPost.Id}, gameToPost);
// });

// app.Run();

