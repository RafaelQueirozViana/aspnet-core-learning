using DragonBallApi.Models;
using Microsoft.EntityFrameworkCore;

namespace DragonBallApi.Data
{
    public class AppDbContext(DbContextOptions options) : DbContext(options)
    {
        
        public DbSet<Character> Characters => Set<Character>();
    }
}