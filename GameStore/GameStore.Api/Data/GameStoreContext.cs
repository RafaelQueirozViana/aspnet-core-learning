using Microsoft.EntityFrameworkCore;

public class GameStoreContext(DbContextOptions options) : DbContext(options)
{
   public DbSet<Game> Games => Set<Game>();
   public DbSet<Genre> Genres => Set<Genre>();
}