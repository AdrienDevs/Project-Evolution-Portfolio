using System.Text.Json.Serialization;

public class Team
{
    public int Id { get; }
    public string Name { get; }

    [JsonConstructor]
    public Team(int id, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Team name cannot be empty.");

        Id = id;
        Name = name.Trim();
    }
}