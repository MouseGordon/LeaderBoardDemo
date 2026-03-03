namespace LeaderBoardProject.Dtos;

public sealed record SubmitScoreRequest(
    string PlayerName,
    int Score,
    string? PlayerId = null
);

public sealed record LeaderboardRowResponse(
    string PlayerName,
    int Score
);
