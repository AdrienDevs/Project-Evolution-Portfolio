using System.Text.Json;

class Program
{
    const string DataFile = "tournament.json";
    static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    static Tournament tournament = new("My League", "Football");

    static void Main()
    {
        Load();
        bool running = true;

        while (running)
        {
            Console.WriteLine($"\n=== {tournament.Name} ({tournament.Sport}) ===");
            Console.WriteLine("1. Add team");
            Console.WriteLine("2. List teams");
            Console.WriteLine("3. Find team");
            Console.WriteLine("4. Delete team");
            Console.WriteLine("5. Record match");
            Console.WriteLine("6. List matches");
            Console.WriteLine("7. Show standings");
            Console.WriteLine("0. Quit");
            Console.Write("Choice: ");

            try
            {
                switch (Console.ReadLine())
                {
                    case "1": AddTeam(); break;
                    case "2": ListTeams(); break;
                    case "3": FindTeam(); break;
                    case "4": DeleteTeam(); break;
                    case "5": RecordMatch(); break;
                    case "6": ListMatches(); break;
                    case "7": ShowStandings(); break;
                    case "0": running = false; break;
                    default: Console.WriteLine("Invalid choice."); break;
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }

    static void AddTeam()
    {
        Console.Write("Team name: ");
        tournament.AddTeam(Console.ReadLine() ?? "");
        Save();
        Console.WriteLine("Team added.");
    }

    static void ListTeams()
    {
        if (tournament.Teams.Count == 0) { Console.WriteLine("No teams yet."); return; }
        foreach (var t in tournament.Teams)
            Console.WriteLine($"{t.Id}. {t.Name}");
    }

    static void FindTeam()
    {
        Console.Write("Search: ");
        var found = tournament.SearchTeams(Console.ReadLine() ?? "");
        if (found.Count == 0) Console.WriteLine("No team found.");
        else foreach (var t in found) Console.WriteLine("- " + t.Name);
    }

    static void DeleteTeam()
    {
        Console.Write("Team to delete: ");
        if (tournament.DeleteTeam(Console.ReadLine() ?? ""))
        {
            Save();
            Console.WriteLine("Team and its matches deleted.");
        }
        else Console.WriteLine("Team not found.");
    }

    static void RecordMatch()
    {
        Console.Write("Home team: ");
        string home = Console.ReadLine() ?? "";
        Console.Write("Away team: ");
        string away = Console.ReadLine() ?? "";

        Console.Write("Home score: ");
        if (!int.TryParse(Console.ReadLine(), out int homeScore))
            throw new ArgumentException("Home score must be a number.");
        Console.Write("Away score: ");
        if (!int.TryParse(Console.ReadLine(), out int awayScore))
            throw new ArgumentException("Away score must be a number.");

        tournament.RecordMatch(home, away, homeScore, awayScore);
        Save();
        Console.WriteLine("Match recorded.");
    }

    static void ListMatches()
    {
        if (tournament.Matches.Count == 0) { Console.WriteLine("No matches yet."); return; }
        foreach (var m in tournament.Matches)
            Console.WriteLine($"{m.Date:yyyy-MM-dd}  {tournament.GetTeamName(m.HomeTeamId)} {m.HomeScore} - {m.AwayScore} {tournament.GetTeamName(m.AwayTeamId)}");
    }

    static void ShowStandings()
    {
        var rows = tournament.GetStandings();
        if (rows.Count == 0) { Console.WriteLine("No teams yet."); return; }

        Console.WriteLine("\nPos  Team                 P  W  D  L  GF GA  GD  Pts");
        int pos = 1;
        foreach (var r in rows)
        {
            Console.WriteLine($"{pos,-4} {r.Team,-20} {r.Played,-2} {r.Wins,-2} {r.Draws,-2} {r.Losses,-2} {r.GoalsFor,-2} {r.GoalsAgainst,-2} {r.GoalDifference,3} {r.Points,4}");
            pos++;
        }
    }

    static void Save() =>
        File.WriteAllText(DataFile, JsonSerializer.Serialize(tournament, JsonOptions));

    static void Load()
    {
        if (!File.Exists(DataFile)) return;
        tournament = JsonSerializer.Deserialize<Tournament>(File.ReadAllText(DataFile)) ?? tournament;
    }
}