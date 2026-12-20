public class ConsoleUI
{
    private readonly AuthService _auth;
    private readonly TournamentService _tournaments;

    public ConsoleUI(AuthService auth, TournamentService tournaments)
    {
        _auth = auth;
        _tournaments = tournaments;
    }

    public void Run()
    {
        bool running = true;
        while (running)
        {
            try
            {
                if (_auth.CurrentUser == null) running = AuthMenu();
                else MainMenu();
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }

    // ---------- helpers ----------
    private static string Ask(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? "";
    }

    private static string AskPassword(string prompt)
    {
        Console.Write(prompt);
        var password = new System.Text.StringBuilder();
        while (true)
        {
            var key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.Enter) break;
            if (key.Key == ConsoleKey.Backspace && password.Length > 0) password.Length--;
            else if (!char.IsControl(key.KeyChar)) password.Append(key.KeyChar);
        }
        Console.WriteLine();
        return password.ToString();
    }

    private static int AskInt(string prompt, string errorMessage)
    {
        if (!int.TryParse(Ask(prompt), out int value))
            throw new ArgumentException(errorMessage);
        return value;
    }

    // ---------- not logged in ----------
    private bool AuthMenu()
    {
        Console.WriteLine("\n=== Tournament Manager ===");
        Console.WriteLine("1. Register");
        Console.WriteLine("2. Login");
        Console.WriteLine("0. Quit");

        switch (Ask("Choice: "))
        {
            case "1":
                _auth.Register(Ask("Username: "), AskPassword("Password: "));
                Console.WriteLine("Account created. You can login now.");
                return true;
            case "2":
                _auth.Login(Ask("Username: "), AskPassword("Password: "));
                Console.WriteLine($"Welcome, {_auth.CurrentUser!.Username}!");
                return true;
            case "0":
                return false;
            default:
                Console.WriteLine("Invalid choice.");
                return true;
        }
    }

    // ---------- logged in ----------
    private void MainMenu()
    {
        Console.WriteLine($"\n=== My tournaments (logged in as {_auth.CurrentUser!.Username}) ===");
        Console.WriteLine("1. Create tournament");
        Console.WriteLine("2. List my tournaments");
        Console.WriteLine("3. Open tournament");
        Console.WriteLine("4. Delete tournament");
        Console.WriteLine("9. Logout");

        switch (Ask("Choice: "))
        {
            case "1":
                var created = _tournaments.CreateTournament(Ask("Name: "), Ask("Sport (Enter = Football): "));
                Console.WriteLine($"Tournament created (id {created.Id}).");
                break;
            case "2":
                ListTournaments();
                break;
            case "3":
                TournamentMenu(AskInt("Tournament id: ", "The id must be a number."));
                break;
            case "4":
                _tournaments.DeleteTournament(AskInt("Tournament id: ", "The id must be a number."));
                Console.WriteLine("Tournament deleted.");
                break;
            case "9":
                _auth.Logout();
                Console.WriteLine("Logged out.");
                break;
            default:
                Console.WriteLine("Invalid choice.");
                break;
        }
    }

    private void ListTournaments()
    {
        var list = _tournaments.GetMyTournaments();
        if (list.Count == 0) { Console.WriteLine("You have no tournaments yet."); return; }
        foreach (var t in list)
            Console.WriteLine($"{t.Id}. {t.Name} ({t.Sport}) - {t.Teams.Count} teams, {t.Matches.Count} matches");
    }

    // ---------- inside one tournament ----------
    private void TournamentMenu(int id)
    {
        _tournaments.GetMyTournament(id); // throws if it does not exist or is not mine
        bool back = false;

        while (!back)
        {
            try
            {
                var t = _tournaments.GetMyTournament(id);
                Console.WriteLine($"\n--- {t.Name} ({t.Sport}) ---");
                Console.WriteLine("1. Add team");
                Console.WriteLine("2. List teams");
                Console.WriteLine("3. Find team");
                Console.WriteLine("4. Delete team");
                Console.WriteLine("5. Record match");
                Console.WriteLine("6. List matches");
                Console.WriteLine("7. Show standings");
                Console.WriteLine("0. Back");

                switch (Ask("Choice: "))
                {
                    case "1":
                        _tournaments.AddTeam(id, Ask("Team name: "));
                        Console.WriteLine("Team added.");
                        break;
                    case "2":
                        if (t.Teams.Count == 0) Console.WriteLine("No teams yet.");
                        foreach (var team in t.Teams) Console.WriteLine($"{team.Id}. {team.Name}");
                        break;
                    case "3":
                        var found = _tournaments.SearchTeams(id, Ask("Search: "));
                        if (found.Count == 0) Console.WriteLine("No team found.");
                        foreach (var team in found) Console.WriteLine("- " + team.Name);
                        break;
                    case "4":
                        Console.WriteLine(_tournaments.DeleteTeam(id, Ask("Team to delete: "))
                            ? "Team and its matches deleted." : "Team not found.");
                        break;
                    case "5":
                        string home = Ask("Home team: ");
                        string away = Ask("Away team: ");
                        int hs = AskInt("Home score: ", "Home score must be a number.");
                        int aws = AskInt("Away score: ", "Away score must be a number.");
                        _tournaments.RecordMatch(id, home, away, hs, aws);
                        Console.WriteLine("Match recorded.");
                        break;
                    case "6":
                        if (t.Matches.Count == 0) Console.WriteLine("No matches yet.");
                        foreach (var m in t.Matches)
                            Console.WriteLine($"{m.Date:yyyy-MM-dd}  {t.GetTeamName(m.HomeTeamId)} {m.HomeScore} - {m.AwayScore} {t.GetTeamName(m.AwayTeamId)}");
                        break;
                    case "7":
                        ShowStandings(id);
                        break;
                    case "0":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }

    private void ShowStandings(int id)
    {
        var rows = _tournaments.GetStandings(id);
        if (rows.Count == 0) { Console.WriteLine("No teams yet."); return; }

        Console.WriteLine("\nPos  Team                 P  W  D  L  GF GA  GD  Pts");
        int pos = 1;
        foreach (var r in rows)
        {
            Console.WriteLine($"{pos,-4} {r.Team,-20} {r.Played,-2} {r.Wins,-2} {r.Draws,-2} {r.Losses,-2} {r.GoalsFor,-2} {r.GoalsAgainst,-2} {r.GoalDifference,3} {r.Points,4}");
            pos++;
        }
    }
}