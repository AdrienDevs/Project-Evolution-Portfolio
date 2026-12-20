public class AuthService
{
    private readonly IUserRepository _users;
    private readonly Session _session;

    public AuthService(IUserRepository users, Session session)
    {
        _users = users;
        _session = session;
    }

    public User? CurrentUser => _session.CurrentUser;

    public void Register(string username, string password)
    {
        username = (username ?? "").Trim();
        if (username.Length < 3 || username.Length > 20)
            throw new ArgumentException("Username must be 3 to 20 characters.");
        if (string.IsNullOrEmpty(password) || password.Length < 6)
            throw new ArgumentException("Password must be at least 6 characters.");
        if (_users.FindByUsername(username) != null)
            throw new ArgumentException("This username is already taken.");

        var (hash, salt) = PasswordHasher.HashPassword(password);
        _users.Add(new User(_users.NextId(), username, hash, salt));
    }

    public void Login(string username, string password)
    {
        var user = _users.FindByUsername((username ?? "").Trim());
        if (user == null || !PasswordHasher.Verify(password ?? "", user.PasswordHash, user.Salt))
            throw new ArgumentException("Invalid username or password.");

        _session.Login(user);
    }

    public void Logout() => _session.Logout();
}