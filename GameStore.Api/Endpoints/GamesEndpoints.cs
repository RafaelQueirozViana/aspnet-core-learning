using Microsoft.AspNetCore.Http.HttpResults;

public static class GamesEndpoints
{
    const string defaultUrl = "/games";
    const string specificGetRoute = "specificGetRoute";

    static DateOnly today = DateOnly.FromDateTime(DateTime.Now);

    private static readonly List<GameResponseDto> gamesList = [new GameResponseDto(1, "god of war", "action, adventure", 179.99m, today)];

    public static void MapGamesEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/games");

        // GET
        group.MapGet("/", () => gamesList);

        // GET {id}
        group.MapGet("/{id}", (int id) =>
        {
           GameResponseDto? foundGame = gamesList.Find(game => game.Id == id);

           return foundGame == null ? Results.NotFound() : Results.Ok(foundGame);
        }).WithName(specificGetRoute);

        // POST
        group.MapPost("/", (GameRequestDto gameRequest) =>
        {
            GameResponseDto gameToAdd = new GameResponseDto(gamesList.Count + 1, gameRequest.Name, gameRequest.Genre, gameRequest.Price, gameRequest.ReleaseDate);
            gamesList.Add(gameToAdd);

            return Results.CreatedAtRoute(specificGetRoute,new {id = gameToAdd.Id}, gameToAdd);
        });

        group.MapPut("/{id}", (int id, UpdateGameDto updateGame) =>
        {
            int index = gamesList.FindIndex(game => game.Id == id);

            if(index == -1)
            {
                return Results.NotFound();
            }

            GameResponseDto gameToUpdate = new GameResponseDto(gamesList.Count + 1,updateGame.Name, updateGame.Genre, updateGame.Price, updateGame.ReleaseDate );
            gamesList[index] = gameToUpdate;

            return Results.NoContent();
        });

        group.MapDelete("/{id}", (int id) =>
        {
            int index = gamesList.FindIndex(game => game.Id == id);
          
            if(index == -1) return Results.NotFound();
            gamesList.RemoveAt(index);
            return Results.NoContent();
        });
    }


}