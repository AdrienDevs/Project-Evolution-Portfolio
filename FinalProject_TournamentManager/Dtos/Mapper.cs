public static class Mapper
{
    public static TournamentSummaryDto ToSummary(Tournament t) => new()
    {
        Id = t.Id,
        Name = t.Name,
        Sport = t.Sport,
        TeamCount = t.Teams.Count,
        MatchCount = t.Matches.Count
    };

    public static TournamentDetailsDto ToDetails(Tournament t) => new()
    {
        Id = t.Id,
        Name = t.Name,
        Sport = t.Sport,
        Teams = t.Teams.Select(ToTeamDto).ToList(),
        Matches = t.Matches.Select(m => ToMatchDto(t, m)).ToList()
    };

    public static TeamDto ToTeamDto(Team team) => new() { Id = team.Id, Name = team.Name };

    public static MatchDto ToMatchDto(Tournament t, Match m) => new()
    {
        Id = m.Id,
        HomeTeam = t.Teams.FirstOrDefault(x => x.Id == m.HomeTeamId)?.Name ?? "?",
        AwayTeam = t.Teams.FirstOrDefault(x => x.Id == m.AwayTeamId)?.Name ?? "?",
        HomeScore = m.HomeScore,
        AwayScore = m.AwayScore,
        PlayedOn = m.PlayedOn
    };

    public static List<StandingDto> ToStandingDtos(List<StandingRow> rows)
    {
        var result = new List<StandingDto>();
        int position = 1;
        foreach (var r in rows)
        {
            result.Add(new StandingDto
            {
                Position = position++,
                Team = r.Team,
                Played = r.Played,
                Wins = r.Wins,
                Draws = r.Draws,
                Losses = r.Losses,
                GoalsFor = r.GoalsFor,
                GoalsAgainst = r.GoalsAgainst,
                GoalDifference = r.GoalDifference,
                Points = r.Points
            });
        }
        return result;
    }
}