public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.Users.Any()) return;

        var (demoHash, demoSalt) = PasswordHasher.HashPassword("Demo123!");
        var (aliceHash, aliceSalt) = PasswordHasher.HashPassword("Alice123!");
        var demo = new User { Username = "demo", PasswordHash = demoHash, Salt = demoSalt };
        var alice = new User { Username = "alice", PasswordHash = aliceHash, Salt = aliceSalt };

        // ----- demo's tournament -----
        var cup = new Tournament { Name = "Vilnius Spring Cup", Sport = "Football" };
        var teams = new[] { "Vilnius Lions", "Kaunas Eagles", "Klaipeda Sharks",
                            "Siauliai Wolves", "Panevezys Bears", "Alytus Tigers" }
                    .Select(n => new Team { Name = n }).ToList();
        cup.Teams.AddRange(teams);

        void AddMatch(int home, int away, int homeScore, int awayScore, int daysAgo) =>
            cup.Matches.Add(new Match
            {
                HomeTeam = teams[home],
                AwayTeam = teams[away],
                HomeScore = homeScore,
                AwayScore = awayScore,
                PlayedOn = DateTime.UtcNow.AddDays(-daysAgo)
            });

        AddMatch(0, 1, 2, 1, 21);
        AddMatch(2, 3, 0, 0, 20);
        AddMatch(4, 5, 3, 2, 19);
        AddMatch(0, 2, 1, 1, 14);
        AddMatch(1, 3, 0, 2, 13);
        AddMatch(4, 0, 1, 1, 12);
        AddMatch(5, 1, 2, 2, 7);
        AddMatch(3, 4, 1, 0, 6);
        demo.Tournaments.Add(cup);

        // ----- alice's tournament -----
        var league = new Tournament { Name = "Alice Basketball League", Sport = "Basketball" };
        var aTeams = new[] { "Red Foxes", "Blue Hawks", "Green Owls" }
                     .Select(n => new Team { Name = n }).ToList();
        league.Teams.AddRange(aTeams);
        league.Matches.Add(new Match { HomeTeam = aTeams[0], AwayTeam = aTeams[1], HomeScore = 78, AwayScore = 71, PlayedOn = DateTime.UtcNow.AddDays(-5) });
        league.Matches.Add(new Match { HomeTeam = aTeams[2], AwayTeam = aTeams[0], HomeScore = 64, AwayScore = 80, PlayedOn = DateTime.UtcNow.AddDays(-2) });
        alice.Tournaments.Add(league);

        db.Users.AddRange(demo, alice);
        db.SaveChanges();
    }
}