using System.Text.Json.Serialization;

public class User
{
    public int Id { get; }
    public string Username { get; }
    public string PasswordHash { get; }
    public string Salt { get; }

    [JsonConstructor]
    public User(int id, string username, string passwordHash, string salt)
    {
        Id = id;
        Username = username;
        PasswordHash = passwordHash;
        Salt = salt;
    }
}