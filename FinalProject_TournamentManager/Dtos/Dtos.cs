using System.ComponentModel.DataAnnotations;

// ---------- input DTOs (with validation) ----------
public class RegisterDto
{
    [Required, StringLength(20, MinimumLength = 3)]
    public string Username { get; set; } = "";

    [Required, StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = "";
}

public class CreateTournamentDto
{
    [Required, StringLength(50, MinimumLength = 1)]
    public string Name { get; set; } = "";

    [StringLength(30)]
    public string? Sport { get; set; }
}

public class UpdateTournamentDto
{
    [Required, StringLength(50, MinimumLength = 1)]
    public string Name { get; set; } = "";

    [StringLength(30)]
    public string? Sport { get; set; }
}

public class CreateTeamDto
{
    [Required, StringLength(40, MinimumLength = 1)]
    public string Name { get; set; } = "";
}

public class CreateMatchDto
{
    [Required] public string HomeTeam { get; set; } = "";
    [Required] public string AwayTeam { get; set; } = "";
    [Required, Range(0, 1000)] public int? HomeScore { get; set; }
    [Required, Range(0, 1000)] public int? AwayScore { get; set; }
}

// ---------- output DTOs ----------
public class TeamDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public class MatchDto
{
    public int Id { get; set; }
    public string HomeTeam { get; set; } = "";
    public string AwayTeam { get; set; } = "";
    public int HomeScore { get; set; }
    public int AwayScore { get; set; }
    public DateTime PlayedOn { get; set; }
}

public class TournamentSummaryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Sport { get; set; } = "";
    public int TeamCount { get; set; }
    public int MatchCount { get; set; }
}

public class TournamentDetailsDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Sport { get; set; } = "";
    public List<TeamDto> Teams { get; set; } = new();
    public List<MatchDto> Matches { get; set; } = new();
}

public class StandingDto
{
    public int Position { get; set; }
    public string Team { get; set; } = "";
    public int Played { get; set; }
    public int Wins { get; set; }
    public int Draws { get; set; }
    public int Losses { get; set; }
    public int GoalsFor { get; set; }
    public int GoalsAgainst { get; set; }
    public int GoalDifference { get; set; }
    public int Points { get; set; }
}

public class LoginDto
{
    [Required] public string Username { get; set; } = "";
    [Required] public string Password { get; set; } = "";
}

public class TokenDto
{
    public string Token { get; set; } = "";
    public DateTime ExpiresAt { get; set; }
    public string Username { get; set; } = "";
}