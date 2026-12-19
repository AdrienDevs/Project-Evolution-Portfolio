using System.Text.Json;

class Program
{
    static List<string> teams = new();
    static List<string[]> matches = new(); // each match: { home, away, homeScore, awayScore }

    const string TeamsFile = "teams.json";
    const string MatchesFile = "matches.json";

    static void Main()
    {
        Load();
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n=== Tournament Manager ===");
            Console.WriteLine("1. Add team");
            Console.WriteLine("2. List teams");
            Console.WriteLine("3. Find team");
            Console.WriteLine("4. Delete team");
            Console.WriteLine("5. Record match");
            Console.WriteLine("6. List matches");
            Console.WriteLine("7. Show standings");
            Console.WriteLine("0. Quit");
            Console.Write("Choice: ");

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
    }

    static void AddTeam()
    {
        Console.Write("Team name: ");
        string name = (Console.ReadLine() ?? "").Trim();

        if (name == "") { Console.WriteLine("Name cannot be empty."); return; }
        if (teams.Any(t => t.Equals(name, StringComparison.OrdinalIgnoreCase)))
        {
            Console.WriteLine("This team already exists.");
            return;
        }

        teams.Add(name);
        Save();
        Console.WriteLine("Team added.");
    }

    static void ListTeams()
    {
        if (teams.Count == 0) { Console.WriteLine("No teams yet."); return; }
        for (int i = 0; i < teams.Count; i++)
            Console.WriteLine($"{i + 1}. {teams[i]}");
    }

    static void FindTeam()
    {
        Console.Write("Search: ");
        string text = (Console.ReadLine() ?? "").Trim();
        var found = teams.Where(t => t.Contains(text, StringComparison.OrdinalIgnoreCase)).ToList();

        if (found.Count == 0) Console.WriteLine("No team found.");
        else foreach (var t in found) Console.WriteLine("- " + t);
    }

    static void DeleteTeam()
    {
        Console.Write("Team to delete: ");
        string name = (Console.ReadLine() ?? "").Trim();
        string? team = teams.FirstOrDefault(t => t.Equals(name, StringComparison.OrdinalIgnoreCase));

        if (team == null) { Console.WriteLine("Team not found."); return; }

        teams.Remove(team);
        matches.RemoveAll(m => m[0] == team || m[1] == team); // remove its matches too
        Save();
        Console.WriteLine("Team and its matches deleted.");
    }

    static void RecordMatch()
    {
        if (teams.Count < 2) { Console.WriteLine("You need at least 2 teams."); return; }

        Console.Write("Home team: ");
        string? home = FindExactTeam(Console.ReadLine());
        Console.Write("Away team: ");
        string? away = FindExactTeam(Console.ReadLine());

        if (home == null || away == null) { Console.WriteLine("Team not found."); return; }
        if (home == away) { Console.WriteLine("A team cannot play itself."); return; }

        Console.Write("Home score: ");
        bool okHome = int.TryParse(Console.ReadLine(), out int homeScore);
        Console.Write("Away score: ");
        bool okAway = int.TryParse(Console.ReadLine(), out int awayScore);

        if (!okHome || !okAway || homeScore < 0 || awayScore < 0)
        {
            Console.WriteLine("Scores must be numbers >= 0.");
            return;
        }

        matches.Add(new[] { home, away, homeScore.ToString(), awayScore.ToString() });
        Save();
        Console.WriteLine("Match recorded.");
    }

    static string? FindExactTeam(string? name)
    {
        return teams.FirstOrDefault(t => t.Equals((name ?? "").Trim(), StringComparison.OrdinalIgnoreCase));
    }

    static void ListMatches()
    {
        if (matches.Count == 0) { Console.WriteLine("No matches yet."); return; }
        foreach (var m in matches)
            Console.WriteLine($"{m[0]} {m[2]} - {m[3]} {m[1]}");
    }

    static void ShowStandings()
    {
        if (teams.Count == 0) { Console.WriteLine("No teams yet."); return; }

        var points = new Dictionary<string, int>();
        var played = new Dictionary<string, int>();
        foreach (var t in teams) { points[t] = 0; played[t] = 0; }

        foreach (var m in matches)
        {
            int hs = int.Parse(m[2]);
            int aws = int.Parse(m[3]);
            played[m[0]]++;
            played[m[1]]++;

            if (hs > aws) points[m[0]] += 3;
            else if (hs < aws) points[m[1]] += 3;
            else { points[m[0]] += 1; points[m[1]] += 1; }
        }

        Console.WriteLine("\nPos  Team                 P   Pts");
        int pos = 1;
        foreach (var t in teams.OrderByDescending(t => points[t]).ThenBy(t => t))
        {
            Console.WriteLine($"{pos,-4} {t,-20} {played[t],-3} {points[t]}");
            pos++;
        }
    }

    static void Save()
    {
        File.WriteAllText(TeamsFile, JsonSerializer.Serialize(teams));
        File.WriteAllText(MatchesFile, JsonSerializer.Serialize(matches));
    }

    static void Load()
    {
        if (File.Exists(TeamsFile))
            teams = JsonSerializer.Deserialize<List<string>>(File.ReadAllText(TeamsFile)) ?? new();
        if (File.Exists(MatchesFile))
            matches = JsonSerializer.Deserialize<List<string[]>>(File.ReadAllText(MatchesFile)) ?? new();
    }
}