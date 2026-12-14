var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

DateOnly today = DateOnly.FromDateTime(DateTime.Now);

const string postRouteName = "CreateGameRoute";

List<GameResponseDto> gamesList = [new GameResponseDto(1,"god of war", "action, adventure", 179.99m, today )];

app.MapGet("/games", () => gamesList);

app.MapGet("/games/{id}", (int id) => gamesList.Find(game => game.Id == id)).WithName(postRouteName);

app.MapPost("/games", (GameRequestDto gameData) =>
{
    GameResponseDto gameToCreate = new GameResponseDto(gamesList.Count + 1, gameData.Name, gameData.Genre, gameData.Price, gameData.ReleaseDate);
    gamesList.Add(gameToCreate);
    
    return Results.CreatedAtRoute(postRouteName, new {id =  gameToCreate.Id}, gameData);
});

app.MapPut("/games/{id}", (int id, UpdateGameDto gameToUp) =>
{
   int index = gamesList.FindIndex(game => game.Id == id); 
   gamesList[index] = new GameResponseDto(id, gameToUp.Name, gameToUp.Genre, gameToUp.Price,gameToUp.ReleaseDate);

   return Results.NoContent();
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

