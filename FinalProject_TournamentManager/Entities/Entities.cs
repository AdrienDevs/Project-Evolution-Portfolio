public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Salt { get; set; } = "";
    public List<Tournament> Tournaments { get; set; } = new();
}

public class Tournament
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Sport { get; set; } = "Football";
    public int OwnerId { get; set; }
    public User? Owner { get; set; }
    public List<Team> Teams { get; set; } = new();
    public List<Match> Matches { get; set; } = new();
}

public class Team
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int TournamentId { get; set; }
    public Tournament? Tournament { get; set; }
}

public class Match
{
    public int Id { get; set; }
    public int TournamentId { get; set; }
    public Tournament? Tournament { get; set; }
    public int HomeTeamId { get; set; }
    public Team? HomeTeam { get; set; }
    public int AwayTeamId { get; set; }
    public Team? AwayTeam { get; set; }
    public int HomeScore { get; set; }
    public int AwayScore { get; set; }
    public DateTime PlayedOn { get; set; }
}