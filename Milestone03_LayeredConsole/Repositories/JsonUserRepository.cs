using System.Text.Json;

public class JsonUserRepository : IUserRepository
{
    private readonly string _file;
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public JsonUserRepository(string file = "users.json") { _file = file; }

    private List<User> Load() =>
        File.Exists(_file)
            ? JsonSerializer.Deserialize<List<User>>(File.ReadAllText(_file)) ?? new List<User>()
            : new List<User>();

    private void Save(List<User> users) =>
        File.WriteAllText(_file, JsonSerializer.Serialize(users, Options));

    public User? FindByUsername(string username) =>
        Load().FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));

    public int NextId() => Load().Select(u => u.Id).DefaultIfEmpty(0).Max() + 1;

    public void Add(User user)
    {
        var users = Load();
        users.Add(user);
        Save(users);
    }
}