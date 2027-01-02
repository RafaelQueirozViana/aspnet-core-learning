using Microsoft.EntityFrameworkCore;
using StocksHubApi.Data;
using StocksHubApi.Interfaces;
using StocksHubApi.Repository;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddValidation();
builder.Services.AddScoped<IStockRepository, StockRepository>();

builder.Services.AddDbContext<ApplicationDbContext>(option =>
{
    option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
 {
     options.SwaggerEndpoint("/openapi/v1.json", "v1");
 });
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();

