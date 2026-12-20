public class TournamentService
{
    private readonly ITournamentRepository _repo;
    private readonly Session _session;

    public TournamentService(ITournamentRepository repo, Session session)
    {
        _repo = repo;
        _session = session;
    }

    private int OwnerId =>
        _session.CurrentUser?.Id ?? throw new ArgumentException("You must be logged in.");

    private Tournament GetOwnedOrThrow(int id)
    {
        var t = _repo.GetById(id);
        if (t == null || t.OwnerId != OwnerId)
            throw new NotFoundException("Tournament not found.");
        return t;
    }

    public Tournament CreateTournament(string name, string sport)
    {
        var mine = _repo.GetByOwner(OwnerId);
        if (mine.Any(t => t.Name.Equals((name ?? "").Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new ConflictException("You already have a tournament with this name.");

        var tournament = new Tournament(_repo.NextId(), OwnerId, name ?? "", sport ?? "");
        _repo.Add(tournament);
        return tournament;
    }

    public void UpdateTournament(int id, string name, string sport)
    {
        var current = GetOwnedOrThrow(id);

        if (_repo.GetByOwner(OwnerId).Any(t => t.Id != id &&
                t.Name.Equals((name ?? "").Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new ConflictException("You already have a tournament with this name.");

        var updated = new Tournament(current.Id, current.OwnerId, name ?? "", sport ?? "",
                                     current.Teams, current.Matches);
        _repo.Update(updated);
    }

    public List<Tournament> GetMyTournaments() => _repo.GetByOwner(OwnerId);

    public Tournament GetMyTournament(int id) => GetOwnedOrThrow(id);

    public void DeleteTournament(int id)
    {
        GetOwnedOrThrow(id);
        _repo.Delete(id);
    }

    public Team AddTeam(int tournamentId, string name)
    {
        var t = GetOwnedOrThrow(tournamentId);
        var team = t.AddTeam(name);
        _repo.Update(t);
        return team;
    }

    public List<Team> SearchTeams(int tournamentId, string text) =>
        GetOwnedOrThrow(tournamentId).SearchTeams(text);

    public bool DeleteTeam(int tournamentId, string name)
    {
        var t = GetOwnedOrThrow(tournamentId);
        bool deleted = t.DeleteTeam(name);
        if (deleted) _repo.Update(t);
        return deleted;
    }

    public Match RecordMatch(int tournamentId, string home, string away, int homeScore, int awayScore)
    {
        var t = GetOwnedOrThrow(tournamentId);
        var match = t.RecordMatch(home, away, homeScore, awayScore);
        _repo.Update(t);
        return match;
    }

    public List<StandingRow> GetStandings(int tournamentId) =>
        GetOwnedOrThrow(tournamentId).GetStandings();
}