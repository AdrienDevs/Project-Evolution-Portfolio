using System.Text.Json.Serialization;

public class Match
{
    public int Id { get; }
    public int HomeTeamId { get; }
    public int AwayTeamId { get; }
    public int HomeScore { get; }
    public int AwayScore { get; }
    public DateTime Date { get; }

    [JsonConstructor]
    public Match(int id, int homeTeamId, int awayTeamId, int homeScore, int awayScore, DateTime date)
    {
        if (homeTeamId == awayTeamId)
            throw new ArgumentException("A team cannot play itself.");
        if (homeScore < 0 || awayScore < 0)
            throw new ArgumentException("Scores must be 0 or more.");

        Id = id;
        HomeTeamId = homeTeamId;
        AwayTeamId = awayTeamId;
        HomeScore = homeScore;
        AwayScore = awayScore;
        Date = date;
    }
}