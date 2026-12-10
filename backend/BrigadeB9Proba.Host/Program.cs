using BrigadeB9Proba.Common;
using BrigadeB9Proba.Greetings;
using Microsoft.AspNetCore.Http.HttpResults;

// Configure the application and its dependencies.
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<GreetingStatistics>();
builder.Services.AddSingleton<GreetingHistory>();
builder.Services.AddSingleton<GreetingService>();
var app = builder.Build();

app.MapOpenApi();

app.MapGet("/api/greeting", Results<Ok<Greeting>, ContentHttpResult> (string? name, string? lang, GreetingService greetings) =>
    Names.IsTooLong(name)
        ? TypedResults.Text($"The name is too long (max. {Names.MaxLength} characters).", "text/plain", statusCode: StatusCodes.Status400BadRequest)
        : TypedResults.Ok(greetings.For(name, lang)));

app.MapGet("/api/greeting/count", (GreetingService greetings) => TypedResults.Ok(new GreetingCount(greetings.Served)));

app.MapGet("/api/greeting/stats", (GreetingStatistics statistics) => TypedResults.Ok(statistics.Snapshot()));

app.MapGet("/api/greeting/history", (GreetingHistory history) => TypedResults.Ok(history.Latest()));

app.MapGet("/api/languages", () => TypedResults.Ok(GreetingService.Languages));

app.Run();

// WebApplicationFactory uses this entry point in tests.
public partial class Program;
