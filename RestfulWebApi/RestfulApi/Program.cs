var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddValidation();
var app = builder.Build();
app.CreateShirtEndpoints();
app.Run();

