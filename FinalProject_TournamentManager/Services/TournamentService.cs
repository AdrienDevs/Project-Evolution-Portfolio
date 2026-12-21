public class TournamentService
{
    private readonly ITournamentRepository _repo;
    private readonly ICurrentUserService _current;

    public TournamentService(ITournamentRepository repo, ICurrentUserService current)
    {
        _repo = repo;
        _current = current;
    }

    private int UserId =>
        _current.UserId ?? throw new UnauthorizedException("You must be logged in.");

    // 404 if the tournament does not exist, 403 if it belongs to someone else
    private Tournament GetOwnedOrThrow(int id)
    {
        var tournament = _repo.GetById(id) ?? throw new NotFoundException("Tournament not found.");
        if (tournament.OwnerId != UserId)
            throw new ForbiddenException("This tournament belongs to another user.");
        return tournament;
    }

    private static string CleanName(string? value, string label, int maxLength)
    {
        string name = (value ?? "").Trim();
        if (name.Length == 0) throw new ArgumentException($"{label} cannot be empty.");
        if (name.Length > maxLength) throw new ArgumentException($"{label} cannot be longer than {maxLength} characters.");
        return name;
    }

    private static Team? FindTeam(Tournament tournament, string? name) =>
        tournament.Teams.FirstOrDefault(t =>
            t.Name.Equals((name ?? "").Trim(), StringComparison.OrdinalIgnoreCase));

    public List<Tournament> GetMyTournaments() => _repo.GetByOwner(UserId);

    public Tournament GetMyTournament(int id) => GetOwnedOrThrow(id);

    public Tournament CreateTournament(string? name, string? sport)
    {
        name = CleanName(name, "Tournament name", 50);
        if (_repo.NameExists(UserId, name, null))
            throw new ConflictException("You already have a tournament with this name.");

        var tournament = new Tournament
        {
            Name = name,
            Sport = string.IsNullOrWhiteSpace(sport) ? "Football" : sport.Trim(),
            OwnerId = UserId
        };
        _repo.Add(tournament);
        return tournament;
    }

    public void UpdateTournament(int id, string? name, string? sport)
    {
        var tournament = GetOwnedOrThrow(id);
        name = CleanName(name, "Tournament name", 50);
        if (_repo.NameExists(UserId, name, id))
            throw new ConflictException("You already have a tournament with this name.");

        tournament.Name = name;
        tournament.Sport = string.IsNullOrWhiteSpace(sport) ? "Football" : sport.Trim();
        _repo.Update(tournament);
    }

    public void DeleteTournament(int id)
    {
        var tournament = GetOwnedOrThrow(id);
        _repo.Delete(tournament);
    }

    public Team AddTeam(int tournamentId, string? name)
    {
        var tournament = GetOwnedOrThrow(tournamentId);
        name = CleanName(name, "Team name", 40);
        if (FindTeam(tournament, name) != null)
            throw new ConflictException("This team already exists.");

        var team = new Team { Name = name };
        tournament.Teams.Add(team);
        _repo.Update(tournament);
        return team;
    }

    public bool DeleteTeam(int tournamentId, string? name)
    {
        var tournament = GetOwnedOrThrow(tournamentId);
        var team = FindTeam(tournament, name);
        if (team == null) return false;

        var matches = tournament.Matches
            .Where(m => m.HomeTeamId == team.Id || m.AwayTeamId == team.Id)
            .ToList();
        _repo.RemoveTeam(team, matches);
        return true;
    }

    public Match RecordMatch(int tournamentId, string? homeName, string? awayName, int homeScore, int awayScore)
    {
        var tournament = GetOwnedOrThrow(tournamentId);
        var home = FindTeam(tournament, homeName) ?? throw new ArgumentException("Home team not found.");
        var away = FindTeam(tournament, awayName) ?? throw new ArgumentException("Away team not found.");

        if (home.Id == away.Id) throw new ArgumentException("A team cannot play itself.");
        if (homeScore < 0 || awayScore < 0) throw new ArgumentException("Scores must be 0 or more.");

        var match = new Match
        {
            HomeTeamId = home.Id,
            AwayTeamId = away.Id,
            HomeScore = homeScore,
            AwayScore = awayScore,
            PlayedOn = DateTime.UtcNow
        };
        tournament.Matches.Add(match);
        _repo.Update(tournament);
        return match;
    }

    public List<StandingRow> GetStandings(int tournamentId)
    {
        var tournament = GetOwnedOrThrow(tournamentId);
        var rows = new List<StandingRow>();

        foreach (var team in tournament.Teams)
        {
            int played = 0, wins = 0, draws = 0, losses = 0, goalsFor = 0, goalsAgainst = 0;

            foreach (var m in tournament.Matches)
            {
                if (m.HomeTeamId != team.Id && m.AwayTeamId != team.Id) continue;

                bool isHome = m.HomeTeamId == team.Id;
                int scored = isHome ? m.HomeScore : m.AwayScore;
                int conceded = isHome ? m.AwayScore : m.HomeScore;

                played++;
                goalsFor += scored;
                goalsAgainst += conceded;
                if (scored > conceded) wins++;
                else if (scored == conceded) draws++;
                else losses++;
            }

            rows.Add(new StandingRow(team.Name, played, wins, draws, losses,
                                     goalsFor, goalsAgainst, wins * 3 + draws));
        }

        return rows.OrderByDescending(r => r.Points)
                   .ThenByDescending(r => r.GoalDifference)
                   .ThenBy(r => r.Team)
                   .ToList();
    }
}