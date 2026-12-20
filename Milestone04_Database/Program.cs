Database.Initialize();

var session = new Session();

IUserRepository userRepository = new SqlUserRepository();
ITournamentRepository tournamentRepository = new SqlTournamentRepository();

var authService = new AuthService(userRepository, session);
var tournamentService = new TournamentService(tournamentRepository, session);

new ConsoleUI(authService, tournamentService).Run();