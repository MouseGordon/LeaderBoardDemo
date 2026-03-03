using LeaderBoardProject.Data;
using LeaderBoardProject.Models;
using LeaderBoardProject.Dtos;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Services (things you can inject into endpoints/controllers)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Middleware (things that affect the HTTP pipeline)
if (app.Environment.IsDevelopment()){
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Leaderboard endpoints

app.MapPost("/api/leaderboard", async (AppDbContext db, SubmitScoreRequest request) => {
        if (string.IsNullOrWhiteSpace(request.PlayerName))
            return Results.BadRequest("PlayerName is required.");

        if (request.Score < 0)
            return Results.BadRequest("Score must be >= 0.");

        var entry = new LeaderboardEntry {
            PlayerId = string.IsNullOrWhiteSpace(request.PlayerId) ? "guest" : request.PlayerId,
            PlayerName = request.PlayerName.Trim(),
            Score = request.Score,
            CreatedAt = DateTimeOffset.UtcNow
        };

        db.LeaderboardEntries.Add(entry);
        await db.SaveChangesAsync();

        // Don’t leak PlayerId/Id unless you want to
        return Results.Created("/api/leaderboard", new LeaderboardRowResponse(entry.PlayerName, entry.Score));
    })
    .WithName("SubmitScore");

app.MapGet("/api/leaderboard/top", async (AppDbContext db, int count = 10) => {
        count = Math.Clamp(count, 1, 100);

        var top = await db.LeaderboardEntries
            .OrderByDescending(x => x.Score)
            .ThenBy(x => x.Id)
            .Take(count)
            .Select(x => new LeaderboardRowResponse(x.PlayerName, x.Score))
            .ToListAsync();

        return Results.Ok(top);
    })
    .WithName("GetTopScores");

app.Run();