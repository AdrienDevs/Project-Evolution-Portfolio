public record StandingRow(string Team, int Played, int Wins, int Draws, int Losses,
                          int GoalsFor, int GoalsAgainst, int Points)
{
    public int GoalDifference => GoalsFor - GoalsAgainst;
}