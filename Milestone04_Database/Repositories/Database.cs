using Dapper;
using Microsoft.Data.Sqlite;

public static class Database
{
    private static readonly string ConnectionString =
        "Data Source=" + Path.Combine(AppContext.BaseDirectory, "tournaments.db");

    public static SqliteConnection CreateConnection()
    {
        var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        // SQLite ignores foreign keys unless this is enabled on every connection
        using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA foreign_keys = ON;";
        command.ExecuteNonQuery();

        return connection;
    }

    public static void Initialize()
    {
        string schema = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "schema.sql"));
        using var connection = CreateConnection();
        connection.Execute(schema);
    }
}