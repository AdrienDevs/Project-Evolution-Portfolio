public interface ITournamentRepository
{
    List<Tournament> GetByOwner(int ownerId);
    Tournament? GetById(int id);          // includes teams and matches
    bool NameExists(int ownerId, string name, int? excludeId);
    void Add(Tournament tournament);
    void Update(Tournament tournament);   // saves the tracked changes
    void Delete(Tournament tournament);
    void RemoveTeam(Team team, List<Match> matches);
}