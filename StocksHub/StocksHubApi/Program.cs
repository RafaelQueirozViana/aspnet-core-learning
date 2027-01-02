using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using StocksHubApi.Data;
using StocksHubApi.Interfaces;
using StocksHubApi.Repository;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddValidation();
builder.Services.AddScoped<IStocksRepository, StocksRepository>();
builder.Services.AddDbContext<AppDbContext>(option =>
{
   option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
   

}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
