-- 1. Standings of tournament 1 (JOIN + GROUP BY + aggregation)
SELECT t.Name AS Team,
       COUNT(m.Id) AS Played,
       SUM(CASE WHEN (m.HomeTeamId = t.Id AND m.HomeScore > m.AwayScore)
                  OR (m.AwayTeamId = t.Id AND m.AwayScore > m.HomeScore) THEN 3
                WHEN m.HomeScore = m.AwayScore THEN 1
                ELSE 0 END) AS Points,
       ISNULL(SUM(CASE WHEN m.HomeTeamId = t.Id THEN m.HomeScore ELSE m.AwayScore END), 0) AS GoalsFor,
       ISNULL(SUM(CASE WHEN m.HomeTeamId = t.Id THEN m.AwayScore ELSE m.HomeScore END), 0) AS GoalsAgainst
FROM Teams t
LEFT JOIN Matches m ON m.HomeTeamId = t.Id OR m.AwayTeamId = t.Id
WHERE t.TournamentId = 1
GROUP BY t.Id, t.Name
ORDER BY Points DESC, Team;

-- 2. Matches with team names (double JOIN on the same table)
SELECT m.PlayedOn, h.Name AS Home, m.HomeScore, m.AwayScore, a.Name AS Away
FROM Matches m
JOIN Teams h ON h.Id = m.HomeTeamId
JOIN Teams a ON a.Id = m.AwayTeamId
WHERE m.TournamentId = 1
ORDER BY m.PlayedOn;

-- 3. Filtering: high-scoring matches (3 goals or more)
SELECT m.Id, h.Name AS Home, a.Name AS Away, m.HomeScore + m.AwayScore AS TotalGoals
FROM Matches m
JOIN Teams h ON h.Id = m.HomeTeamId
JOIN Teams a ON a.Id = m.AwayTeamId
WHERE m.HomeScore + m.AwayScore >= 3;

-- 4. Aggregation per user: tournaments, teams, matches and average goals per match
SELECT u.Username,
       t.Name AS Tournament,
       COUNT(DISTINCT tm.Id) AS Teams,
       COUNT(DISTINCT m.Id) AS Matches,
       AVG(CAST(m.HomeScore + m.AwayScore AS FLOAT)) AS AvgGoalsPerMatch
FROM Users u
JOIN Tournaments t ON t.OwnerId = u.Id
LEFT JOIN Teams tm ON tm.TournamentId = t.Id
LEFT JOIN Matches m ON m.TournamentId = t.Id
GROUP BY u.Username, t.Id, t.Name
ORDER BY u.Username, t.Name;