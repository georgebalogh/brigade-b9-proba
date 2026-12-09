using BrigadeB9Proba.Greetings;

// Configure the application and its dependencies.
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<GreetingService>();
var app = builder.Build();

app.MapOpenApi();

app.MapGet("/api/greeting", (string? name, string? lang, GreetingService greetings) => greetings.For(name, lang));

app.Run();

// WebApplicationFactory uses this entry point in tests.
public partial class Program;
