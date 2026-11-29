var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

DateTime currentDate = DateTime.Now;
List<GameDto> gameDtos = [];

gameDtos.Add(new GameDto(1, "The last of us part 2", "action, terror, drama", 199.99M, DateOnly.FromDateTime(currentDate)));

app.MapGet("/", () => gameDtos);

app.Run();

