public interface ITournamentRepository
{
    List<Tournament> GetByOwner(int ownerId);
    Tournament? GetById(int id);
    int NextId();
    void Add(Tournament tournament);
    void Update(Tournament tournament);
    bool Delete(int id);
}