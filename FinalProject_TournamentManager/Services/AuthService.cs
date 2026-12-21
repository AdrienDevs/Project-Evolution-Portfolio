using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

public class AuthService
{
    private readonly IUserRepository _users;
    private readonly IConfiguration _config;

    public AuthService(IUserRepository users, IConfiguration config)
    {
        _users = users;
        _config = config;
    }

    public void Register(string? username, string? password)
    {
        username = (username ?? "").Trim();
        if (username.Length < 3 || username.Length > 20)
            throw new ArgumentException("Username must be 3 to 20 characters.");
        if (string.IsNullOrEmpty(password) || password.Length < 6)
            throw new ArgumentException("Password must be at least 6 characters.");
        if (_users.FindByUsername(username) != null)
            throw new ConflictException("This username is already taken.");

        var (hash, salt) = PasswordHasher.HashPassword(password);
        _users.Add(new User { Username = username, PasswordHash = hash, Salt = salt });
    }

    public (string Token, DateTime ExpiresAt) Login(string? username, string? password)
    {
        var user = _users.FindByUsername((username ?? "").Trim());
        if (user == null || !PasswordHasher.Verify(password ?? "", user.PasswordHash, user.Salt))
            throw new UnauthorizedException("Invalid username or password.");

        return CreateToken(user);
    }

    private (string Token, DateTime ExpiresAt) CreateToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        DateTime expires = DateTime.UtcNow.AddMinutes(int.Parse(_config["Jwt:ExpireMinutes"] ?? "60"));

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim("sub", user.Id.ToString()),
                new Claim("username", user.Username)
            }),
            Expires = expires,
            Issuer = _config["Jwt:Issuer"],
            Audience = _config["Jwt:Audience"],
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        };

        return (new JsonWebTokenHandler().CreateToken(descriptor), expires);
    }
}