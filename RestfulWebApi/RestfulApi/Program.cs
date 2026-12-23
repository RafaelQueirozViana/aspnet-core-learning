var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddValidation();
builder.Services.AddControllers();


var app = builder.Build();
app.MapControllers();






app.Run();



