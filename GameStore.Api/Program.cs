var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("", () => "Hello World!");


System.Console.WriteLine(builder);

app.Run();

