namespace LeaderBoardProject.Models;

public class LeaderboardEntry
{
    public int Id { get; set; } // EF will treat this as the primary key automatically

    public string PlayerId { get; set; } = default!;
    public string PlayerName { get; set; } = default!;

    public int Score { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
