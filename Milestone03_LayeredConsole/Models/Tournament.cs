using System.Text.Json.Serialization;

public record StandingRow(string Team, int Played, int Wins, int Draws, int Losses,
                          int GoalsFor, int GoalsAgainst, int Points)
{
    public int GoalDifference => GoalsFor - GoalsAgainst;
}

public class Tournament
{
    private readonly List<Team> _teams;
    private readonly List<Match> _matches;

    public int Id { get; }
    public int OwnerId { get; }
    public string Name { get; }
    public string Sport { get; }
    public IReadOnlyList<Team> Teams => _teams;
    public IReadOnlyList<Match> Matches => _matches;

    [JsonConstructor]
    public Tournament(int id, int ownerId, string name, string sport,
                      IReadOnlyList<Team>? teams, IReadOnlyList<Match>? matches)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Tournament name cannot be empty.");

        Id = id;
        OwnerId = ownerId;
        Name = name.Trim();
        Sport = string.IsNullOrWhiteSpace(sport) ? "Football" : sport.Trim();
        _teams = teams != null ? new List<Team>(teams) : new List<Team>();
        _matches = matches != null ? new List<Match>(matches) : new List<Match>();
    }

    public Tournament(int id, int ownerId, string name, string sport)
        : this(id, ownerId, name, sport, null, null) { }

    private static int NextId(IEnumerable<int> ids) => ids.DefaultIfEmpty(0).Max() + 1;

    public Team AddTeam(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Team name cannot be empty.");
        if (_teams.Any(t => t.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new ArgumentException("This team already exists.");

        var team = new Team(NextId(_teams.Select(t => t.Id)), name);
        _teams.Add(team);
        return team;
    }

    public Team? FindTeamByName(string name) =>
        _teams.FirstOrDefault(t => t.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase));

    public List<Team> SearchTeams(string text) =>
        _teams.Where(t => t.Name.Contains(text.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();

    public string GetTeamName(int id) =>
        _teams.FirstOrDefault(t => t.Id == id)?.Name ?? "?";

    public bool DeleteTeam(string name)
    {
        var team = FindTeamByName(name);
        if (team == null) return false;

        _teams.Remove(team);
        _matches.RemoveAll(m => m.HomeTeamId == team.Id || m.AwayTeamId == team.Id);
        return true;
    }

    public Match RecordMatch(string homeName, string awayName, int homeScore, int awayScore)
    {
        var home = FindTeamByName(homeName) ?? throw new ArgumentException("Home team not found.");
        var away = FindTeamByName(awayName) ?? throw new ArgumentException("Away team not found.");

        var match = new Match(NextId(_matches.Select(m => m.Id)), home.Id, away.Id,
                              homeScore, awayScore, DateTime.Now);
        _matches.Add(match);
        return match;
    }

    public List<StandingRow> GetStandings()
    {
        var rows = new List<StandingRow>();

        foreach (var team in _teams)
        {
            int played = 0, wins = 0, draws = 0, losses = 0, gf = 0, ga = 0;

            foreach (var m in _matches)
            {
                if (m.HomeTeamId != team.Id && m.AwayTeamId != team.Id) continue;

                bool isHome = m.HomeTeamId == team.Id;
                int scored = isHome ? m.HomeScore : m.AwayScore;
                int conceded = isHome ? m.AwayScore : m.HomeScore;

                played++;
                gf += scored;
                ga += conceded;
                if (scored > conceded) wins++;
                else if (scored == conceded) draws++;
                else losses++;
            }

            rows.Add(new StandingRow(team.Name, played, wins, draws, losses, gf, ga, wins * 3 + draws));
        }

        return rows.OrderByDescending(r => r.Points)
                   .ThenByDescending(r => r.GoalDifference)
                   .ThenBy(r => r.Team)
                   .ToList();
    }
}