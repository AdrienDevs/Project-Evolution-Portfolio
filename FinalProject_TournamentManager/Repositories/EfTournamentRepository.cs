using Microsoft.EntityFrameworkCore;

public class EfTournamentRepository : ITournamentRepository
{
    private readonly AppDbContext _db;

    public EfTournamentRepository(AppDbContext db)
    {
        _db = db;
    }

    public List<Tournament> GetByOwner(int ownerId) =>
        _db.Tournaments
           .Include(t => t.Teams)
           .Include(t => t.Matches)
           .Where(t => t.OwnerId == ownerId)
           .OrderBy(t => t.Id)
           .ToList();

    public Tournament? GetById(int id) =>
        _db.Tournaments
           .Include(t => t.Teams)
           .Include(t => t.Matches)
           .FirstOrDefault(t => t.Id == id);

    public bool NameExists(int ownerId, string name, int? excludeId) =>
        _db.Tournaments.Any(t => t.OwnerId == ownerId && t.Name == name &&
                                 (excludeId == null || t.Id != excludeId));

    public void Add(Tournament tournament)
    {
        _db.Tournaments.Add(tournament);
        _db.SaveChanges();
    }

    public void Update(Tournament tournament) => _db.SaveChanges();

    public void Delete(Tournament tournament)
    {
        _db.Tournaments.Remove(tournament);
        _db.SaveChanges();
    }

    public void RemoveTeam(Team team, List<Match> matches)
    {
        _db.Matches.RemoveRange(matches);
        _db.Teams.Remove(team);
        _db.SaveChanges();
    }
}