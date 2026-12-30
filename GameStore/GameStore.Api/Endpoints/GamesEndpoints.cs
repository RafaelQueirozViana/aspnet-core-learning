using GameStore.Api.Dtos;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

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
        group.MapGet("/",async (GameStoreContext dbContext) => await dbContext.Games.Include(game => game.Genre).Select(game => new GameResponseDto(
            game.Id,
            game.Name,
            game.Genre.Name,
            game.Price,
            game.ReleaseDate
        )).ToListAsync());

        // GET {id}
        group.MapGet("/{id}", async (int id, GameStoreContext dbContext) =>
        {
            var filteredGame = await dbContext.Games.FindAsync(id);

            return filteredGame == null ? Results.NotFound() : Results.Ok(new GameDetailsDto(
                filteredGame.Id,
                filteredGame.Name,
                filteredGame.GenreId,
                filteredGame.Price,
                filteredGame.ReleaseDate
            ));


        }).WithName(specificGetRoute);

        // POST
        group.MapPost("/", (GameRequestDto gameRequest, GameStoreContext dbContext) =>
        {
            Game gameToAdd = new()
            {
            Name = gameRequest.Name,
            GenreId = gameRequest.GenreId,
            Price = gameRequest.Price,
            ReleaseDate = gameRequest.ReleaseDate
            };

            dbContext.Games.Add(gameToAdd);
            dbContext.SaveChanges();

            GameDetailsDto gameDetails = new GameDetailsDto(
                gameToAdd.Id,
                gameToAdd.Name,
                gameToAdd.GenreId,
                gameToAdd.Price,
                gameToAdd.ReleaseDate
            );

            return Results.CreatedAtRoute(specificGetRoute, new {id = gameToAdd.Id}, gameDetails);
          

        
        });

        group.MapPut("/{id}", (int id, UpdateGameDto updateGame) =>
        {
            int index = gamesList.FindIndex(game => game.Id == id);

            if(index == -1)
            {
                return Results.NotFound();
            }

            GameResponseDto gameToUpdate = new GameResponseDto(id,updateGame.Name, updateGame.Genre, updateGame.Price, updateGame.ReleaseDate );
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

        group.MapGet("/genres", (GameStoreContext appDatabase) =>
        {
            return appDatabase.Genres;
        });

        group.MapPost("/genres", async (GenreRequestDto genreRequest, GameStoreContext appDatabase) =>
        {
            Genre genreToAdd = new()
            {
                Name = genreRequest.Name
            };

            appDatabase.Genres.Add(genreToAdd);
             await appDatabase.SaveChangesAsync();
           return Results.Created();
            
        });


    }


}