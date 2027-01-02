
using Microsoft.EntityFrameworkCore;
using StocksHubApi.Models;

namespace StocksHubApi.Data
{
    public class AppDbContext(DbContextOptions options) : DbContext(options)
    {
       public DbSet<Stock> Stocks {get; set;}
       public DbSet<Comment> Comments {get; set;}
    }
}