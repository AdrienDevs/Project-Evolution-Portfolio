using System.Data;
using System.Globalization;
using Dapper;

public class SqlTournamentRepository : ITournamentRepository
{
    private class TournamentRow
    {
        public int Id { get; set; }
        public int OwnerId { get; set; }
        public string Name { get; set; } = "";
        public string Sport { get; set; } = "";
    }

    private class TeamRow
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
    }

    private class MatchRow
    {
        public int Id { get; set; }
        public int HomeTeamId { get; set; }
        public int AwayTeamId { get; set; }
        public int HomeScore { get; set; }
        public int AwayScore { get; set; }
        public string PlayedOn { get; set; } = "";
    }

    public List<Tournament> GetByOwner(int ownerId)
    {
        using var connection = Database.CreateConnection();
        var rows = connection.Query<TournamentRow>(
            "SELECT Id, OwnerId, Name, Sport FROM Tournaments WHERE OwnerId = @ownerId ORDER BY Id",
            new { ownerId }).ToList();

        return rows.Select(row => Build(connection, row)).ToList();
    }

    public Tournament? GetById(int id)
    {
        using var connection = Database.CreateConnection();
        var row = connection.QuerySingleOrDefault<TournamentRow>(
            "SELECT Id, OwnerId, Name, Sport FROM Tournaments WHERE Id = @id",
            new { id });

        return row == null ? null : Build(connection, row);
    }

    public int NextId()
    {
        using var connection = Database.CreateConnection();
        return connection.ExecuteScalar<int>("SELECT COALESCE(MAX(Id), 0) + 1 FROM Tournaments");
    }

    public void Add(Tournament tournament)
    {
        using var connection = Database.CreateConnection();
        using var transaction = connection.BeginTransaction();

        connection.Execute(
            "INSERT INTO Tournaments (Id, OwnerId, Name, Sport) VALUES (@Id, @OwnerId, @Name, @Sport)",
            tournament, transaction);
        InsertChildren(connection, tournament, transaction);

        transaction.Commit();
    }

    public void Update(Tournament tournament)
    {
        using var connection = Database.CreateConnection();
        using var transaction = connection.BeginTransaction();

        connection.Execute(
            "UPDATE Tournaments SET Name = @Name, Sport = @Sport WHERE Id = @Id",
            tournament, transaction);

        // Simple strategy: replace the teams and matches of this tournament
        connection.Execute("DELETE FROM Matches WHERE TournamentId = @Id", tournament, transaction);
        connection.Execute("DELETE FROM Teams WHERE TournamentId = @Id", tournament, transaction);
        InsertChildren(connection, tournament, transaction);

        transaction.Commit();
    }

    public bool Delete(int id)
    {
        using var connection = Database.CreateConnection();
        // ON DELETE CASCADE removes its teams and matches
        return connection.Execute("DELETE FROM Tournaments WHERE Id = @id", new { id }) > 0;
    }

    // ---------- private helpers ----------

    private static Tournament Build(IDbConnection connection, TournamentRow row)
    {
        var teams = connection.Query<TeamRow>(
                "SELECT Id, Name FROM Teams WHERE TournamentId = @id ORDER BY Id",
                new { id = row.Id })
            .Select(t => new Team(t.Id, t.Name))
            .ToList();

        var matches = connection.Query<MatchRow>(
                @"SELECT Id, HomeTeamId, AwayTeamId, HomeScore, AwayScore, PlayedOn
                  FROM Matches WHERE TournamentId = @id ORDER BY Id",
                new { id = row.Id })
            .Select(m => new Match(m.Id, m.HomeTeamId, m.AwayTeamId, m.HomeScore, m.AwayScore,
                DateTime.Parse(m.PlayedOn, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind)))
            .ToList();

        return new Tournament(row.Id, row.OwnerId, row.Name, row.Sport, teams, matches);
    }

    private static void InsertChildren(IDbConnection connection, Tournament tournament, IDbTransaction transaction)
    {
        foreach (var team in tournament.Teams)
        {
            connection.Execute(
                "INSERT INTO Teams (TournamentId, Id, Name) VALUES (@TournamentId, @Id, @Name)",
                new { TournamentId = tournament.Id, team.Id, team.Name },
                transaction);
        }

        foreach (var match in tournament.Matches)
        {
            connection.Execute(
                @"INSERT INTO Matches (TournamentId, Id, HomeTeamId, AwayTeamId, HomeScore, AwayScore, PlayedOn)
                  VALUES (@TournamentId, @Id, @HomeTeamId, @AwayTeamId, @HomeScore, @AwayScore, @PlayedOn)",
                new
                {
                    TournamentId = tournament.Id,
                    match.Id,
                    match.HomeTeamId,
                    match.AwayTeamId,
                    match.HomeScore,
                    match.AwayScore,
                    PlayedOn = match.Date.ToString("o")
                },
                transaction);
        }
    }
}