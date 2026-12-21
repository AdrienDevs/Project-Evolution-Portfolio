using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _auth;
    private readonly ICurrentUserService _current;

    public AuthController(AuthService auth, ICurrentUserService current)
    {
        _auth = auth;
        _current = current;
    }

    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Register([FromBody] RegisterDto dto)
    {
        _auth.Register(dto.Username, dto.Password);
        return StatusCode(StatusCodes.Status201Created, new { message = "Account created." });
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(TokenDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Login([FromBody] LoginDto dto)
    {
        var (token, expiresAt) = _auth.Login(dto.Username, dto.Password);
        return Ok(new TokenDto { Token = token, ExpiresAt = expiresAt, Username = dto.Username.Trim() });
    }

    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Me()
    {
        return Ok(new { id = _current.UserId, username = _current.Username });
    }
}