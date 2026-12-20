using System.Text.Json;

public class JsonTournamentRepository : ITournamentRepository
{
    private readonly string _file;
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public JsonTournamentRepository(string file = "tournaments.json") { _file = file; }

    private List<Tournament> Load() =>
        File.Exists(_file)
            ? JsonSerializer.Deserialize<List<Tournament>>(File.ReadAllText(_file)) ?? new List<Tournament>()
            : new List<Tournament>();

    private void Save(List<Tournament> list) =>
        File.WriteAllText(_file, JsonSerializer.Serialize(list, Options));

    public List<Tournament> GetByOwner(int ownerId) => Load().Where(t => t.OwnerId == ownerId).ToList();

    public Tournament? GetById(int id) => Load().FirstOrDefault(t => t.Id == id);

    public int NextId() => Load().Select(t => t.Id).DefaultIfEmpty(0).Max() + 1;

    public void Add(Tournament tournament)
    {
        var list = Load();
        list.Add(tournament);
        Save(list);
    }

    public void Update(Tournament tournament)
    {
        var list = Load();
        int index = list.FindIndex(t => t.Id == tournament.Id);
        if (index < 0) return;
        list[index] = tournament;
        Save(list);
    }

    public bool Delete(int id)
    {
        var list = Load();
        bool removed = list.RemoveAll(t => t.Id == id) > 0;
        if (removed) Save(list);
        return removed;
    }
}