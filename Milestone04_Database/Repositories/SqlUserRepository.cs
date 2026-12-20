using Dapper;

public class SqlUserRepository : IUserRepository
{
    private class UserRow
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string Salt { get; set; } = "";
    }

    public User? FindByUsername(string username)
    {
        using var connection = Database.CreateConnection();
        var row = connection.QuerySingleOrDefault<UserRow>(
            "SELECT Id, Username, PasswordHash, Salt FROM Users WHERE Username = @username",
            new { username });

        return row == null ? null : new User(row.Id, row.Username, row.PasswordHash, row.Salt);
    }

    public int NextId()
    {
        using var connection = Database.CreateConnection();
        return connection.ExecuteScalar<int>("SELECT COALESCE(MAX(Id), 0) + 1 FROM Users");
    }

    public void Add(User user)
    {
        using var connection = Database.CreateConnection();
        connection.Execute(
            "INSERT INTO Users (Id, Username, PasswordHash, Salt) VALUES (@Id, @Username, @PasswordHash, @Salt)",
            user);
    }
}