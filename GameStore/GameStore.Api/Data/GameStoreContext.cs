using Microsoft.EntityFrameworkCore;

public class GameStoreContext(DbContextOptions options) : DbContext(options)
{
    DbSet<Game> Games => Set<Game>();
    DbSet<Genre> Genres => Set<Genre>();
}