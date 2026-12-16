var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();


var app = builder.Build();


app.MapGamesEndpoints();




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

