var session = new Session();

IUserRepository userRepository = new JsonUserRepository();
ITournamentRepository tournamentRepository = new JsonTournamentRepository();

var authService = new AuthService(userRepository, session);
var tournamentService = new TournamentService(tournamentRepository, session);

new ConsoleUI(authService, tournamentService).Run();