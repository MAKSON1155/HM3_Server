var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var leaderboard = new List<PlayerScore>
{
    new("Alex", 1500),
    new("Max", 1200)
};

app.MapGet("/api/scores", () => leaderboard.OrderByDescending(x => x.Score).Take(10));

app.MapPost("/api/scores", (PlayerScore newScore) =>
{
    leaderboard.Add(newScore);
    return Results.Ok(newScore);
});

app.Run();

record PlayerScore(string PlayerName, int Score);
