public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _accessor;

    public CurrentUserService(IHttpContextAccessor accessor)
    {
        _accessor = accessor;
    }

    public int? UserId
    {
        get
        {
            string? value = _accessor.HttpContext?.User.FindFirst("sub")?.Value;
            return int.TryParse(value, out int id) ? id : null;
        }
    }

    public string? Username => _accessor.HttpContext?.User.FindFirst("username")?.Value;
}